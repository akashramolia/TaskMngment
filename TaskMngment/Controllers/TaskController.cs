using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMngment.Controllers.Common;
using TaskMngment.Interface.ServiceInterface;
using TaskMngment.Model;
using TaskMngment.Service;

namespace TaskMngment.Controllers
{
    [Route("api/[controller]")]
    public class TaskController : BaseController
    {
        private readonly ITaskService taskService;
        public TaskController(ITaskService taskService)
        {
            this.taskService = taskService;
        }

        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            return Ok();   
        }

        [HttpGet]
        [Authorize()]
        [Route("Get/{CompanyId}")]
        public async Task<IActionResult> Get(int CompanyId)
        {
            var task = await taskService.GetAll(CompanyId);
            return Ok(task);
        }

        [HttpPost]
        [Authorize()]
        [Route("Save/{CompanyId}")]
        public async Task<IActionResult> Save([FromBody] TaskManagementModel model)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();
                var task = await taskService.Save(model, this.UserId);
                return Ok(new { task = task, message = "Task Saved Successfully" });

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
