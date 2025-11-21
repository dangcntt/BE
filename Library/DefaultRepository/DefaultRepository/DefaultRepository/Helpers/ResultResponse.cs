using System.Collections.Generic;

namespace DefaultRepository.Helpers
{
    public class ResultMessageResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        
        public bool IsError { get; set; }
        public IEnumerable<string> Errors { get; set; }
        
        
        public dynamic Detail { get; set; }
        
        public ResultMessageResponse WithCode(string resultCode)
        {
            if (!string.IsNullOrEmpty(resultCode))
            {
                Code = resultCode;
            }

            return this;
        }
        public ResultMessageResponse WithMessage(string resultString)
        {
            if (!string.IsNullOrEmpty(resultString))
            {
                Message = resultString;
            }

            return this;
        }
        
        public ResultMessageResponse WithIsError(bool isError)
        {
            if (isError != default)
            {
                IsError = isError;
            }

            return this;
        }
        
        public ResultMessageResponse WithErrors(IEnumerable<string> errors)
        {
            if (errors != default)
            {
                Errors = errors;
            }

            return this;
        }
        
        public ResultMessageResponse WithDetail(dynamic listError)
        {
            if (listError.Count > 0 )
            {
                Detail = listError;
            }

            return this;
        }

    }
    public class ResultResponse<T> : ResultMessageResponse
    {
        public T Data { get; set; }
        
        
        public string Message { get; set; }
        
        public ResultResponse<T> WithData(T data)
        {
            if (data != null)
            {
                Data = data;
            }

            return this;
        }
        public ResultMessageResponse WithMessage(string message)
        {
            if (message != null)
            {
                Message = message;
            }

            return this;
        }
        
    }
    
    
    
    

    public enum EResultResponse
    {
        SUCCESS,
        FAIL,
        ERROR,
        DUMPLICATE,
        DUPLICATE,
        PARAM_ERROR,
        NAME_EXIST,
        NOT_EXIST,
    }
}