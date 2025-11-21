using DefaultRepository.Models.BaseModels;
using File = DefaultRepository.Models.BaseModels.File;

namespace Core.Net9.Interfaces.BaseInterfaces
{
    public interface IFileService
    {
        Task<File> SaveFileAsync(string filePath, string fileName, string newFileName, string fileExt, long fileSize);

        Task<dynamic> GetListFilesById(string id);

        Task<bool> DeleteFilesById(string id);

        File GetById(string id);

        Task<bool> DeletedFiles(List<FileShort> list);
    }
}