using System.Net;
using System.Net.Http.Headers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Xabe.FFmpeg;
using DefaultRepository.Helpers;
using DefaultRepository.Exceptions;
using EResultResponse = DefaultRepository.Helpers.EResultResponse;
using DefaultRepository.Models.BaseModels;
using File = DefaultRepository.Models.BaseModels.File;
using Core.Net9.Interfaces.BaseInterfaces;
// using PAKN.WebAPI.Exceptions;

namespace Core.Net9.Controllers.BaseControllers
{
    [Route("api/[controller]")]
    // [Authorize]
    public class FilesController : Controller
    {
        private readonly IFileService _fileService;
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IFileMinioService _fileMinioService;
     
        public FilesController(
            IFileService fileService, 
            IWebHostEnvironment hostingEnvironment,
            IFileMinioService fileMinioService,
            IUserService userService
            )
        {
            _fileService = fileService;
            _hostingEnvironment = hostingEnvironment;
            _userService = userService;
            _fileMinioService = fileMinioService;
        }


        [HttpPost]
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        [Route("~/api/v1/files/uploadAvatar")]
        public async Task<IActionResult> UploadFileAvatar(int index, string id)
        {
            try
            {
                var files = HttpContext.Request.Form.Files.Count > 0 ? HttpContext.Request.Form.Files : null;
                IFormFile file = null;
                if (files != null && files.Count > 0)
                {
                    file = files[0];
                }
                if (file != null && file.Length > 0)
                {
                    var result = await _fileMinioService.UploadFile(file, id, index);
                    return Ok(
                       new ResultResponse<dynamic>()
                           .WithCode(EResultResponse.SUCCESS.ToString())
                           .WithMessage("Tải tệp tin thành công.")
                   );
                }
                return Ok(
                    new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("Tải tệp tin thất bại.")
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        [Route("~/api/v1/files/uploadType")]
        public async Task<IActionResult> UploadFileTypes(int index, string idCanBo)
        {
            try
            {
                var files = HttpContext.Request.Form.Files.Count > 0 ? HttpContext.Request.Form.Files : null;
                IFormFile file = null;
                if (files != null && files.Count > 0)
                {
                    if (files[0].Length == 0)
                        return Ok(new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                            .WithMessage("Tải tệp tin rỗng không thể tải vào hệ thống !"));
                    file = files[0];
                }
                
                var fileName = Path.GetFileName(file.FileName);
                FileInfo fileInfo = new FileInfo(fileName);
                var extFile = fileInfo.Extension;
                if (fileName.Length > 100)
                {
                    new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("Tên tệp tin quá dài.");
                }

                if (!Constants.EXT_PDF.Contains(extFile))
                {
                    new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("Tải tệp tin không đúng định dạng PDF.");
                }
                
                if (files != null && files.Count > 0)
                {
                    if (files[0].Length == 0)
                        return Ok(new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                            .WithMessage("Tải tệp tin rỗng không thể tải vào hệ thống !"));
                    file = files[0];
                }

                if (file != null && file.Length > 0)
                {
                
                    var result = await _fileMinioService.UploadFile(file, idCanBo, index);
                    return Ok(
                        new ResultResponse<dynamic>()
                            .WithData(result)
                            .WithCode(EResultResponse.SUCCESS.ToString())
                            .WithMessage("Tải tệp tin thành công.")
                        );
                }
                return Ok(
                    new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("Tải tệp tin thất bại.")
                    );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        [Route("~/api/v1/files/uploadMulti")]
        public async Task<IActionResult> UploadFileMulti()
        {
            try
            {
                FFmpeg.SetExecutablesPath("C:/ffmpeg/bin");
                var uploadDirecotroy = "files/";
                var uploadPath = Path.Combine(_hostingEnvironment.ContentRootPath, uploadDirecotroy);
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);
                var files = HttpContext.Request.Form.Files.Count > 0 ? HttpContext.Request.Form.Files : null;
                var dateTime = DateTime.UtcNow.ToString("yyyy_MM_dd_HH_mm_ss");
                var path = Path.Combine(_hostingEnvironment.ContentRootPath, uploadDirecotroy, dateTime);
                IFormFile file = null;
                if (files != null && files.Count > 0)
                {
                    List<File> modelFiles = new List<File>();
                    foreach (var item in files)
                    {
                        if (item != null)
                        {
                            var fileName = Path.GetFileName(item.FileName);
                            FileInfo fileInfo = new FileInfo(fileName);
                            var extFile = fileInfo.Extension;
                            if (fileName.Length > 100)
                            {
                                throw new Exception("Tên tệp tin quá dài.");
                            }

                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            if (Constants.EXT_DOCS.Contains(extFile) || Constants.EXT_IMAGES.Contains(extFile))
                            {
                                var newFileName = Guid.NewGuid().ToString() + extFile;
                                var relativePath = Path.Combine("", dateTime, newFileName);
                                var filePath = Path.Combine(uploadDirecotroy, relativePath);

                                using (var strem = System.IO.File.Create(filePath))
                                {
                                    item.CopyTo(strem);
                                }

                                var result =
                                    await _fileService.SaveFileAsync(filePath, fileName, newFileName, extFile, item.Length);
                                modelFiles.Add(result);
                            }
                            else
                            {
                                var newFileName = Guid.NewGuid().ToString() + extFile;
                                var relativePath = Path.Combine("", dateTime, newFileName);
                                var filePath = Path.Combine(uploadDirecotroy, relativePath);

                                var newFileNameTemp = Guid.NewGuid().ToString() + ".mp4";
                                var relativePathTemp = Path.Combine("", dateTime, newFileNameTemp);
                                var filePathTemp = Path.Combine(uploadDirecotroy, relativePathTemp);
                                string thumbnailId = null;

                                using (var strem = System.IO.File.Create(filePath))
                                {
                                    await item.CopyToAsync(strem);
                                }
                            }
                        }
                    }
                    return Ok(
                        new ResultResponse<List<File>>()
                            .WithData(modelFiles)
                            .WithCode(EResultResponse.SUCCESS.ToString())
                            .WithMessage("Tải tệp tin thành công!")
                    );
                }
                return Ok(
                    new ResultMessageResponse()
                        .WithCode(EResultResponse.ERROR.ToString())
                        .WithMessage("Tải tệp tin thất bại!")
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
            catch (Exception ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode("ERROR")
                        .WithMessage(ex.Message)
                );
            }
        }
        
        [HttpGet]
        [Route("~/api/v1/files/get-list-files-by-id/{id}")]
        public async Task<IActionResult> GetFilesById(string id)
        {
            try
            {
                var data = await _fileService.GetListFilesById(id);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
                        .WithCode(EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.GET_DATA_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpGet]
        [Route("~/api/v1/files/view/{id}")]
        public async Task<IActionResult> ViewFile(string id)
        {
            HttpResponseMessage result = null;
            MemoryStream memory = new MemoryStream();
            var pathFile = "";
            try
            {
                var data = _fileService.GetById(id);
                if (data == null) return null;
                if (data != null && data.IsMinio == true)
                {
                    var memorystream = await _fileMinioService.Dowload(data.Id);
                    if (memorystream != null)
                    {
                        return File(memorystream, "application/octet-stream", Path.GetFileName(data.FileName));
                    }

                    return Ok(
                        new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                            .WithMessage(DefaultMessage.GET_DATA_FAILURE)
                    );

                }
                if (data != null)
                {                   
                    var localFilePath = Path.Combine(data.Path);
                    pathFile = Path.Combine(_hostingEnvironment.ContentRootPath, localFilePath);
                    var filename = data.FileName;
                    if (!System.IO.File.Exists(pathFile))
                    {
                        result = new HttpResponseMessage(HttpStatusCode.Gone);
                    }
                    else
                    {
                        var info = System.IO.File.GetAttributes(pathFile);
                        result = new HttpResponseMessage(HttpStatusCode.OK);
                        result.Content = new StreamContent(new FileStream(pathFile, FileMode.Open, FileAccess.Read));
                        result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                        result.Content.Headers.Add("x-filename", filename);
                        result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline");
                        result.Content.Headers.ContentDisposition.FileName = filename;
                        using (FileStream stream = new FileStream(pathFile, FileMode.Open, FileAccess.Read))
                        {
                            await stream.CopyToAsync(memory);
                        }

                        memory.Position = 0;
                    }
                }

                return File(memory, "application/octet-stream", Path.GetFileName(data.FileName));
            }
            catch (Exception ex)
            {
                return Ok(new HttpResponseMessage(HttpStatusCode.BadRequest));
            }
        }

        [HttpGet]
        [Route("~/api/v1/files/download/{id}")]
        public async Task<IActionResult> Download(string id)
        {
            HttpResponseMessage result = null;
            MemoryStream memory = new MemoryStream();
            var pathFile = "";
            try
            {
                var data = _fileService.GetById(id);
                
                if (data != null)
                {
                    var localFilePath = Path.Combine(data.Path);
                    pathFile = Path.Combine(_hostingEnvironment.ContentRootPath, localFilePath);
                    var filename = data.FileName;
                    if (!System.IO.File.Exists(pathFile))
                    {
                        result = new HttpResponseMessage(HttpStatusCode.Gone);
                    }
                    else
                    {
                        var info = System.IO.File.GetAttributes(pathFile);
                        result = new HttpResponseMessage(HttpStatusCode.OK);
                        result.Content = new StreamContent(new FileStream(pathFile, FileMode.Open, FileAccess.Read));
                        result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                        result.Content.Headers.Add("x-filename", filename);
                        result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline");
                        result.Content.Headers.ContentDisposition.FileName = filename;
                        using (FileStream stream = new FileStream(pathFile, FileMode.Open, FileAccess.Read))
                        {
                            await stream.CopyToAsync(memory);
                        }
                        memory.Position = 0;
                    }
                }

                return File(memory, "application/octet-stream", Path.GetFileName(pathFile));
            }
            catch (Exception ex)
            {
                return Ok(new HttpResponseMessage(HttpStatusCode.BadRequest));
            }
        }

        [HttpPost]
        [Route("~/api/v1/files/delete-list-files")]
        public async Task<IActionResult> Create([FromBody] List<FileShort> list)
        {
            try
            {
                var data = await _fileService.DeletedFiles(list);
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
                        .WithCode(EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.CREATE_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpGet]
        [Route("~/api/v1/files/delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var data = await _fileService.DeleteFilesById(id);
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
                        .WithCode(EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.CREATE_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        [Route("~/api/v1/files/uploadAvatarUser")]
        public async Task<IActionResult> UploadFileAvatarUser(string id)
        {
            try
            {
                var files = HttpContext.Request.Form.Files.Count > 0 ? HttpContext.Request.Form.Files : null;
                IFormFile file = null;
                if (files != null && files.Count > 0)
                {
                    file = files[0];
                }
                if (file != null && file.Length > 0)
                {
                    var fileRespond = await _fileMinioService.UploadFile(file, id, 0);
                    var avatar = _userService.ChangeAvatar(fileRespond.Id, id).Result;
                    if (avatar)
                    {
                        return Ok(
                            new ResultResponse<File>()
                                .WithCode(EResultResponse.SUCCESS.ToString())
                                .WithMessage("Tải tệp tin thành công.")
                        );
                    }
                    else
                    {
                        return Ok(
                            new ResultMessageResponse()
                                .WithCode(EResultResponse.FAIL.ToString())
                                .WithMessage("Tải tệp tin thất bại.")
                        );
                    }
                }
                return Ok(
                    new ResultMessageResponse().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("Tải tệp tin thất bại.")
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }
    }
}

