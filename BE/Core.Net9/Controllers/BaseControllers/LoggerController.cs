using Core.Net9.Interfaces.BaseInterfaces;
using DefaultRepository.Exceptions;
using DefaultRepository.Helpers;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;
using Microsoft.AspNetCore.Mvc;

namespace Core.Net9.Controllers.BaseControllers
{
    [Route("api/v1/[controller]")]
    // [Authorize]
    public class LoggerController : ControllerBase
    {
        private ILoggingService _logger;
        public LoggerController(ILoggingService logger)
        {
            _logger = logger;
        }
         [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var data = await _logger.GetById(id);

                return Ok(
                    new ResultResponse<Logging>()
                        .WithData(data)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.GET_DATA_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [Route("get-paging-params")]
        public async Task<IActionResult> GetPagingParam([FromBody] LoggingPaging param)
        {
            try
            {
                var data = await _logger.GetPaging(param);

                return Ok(
                    new ResultResponse<PagingModel<Logging>>()
                        .WithData(data)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.GET_DATA_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }
        
        
        [HttpGet]
        [Route("test")]
        public async Task<IActionResult> GetTest()
        {
            try
            {
                return Ok(
                    new ResultResponse<PagingModel<Logging>>()
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.GET_DATA_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString)
                );
            }
        }

    }
}