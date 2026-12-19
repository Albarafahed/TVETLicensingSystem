using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Contracts;

namespace TVETLicensing.Api.Controllers
{

  
    [Route("api/Institutes")]
    [ApiController]
    public sealed class InstituteController() : ControllerBase
    {
        [HttpGet("All")]
        public async Task<ActionResult<int>> GetAllAsync()
            => 10;

       
    }
}
