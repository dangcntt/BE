using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;
using DefaultRepository.Models.BaseModels;
using MongoDB.Driver;
using EResultResponse = DefaultRepository.Helpers.EResultResponse;
using File = DefaultRepository.Models.BaseModels.File;

namespace Core.Net9.Services.BaseServices
{
    public class FileService :  BaseService, IFileService
    {
    private DataContext _context;
    private BaseMongoDang<File, string> BaseMongoDang;
    private ILoggingService _logger;
    private readonly IFileMinioService _fileMinioService;
    IMongoCollection<File> _collection;
    
    public FileService(
        ILoggingService logger,
        DataContext context,
        IFileMinioService fileMinioService,
        IHttpContextAccessor contextAccessor) :
        base(context, contextAccessor)
    {
        _context = context;
        BaseMongoDang = new BaseMongoDang<File, string>(_context.Files);
        _collection = context.Files;
        _fileMinioService = fileMinioService;
        }

        public File GetById(string id)
        {
            return _collection.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefault();
        }

        public async Task<dynamic> GetListFilesById(string id)
        {
             return await  _collection.Find(x => x.idCanBo == id && !x.IsDeleted ).ToListAsync();
        }

        public async Task<File> SaveFileAsync(string filePath, string FileName, string newFileName,
            string fileExt, long fileSize)
        {
            var entity = new File();
            entity.FileName = FileName;
            entity.SaveName = newFileName;
            entity.Path = filePath;
            entity.Size = fileSize;
            entity.Ext = fileExt;
            entity.CreatedAt = DateTime.Now;
            entity.IsDeleted = false;
    //        await _collection.InsertOneAsync(entity);

            var result = await BaseMongoDang.CreateAsync(entity);
            
            if (result.Entity.Id == default || !result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);

            return entity;
        }

        public async Task<bool> DeleteFilesById(string id)
        {
            if ( id == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            var entity = _context.Files.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefault();
         
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            if (entity.IsMinio == true)
            {
                await _fileMinioService.DeleteFile(entity.Id);
                return true;
            }
            entity.IsDeleted = true; 
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
                return false;
            return true;
        }

        public async Task<bool> DeletedFiles(List<FileShort> list)
        {
            if (list == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            foreach (var item in list)
            {
                var entity = _context.Files.Find(x => x.Id == item.FileId).FirstOrDefault();
                if (entity == default)
                    throw new ResponseMessageException()
                        .WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage(DefaultMessage.DATA_NOT_FOUND);
                entity.IsDeleted = true;
                var result = await BaseMongoDang.UpdateAsync(entity);
                if (!result.Success)
                    return false;

                if (Directory.Exists(entity.PathFolder))
                {
                    Directory.Delete(entity.PathFolder, true);
                }
            }
            return true;
        }
    }
}