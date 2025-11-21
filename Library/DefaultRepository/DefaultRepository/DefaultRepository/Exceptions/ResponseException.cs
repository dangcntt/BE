using System;
using System.Collections.Generic;
using DefaultRepository.Models.BaseModels;
using FluentValidation.Results;

namespace DefaultRepository.Exceptions
{
    public class ResponseMessageException : Exception
    {
        public string ResultCode { get; set; }
        public string ResultString { get; set; }
        
        public List<ErrorModel> Error { get; set; } = new List<ErrorModel>();
        
        
        public List<IssueImportModel> ErrorImport { get; set; } = new List<IssueImportModel>();

        public ResponseMessageException()
        {
            
        }
        public ResponseMessageException(string resultCode, string resultString)
        {
            ResultCode = resultCode;
            ResultString = resultString;
        }

        public ResponseMessageException WithCode(string code)
        {
            if (!string.IsNullOrEmpty(code))
            {
                ResultCode = code;
            }

            return this;
        }
        
        public ResponseMessageException WithMessage(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                ResultString = message;
            }

            return this;
        }
        
        
        
        public ResponseMessageException WithValidationImportResult(List<IssueImportModel> list)
        {
            if (list != null && list.Count > 0 )
            {
                ErrorImport = list;
            }
            return this;
        }
        
        
        public ResponseMessageException WithValidationResult(ValidationResult message)
        {
            if (message != null)
            {
                foreach (var item in message.Errors)
                {
                    Error.Add(new ErrorModel(item.PropertyName , item.ErrorMessage));
                }
            }
            return this;
        }
    }
    public class ResponseException<T> : ResponseMessageException
    {
        public T Data { get; set; }

        public ResponseException()
        {
            
        }
        public ResponseException(string resultCode, string resultString, T data) : base(resultCode, resultString)
        {
            Data = data;
        }
        
        public ResponseMessageException WithData(T data)
        {
            if (data != null)
            {
                Data = data;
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
        AUTHENTICATION
    }
}