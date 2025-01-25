using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMngment.Controllers.Common;
using TaskMngment.Interface.ServiceInterface;

namespace TaskMngment.Controllers
{
    [Route("api/[controller]")]
    public class CommonController : BaseController
    {
        private readonly ICommonService commonService;
        public CommonController(ICommonService commonService)
        {
            this.commonService = commonService;
        }

        [HttpGet]
        [Authorize()]
        [Route("GetAllTaskStatus")]
        public async Task<IActionResult> GetAllTaskStatus()
        {
            var taskstatus = await commonService.GetAllTaskStatus();
            return Ok(taskstatus);
        }

        [HttpGet]
        [Authorize()]
        [Route("GetAllPriority")]
        public async Task<IActionResult> GetAllPriority()
        {
            var taskstatus = await commonService.GetAllPriority();
            return Ok(taskstatus);
        }
    }
}
