using File = DefaultRepository.Models.BaseModels.File;

namespace Core.Net9.Interfaces.BaseInterfaces
{
    public interface IFileMinioService
    {
        public Task<File> UploadFile(IFormFile file, string idCanBo, int index);

        public Task<string> DeleteFile(string id);

        public Task<byte[]> Dowload(string id);
    }
}
