using Core.Net9.Services.BaseServices;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;

namespace Core.Net9.Interfaces.BaseInterfaces
{
    public interface ILoggingService
    {
        //Task<bool> Create(string collectionName , string action , string content, string result, string bsonElementId ,string bsonElementValue );

        Task<bool> SaveChanges(bool clear = false);

        LoggingService WithCollectionName(string collectionName);

        LoggingService WithContent(string content);

        LoggingService WithAction(string action);
        
        LoggingService WithActionResult(string actionResult);

        LoggingService WithBsonElementId(string bsonElementId);
        
        LoggingService WithBsonElementValue(string bsonElementValue);
        
        Task<Logging> GetById(string id);

        Task<Logging> Create(string content);

        Task<dynamic> GetPaging(LoggingPaging param);
    }
}