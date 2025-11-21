using DefaultRepository.Models.BaseModels;

namespace DefaultRepository.Models.BaseModels
{
    public class Logging : Audit, TEntity<string>
    {
        public string CollectionName { get; set; }
        public string Action { get; set; } // EActionLog
        public string ContentLog { get; set; }
        public string ActionResult { get; set; } // EActionResultLog
        
        public string NameActionResult { get; set; } // EActionResultLog
        
        public string FullName { get; set; }
        public string DonViId { get; set; }
        public string DonViName { get; set; }
        
        public string BsonElementId { get; set; }
        
        public string BsonElementValue { get; set; }
        
        
        public Logging(){}
        
    }
    public enum EActionLog
    {
        Unknown,
        CREATED,
        UPDATED,
        DELETED,
        LOCKACCOUNT,
        LOGIN
    }
    public enum EActionResultLog
    {
        SUCCESS,
        FAIL
    }
    
    
}