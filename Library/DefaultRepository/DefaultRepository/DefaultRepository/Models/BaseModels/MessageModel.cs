namespace DefaultRepository.Models.BaseModels
{
    public class MessageModel
    {
        public dynamic Data { get; set; }
        
        public string MessageString { get; set; }
        
        public MessageModel(dynamic data, string messageString)
        {
            Data = data;
            MessageString = messageString;
        }
    }
    

}
