namespace DefaultRepository.Helpers
{
    public class OtpData
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Token { get; set; }
        public string ApplicationTitle { get; set; }
        public string UserName { get; set; }
    }    
    public class SendSmsOtpRequest
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string ApplicationTitle { get; set; }
    }
    public class SendSmsContentRequest : SendSmsOtpRequest
    {
        public string Content { get; set; }
    }
    public class SendSmsContentTemplateRequest : SendSmsContentRequest
    {
        public long TemplateId { get; set; }
    }
    public class SmsPasswordRequest : SendSmsOtpRequest
    {
        public string Password { get; set; }
    }
    public class OtpDataSuccess
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Token { get; set; }
    }
    public enum EResultString
    {
        SUCCESSFUL,
        FAIL,
        ERROR
    }
    public class ResetPasswordRequest
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Token { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}