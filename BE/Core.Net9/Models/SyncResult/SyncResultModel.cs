using DefaultRepository.Models.BaseModels;

namespace Core.Net9.Models.SyncResult
{
    public class SyncResultModel : Audit, TEntity<string>
    {
        public string Timestamp { get; set; }
    
        public string Status { get; set; }
    
        public  string Message { get; set; }
    
        public string TransactionId { get; set; }
        
        public List<Details> Details { get; set; } = new List<Details>();
    
        public string ActionType { get; set; }
    

        public string SoCccd { get; set; }

        public string FullName { get; set; }
        
        public string DonViId { get; set; }
    
        public bool Success { get; set; } = false;
    
        public SyncResultModel()
        {
        }

        

    }
    public class TokenResultModel
    {
        public string  access_token { get; set; }
        
        public string scope { get; set; }
        
        public string token_type { get; set; }
    
        public string expires_in { get; set; }
    }


    public class SyncResultModelShort
    {
        public string  Id { get; set; }
        
        public string TransactionId { get; set; }
        
        public string Timestamp { get; set; }
    
        public string Status { get; set; }
    
        public  string Message { get; set; }

        public SyncResultModelShort(SyncResultModel model)
        {
            Id = model.Id;
            TransactionId = model.TransactionId;
            Timestamp = model.Timestamp;
            Status = model.Status;
            Message = model.Message;
            
            
        }
        
        public SyncResultModelShort(string message)
        {
            Status = "100";
            Message = message;
        }
    }


    public class Details
    {
        public string Field { get; set; }
        public string Message { get; set; }

        public Details(string field, string message)
        {
            this.Field = field;
            this.Message = message;
        }
    }
}

