using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Models.BaseModels;
using Core.Net9.ViewModels;
using DefaultRepository.Constant;
using DefaultRepository.Exceptions;
using DefaultRepository.FromBodyModels;
using DefaultRepository.Helpers;
using DefaultRepository.Params.BaseParam;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.Net9.Controllers.BaseControllers
{
    [Route("api/v1/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create([FromBody] User model)
        {
            try
            {
                var response = await _userService.Create(model);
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
                        .WithIsError(true)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [Route("create-user-sync-local")]
        public async Task<IActionResult> CreateUserSyncLocalShort([FromBody] UserSyncLocalShort model)
        {
            try
            {
                var response = await _userService.CreateSyncLocal(model);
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
                        .WithIsError(true)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [Route("update")]
        public async Task<IActionResult> Update([FromBody] User model)
        {
            try
            {
                var response = await _userService.Update(model);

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
                        .WithIsError(true)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [Route("update-unitRole")]
        public async Task<IActionResult> UpdateUnitRole([FromBody] User model)
        {
            try
            {
                var response = await _userService.UpdateRole(model);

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
                        .WithIsError(true)
                        .WithMessage(ex.ResultString)
                );
            }
        }

        [HttpPost]
        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _userService.Delete(id);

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
                var data = await _userService.GetById(id);

                return Ok(
                    new ResultResponse<dynamic>()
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
        [Route("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _userService.Get();

                return Ok(
                    new ResultResponse<IEnumerable<User>>()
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
        public async Task<IActionResult> GetPagingParam([FromBody] UserPaging param)
        {
            try
            {
                var data = await _userService.GetPaging(param);

                return Ok(
                    new ResultResponse<PagingModel<User>>()
                        .WithData(data)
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

        [HttpPost]
        [Route("get-paging-params-user-is-deleted")]
        public async Task<IActionResult> GetPagingParamUserIsDeleted([FromBody] UserPaging param)
        {
            try
            {
                var data = await _userService.GetPagingUserIdDeleted(param);

                return Ok(
                    new ResultResponse<PagingModel<User>>()
                        .WithData(data)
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

        [HttpPost]
        [Route("change-profile")]
        public async Task<IActionResult> ChangeProfile([FromBody] User model)
        {
            try
            {
                var data = await _userService.ChangeProfile(model);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage("Cập nhật thông tin thành công.")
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
        [Route("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] IdFromBodyModel model)
        {
            try
            {
                var data = await _userService.ResetPassword(model);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage("Cập nhật mật khẩu thành công.")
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
        [Route("lock-account")]
        public async Task<IActionResult> LockAccount([FromBody] IdLockAccountFromBodyModel model)
        {
            try
            {
                var data = await _userService.LockAccount(model);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage("Cập nhật mật khẩu thành công.")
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
        [Route("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] UserVM model)
        {
            try
            {
                var data = await _userService.ChangePassword(model);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
                        .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                        .WithMessage("Đổi mật khẩu thành công.")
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
        [Route("get-by-email/{email}")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            try
            {
                var data = await _userService.GetByEmail(email);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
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

        [HttpPost]
        [Route("create-user-by-don-vi")]
        public async Task<IActionResult> CreateUserByDonVi([FromBody] IdFromBodyModel model)
        {
            try
            {
                var data = await _userService.CreateUserByDonVi(model);

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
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

        [HttpGet]
        [Route("get-default-password")]
        public async Task<IActionResult> GetDefaultPassword()
        {
            try
            {
                var data = DefaultPassword.Password;

                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(data)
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

        [HttpGet]
        [Route("reset-avatar/{id}")]
        public async Task<IActionResult> ResetAvatar(string id)
        {
            try
            {
                var data = await _userService.ResetAvatar(id);
                if (data) {
                    return Ok(
                        new ResultResponse<dynamic>()
                            .WithData(data)
                            .WithCode(DefaultRepository.Helpers.EResultResponse.SUCCESS.ToString())
                            .WithMessage(DefaultMessage.UPDATE_SUCCESS)
                    );
                }
                else
                {
                    return Ok(
                        new ResultResponse<dynamic>()
                            .WithData(data)
                            .WithCode(DefaultRepository.Helpers.EResultResponse.FAIL.ToString())
                            .WithMessage(DefaultMessage.UPDATE_FAILURE)
                    );
                }
                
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