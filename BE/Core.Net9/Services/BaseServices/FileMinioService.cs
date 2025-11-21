using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;
using DefaultRepository.Models.Appsettings;
using Minio;
using Minio.DataModel.Args;
using MongoDB.Driver;
using EResultResponse = DefaultRepository.Helpers.EResultResponse;
using File = DefaultRepository.Models.BaseModels.File;

namespace Core.Net9.Services.BaseServices
{
    public class FileMinioService : BaseService, IFileMinioService
    {

        private readonly IMinioClient _minio;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private DataContext _context;
        private MinioClient _minioClient;
        private MinioSetting _minioSetting;
        private BaseMongoDang<File, string> BaseMongoDang;
        public FileMinioService(
            DataContext context,
            IWebHostEnvironment hostingEnvironment,
            IMinioClient minio,
            IHttpContextAccessor contextAccessor) :
            base(context, contextAccessor)
        {
            _context = context;
            _minio = minio;
            _hostingEnvironment = hostingEnvironment;
            BaseMongoDang = new BaseMongoDang<File, string>(_context.Files);
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            IConfiguration _configuration = builder.Build();
            _minioSetting = _configuration.GetSection("MinioSettings").Get<MinioSetting>();
            _minioClient = (MinioClient)new MinioClient()
                .WithEndpoint(_minioSetting.End_Point)
                .WithCredentials(_minioSetting.Access_Key, _minioSetting.Secret_Key)
                .WithSSL()
                .Build();
        }

        public async Task<File> UploadFile(IFormFile file, string idCanBo, int index)
        {
            var key = String.Empty;
            try
            {
                if (file == null || (file != null && file.Length == 0))
                    throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

                var currentDate = DateTime.UtcNow.ToLocalTime();
                var subfolderName = $"{currentDate.Day}-{currentDate.Month}-{currentDate.Year}";
                var path = $"{idCanBo}/{subfolderName}/";
                key = Guid.NewGuid().ToString();
                string fileExtension = Path.GetExtension(file.FileName);

                var stream = file.OpenReadStream();
                var request = new PutObjectArgs()
                    .WithBucket(_minioSetting.Bucket)
                    .WithObject(path + key + fileExtension)
                    .WithStreamData(stream)
                    .WithObjectSize(stream.Length)
                    .WithContentType(_minioSetting.Content_Type);
                await _minioClient.PutObjectAsync(request);
                var result = await SaveFileAsyncMinio(file.FileName, key + fileExtension, path + key + fileExtension, path,
                                                              file.Length, fileExtension, path, idCanBo, index);
                return result;
            }
            catch (Exception e)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                       .WithMessage("Tải tệp tin thất bại.");
            }
            
        }

        public async Task<string> DeleteFile(string id)
        {
            var key = String.Empty;
            try
            {
                var file = _context.Files.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefault();
                if (file == null)
                    throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage(DefaultMessage.DATA_NOT_FOUND);

                var filePath = file.Path;
                key = file.SaveName;
                var request = new RemoveObjectArgs().WithBucket(_minioSetting.Bucket).WithObject(filePath);
                await _minioClient.RemoveObjectAsync(request);

                file.IsDeleted = true;
                var result = await BaseMongoDang.UpdateAsync(file);
            }
            catch (Exception e)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DELETE_FAILURE);
            }
            return key;
        }

        public async Task<byte[]> Dowload(string id)
        {
            
            try
            {
                var file = _context.Files.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefault();
                if (file == null)
                    throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage(DefaultMessage.DATA_NOT_FOUND);

                var filePath = file.Path;
                MemoryStream memoryStream = new MemoryStream();
                var localFilePath = Path.Combine(file.Path);
                var pathFile = Path.Combine(_hostingEnvironment.ContentRootPath, localFilePath);

                var request = new GetObjectArgs()
                                  .WithBucket(_minioSetting.Bucket)
                                  .WithObject(filePath)
                                  .WithCallbackStream((stream) => {
                                    stream.CopyToAsync(memoryStream);
                                  });
               var a =  await _minioClient.GetObjectAsync(request);
               // System.IO.File.WriteAllBytes($"{file.FileName}", memoryStream.ToArray());

                return memoryStream.ToArray();
                    
            }
            catch (ResponseMessageException ex)
            {
                return null; 
            }
            catch (Exception e)
            {
                return null; 
            }
        }

        public async Task<File> SaveFileAsyncMinio(string fileName, string saveName, string path, string pathFolder, long fileSize, string fileExt, string foreignKey, string idCanBo, int index)
        {
            var entity = new File();
            entity.FileName = fileName;
            entity.SaveName = saveName;
            entity.Path = path;
            entity.PathFolder = pathFolder;
            entity.Size = fileSize;
            entity.Ext = fileExt;
            entity.CreatedAt = DateTime.Now;
            entity.IsDeleted = false;
            entity.IsMinio = true;
            entity.index = index;
            entity.idCanBo = idCanBo;

            var result = await BaseMongoDang.CreateAsync(entity);

            if (result.Entity.Id == default || !result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                   .WithMessage(DefaultMessage.CREATE_FAILURE);

            return entity;
        }
    }
}