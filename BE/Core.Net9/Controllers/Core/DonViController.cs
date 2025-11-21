using Core.Net9.Data;
using Core.Net9.Interfaces.Core;
using Core.Net9.ViewModels;
using DefaultRepository.Exceptions;
using DefaultRepository.Helpers;
using DefaultRepository.NghiepVu;
using DefaultRepository.Params;
using DefaultRepository.Params.BaseParam;
using Microsoft.AspNetCore.Mvc;
using EResultResponse = DefaultRepository.Helpers.EResultResponse;

namespace Core.Net9.Controllers.Core
{
    [Route("api/v1/[controller]")]
   // [Authorize]
    public class DonViController : ControllerBase
    {
        private IDonViService _donViService;
        public DonViController(IDonViService donViService, DataContext context)
        {
            _donViService = donViService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create([FromBody] DonVi model)
        {
            try
            {
                var response = await _donViService.Create(model);
                return Ok(
                    new ResultResponse<DonVi>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.CREATE_SUCCESS)
                );
            }
            catch (ResponseMessageException ex)
            {
                return Ok(
                    new ResultMessageResponse().WithCode(ex.ResultCode).WithIsError(true)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [Route("update")]
        public async Task<IActionResult> Update([FromBody] DonVi model)
        {
            try
            {
                var response = await _donViService.Update(model);
                return Ok(
                    new ResultResponse<DonVi>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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

        [HttpPost]
        [Route("delete")]
        public async Task<IActionResult> Delete([FromBody] DonVi model)
        {
            try
            {
                await  _donViService.Delete(model.Id);

                return Ok(
                    new ResultMessageResponse()
                        .WithCode(EResultResponse.SUCCESS.ToString())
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
        [Route("get-by-id/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var response = await _donViService.GetById(id);

                return Ok(
                    new ResultResponse<DonVi>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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

        [HttpGet]
        [Route("get-update-ma-co-quan")]
        public async Task<IActionResult> UpdateMaCoQuan()
        {
            try
            {
                var response = await _donViService.UpdateMaDonVi();

                return Ok(
                    new ResultResponse<DonVi>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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

        [HttpGet]
        [Route("get-update-sort-don-vi")]
        public async Task<IActionResult> UpdateSortDonVi()
        {
            try
            {
                var response = await _donViService.UpdateSortDonVi();

                return Ok(
                    new ResultResponse<DonVi>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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

        [HttpGet]
        [Route("get-update-ma-co-quan-h")]
        public async Task<IActionResult> UpdateMaCoQuanH()
        {
            try
            {
                var response = await _donViService.UpdateMaDonViH();

                return Ok(
                    new ResultResponse<DonVi>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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

        [HttpPost]
        [Route("get-list-dv-by-id")]
        public async Task<IActionResult> GetListDVById([FromBody] DonViParam param)
        {
            try
            {
                var response = await _donViService.GetListDVById(param);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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

        [HttpGet]
        [Route("get-don-vi-su-dung/{id}")]
        public async Task<IActionResult> GetDonViSuDung(string id)
        {
            try
            {
                var response = await _donViService.GetListDVSuDung(id);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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

        [HttpGet]
        [Route("getTree")]
        public async Task<IActionResult> GetTree()
        {
            try
            {
                var response = await _donViService.GetTree();
                return Ok(
                    new ResultResponse<List<DonViTreeVM>>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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
        [Route("getTreeAll")]
        public async Task<IActionResult> GetTreeAll()
        {
            try
            {
                var response = await _donViService.GetTreeAll();
                return Ok(
                    new ResultResponse<List<DonViTreeVM>>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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
        [Route("getMaDonViCha")]
        public async Task<IActionResult> GetMaDonViCha()
        {
            try
            {
                var response = await _donViService.GetCodeDVCha();
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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
        [Route("UpdateCapDV")]
        public async Task<IActionResult> UpdateCapDV()
        {
            try
            {
                var response = await _donViService.UpdateCapDv();
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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
        [Route("Update_Is_Sync")]
        public async Task<IActionResult> UpdateIsSync()
        {
            try
            {
                var response = await _donViService.UpdateIsSyncQG();
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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
        [Route("getAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _donViService.GetAll();
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(response)
                        .WithIsError(false)
                        .WithCode(EResultResponse.SUCCESS.ToString())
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
    }
}
