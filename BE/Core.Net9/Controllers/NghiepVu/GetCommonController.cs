using Core.Net9.Interfaces.NghiepVu;
using DefaultRepository.Exceptions;
using DefaultRepository.Helpers;
using Microsoft.AspNetCore.Mvc;
using EResultResponse = DefaultRepository.Helpers.EResultResponse;

namespace Core.Net9.Controllers.NghiepVu
{
    [Route("api/v1/[controller]")]
    // [Authorize]
    public class GetCommonController : ControllerBase
    {
        private ICategoryService _categoryService;
        private string NameCollection = "Bac";

        public GetCommonController(ICategoryService service)
        {
            // string collectionName = "BacCollectionName";
            _categoryService = service;
        }

        [HttpPost]
        [Route("GetCommon")]
        public async Task<IActionResult> GetCommon_GetCommon([FromBody] Dictionary<string, int> data)
        {
            try
            {
                Dictionary<string, dynamic> res = new Dictionary<string, dynamic>();
                foreach (KeyValuePair<string, int> entry in data)
                {
                    string key = entry.Key;
                    try
                    {
                        if (entry.Value == 1)
                        {
                            _categoryService.GetNameCollection(key);
                            var list  = await _categoryService.GetAllCompact();
                            res.Add(key,list);
                        }
                    }
                    catch (Exception) { }
                }
                return Ok(
                    new ResultResponse<dynamic>()
                        .WithData(res)
                        .WithCode(EResultResponse.SUCCESS.ToString())
                        .WithMessage(DefaultMessage.GET_DATA_SUCCESS)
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
    }
}
