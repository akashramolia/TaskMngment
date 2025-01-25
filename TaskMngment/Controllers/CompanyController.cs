using Mapster;
using Microsoft.AspNetCore.Mvc;
using TaskMngment.Controllers.Common;
using TaskMngment.Entity;
using TaskMngment.Interface.ServiceInterface;
using TaskMngment.Model;

namespace TaskMngment.Controllers
{
    [Route("api/[controller]")]
    public class CompanyController : BaseController
    {
        private readonly ICompanySerivce companySerivce;
        public CompanyController(ICompanySerivce companySerivce)
        {
            this.companySerivce = companySerivce;
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create([FromBody]CompanyModel model)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();
                model = await companySerivce.Create(model);
                return Ok(model);

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("Get/{CompanyId}")]
        public async Task<IActionResult> Get(int CompanyId)
        {
            try
            {
                
                var model = await companySerivce.GetCompanyById(CompanyId);
                return Ok(model);

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }



    }
}
