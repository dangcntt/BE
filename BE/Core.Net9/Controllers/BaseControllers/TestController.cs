using DefaultRepository.Exceptions;
using DefaultRepository.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Core.Net9.Controllers.BaseControllers
{
    public class TestController : ControllerBase
    {
        public TestController(){}

        [HttpGet]
        [Route("test")]
        public async Task<IActionResult> Test()
        {
            try
            {
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.CREATE_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithIsError(true)
                        .WithMessage(ex.ResultString)
                );
            }
        }
    }
   
}