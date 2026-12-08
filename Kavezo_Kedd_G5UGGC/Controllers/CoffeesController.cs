using Kavezo_Kedd_G5UGGC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace Kavezo_Kedd_G5UGGC.Controllers
{
    [Route("api/coffees")]
    [ApiController]
    public class CoffeesController : ControllerBase
    {
        // GET: api/<CoffeesController>
        [HttpGet]
        public IActionResult Get()
        {
            KavezoDbContext context = new KavezoDbContext();
            return Ok(context.Coffees.ToList());
        }

        // GET api/<CoffeesController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            KavezoDbContext context = new KavezoDbContext();
            var kave = (from x in context.Coffees
                        where x.Id == id
                        select x).FirstOrDefault();
            if (kave == null)
            {
                return NotFound();
            }
            return Ok(kave);
        }

        [HttpGet("search/{izjegy}")]
        public IActionResult Search(string izjegy)
        {
            KavezoDbContext context = new KavezoDbContext();
            List<Coffee> talalatok = new List<Coffee>();

            foreach (var kave in context.Coffees.ToList())
            {
                if (kave.TastingNotes == null)
                {
                    continue;
                }
                string[] izek = Regex.Split(kave.TastingNotes, ",\\s*");
                foreach (string iz in izek)
                {
                    if (iz.ToLower().Contains(izjegy.ToLower()))
                    {
                        talalatok.Add(kave);
                        break;
                    }
                }
            }
            return Ok(talalatok);
        }

        // POST api/<CoffeesController>
        [HttpPost("{id}/price/{ar}")]
        public IActionResult UpdatePrice(int id, int ar)
        {
            KavezoDbContext context = new KavezoDbContext();
            var kave = (from x in context.Coffees
                        where x.Id == id
                        select x).FirstOrDefault();
            if (kave == null)
            {
                return NotFound();
            }
            kave.PriceHuf250g = ar;
            context.SaveChanges();
            return Ok(kave);
        }

        
        [HttpPost("{id}/score/{pont}")]
        public IActionResult UpdateScore(int id, decimal pont)
        {
            KavezoDbContext context = new KavezoDbContext();
            var kave = (from x in context.Coffees
                        where x.Id == id
                        select x).FirstOrDefault();
            if (kave == null)
            {
                return NotFound();
            }
            kave.ScaScore = pont;
            context.SaveChanges();
            return Ok(kave);
        }
    }
}
