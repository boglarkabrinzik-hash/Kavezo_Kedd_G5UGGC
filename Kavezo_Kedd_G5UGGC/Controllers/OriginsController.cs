using Kavezo_Kedd_G5UGGC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kavezo_Kedd_G5UGGC.Controllers
{
    [Route("api/origins")]
    [ApiController]
    public class OriginsController : ControllerBase
    {
        // GET: api/<OriginsController>
        [HttpGet]
        public IActionResult Get()
        {
            KavezoDbContext context = new KavezoDbContext();
            return Ok(context.Origins.ToList());
        }
        // GET api/<OriginsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            KavezoDbContext context = new KavezoDbContext();
            var regio = (from x in context.Origins
                         where x.Id == id
                         select x).FirstOrDefault();
            if (regio == null)
            {
                return NotFound();
            }
            return Ok(regio);
        }
    }
}
