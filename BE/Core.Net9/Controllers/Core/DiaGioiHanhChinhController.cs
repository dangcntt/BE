using Core.Net9.Interfaces.Core;
using DefaultRepository.Exceptions;
using DefaultRepository.Helpers;
using DefaultRepository.NghiepVu;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.Net9.Controllers.Core
{
   [Route("api/v1/[controller]")]
    [Authorize]
    public class DiaGioiHanhChinhController : ControllerBase
    {
        private IDiaGioiHanhChinhService _diaGioiHanhChinhService;
        private string NameCollection = "DiaGioiHanhChinh";

        public DiaGioiHanhChinhController( IDiaGioiHanhChinhService service)
        {
            _diaGioiHanhChinhService = service;
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create([FromBody]  DiaGioiHanhChinhModel model)
        {
            try
            {
                var response = await   _diaGioiHanhChinhService.Create(model);
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.CREATE_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString).WithIsError(true)
                );
            }
        }

        [HttpPost]
        [Route("update")]
        public async Task<IActionResult> Update([FromBody] DiaGioiHanhChinhModel model)
        {
            try
            {
                var response = await   _diaGioiHanhChinhService.Update(model);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.UPDATE_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString).WithIsError(true)
                );
            }
        }

        [HttpPost]
        [Route("delete")]
        public async Task<IActionResult> Delete([FromBody] DiaGioiHanhChinhModel model)
        {
            try
            {
                await   _diaGioiHanhChinhService.Delete(model.Id);

                return Ok(
                    new ResultMessageResponse()
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.DELETE_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode)
                        .WithMessage(ex.ResultString).WithIsError(true)
                );
            }
        }

        [HttpGet]
        [Route("get-list-Child/{code}")]
        public async Task<IActionResult> GetListChild(string code)
        {
            try
            {
                var response = await _diaGioiHanhChinhService.GetListChildByCode(code);
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.UPDATE_SUCCESS)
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

        [HttpGet]
        [Route("get-list-by-level/{id}")]
        public async Task<IActionResult> GetListByLevel(int  id = 0)
        {
            try
            {
                var response = await _diaGioiHanhChinhService.GetListByLevel(id);
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.UPDATE_SUCCESS)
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

        [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var response = await _diaGioiHanhChinhService.GetById(id);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.GET_DATA_SUCCESS)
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

