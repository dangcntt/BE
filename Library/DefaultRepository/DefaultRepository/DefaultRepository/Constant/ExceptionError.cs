using System;
using DefaultRepository.Exceptions;
using DefaultRepository.Helpers;

namespace DefaultRepository.Constant
{
    public static class ExceptionError
    {
        public static dynamic Exception(Exception e)
        {
            if (e.Message.Contains("is not a valid 24 digit hex string."))
            {
                return  new ResponseMessageException().WithCode(Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.EXCEPTION);
            }
            if (e.Message.Contains("Object reference not set to an instance of an object."))
            {
                return  new ResponseMessageException().WithCode(Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage("Cấu trúc gói tin không đúng quy định! Có một số thuộc tính sai so với khai báo của hệ thống ");
            }
            return new ResponseMessageException().WithCode(Exceptions.EResultResponse.FAIL.ToString()).WithMessage(e.Message);
        }
    }
}

