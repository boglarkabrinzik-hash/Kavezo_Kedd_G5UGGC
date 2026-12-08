using Kavezo_Kedd_G5UGGC.Models;
using Kavezo_Kedd_G5UGGC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kavezo_Kedd_G5UGGC.Controllers
{
    [Route("api/brews")]
    [ApiController]
    public class BrewsController : ControllerBase
    {
        // GET: api/<BrewsController>
        [HttpGet]
        public IActionResult Get()
        {
            KavezoDbContext context = new KavezoDbContext();
            var fozesek = from x in context.Brews
                          orderby x.BrewedAt descending
                          select x;
            return Ok(fozesek.ToList());
        }

        // GET api/<BrewsController>/5
        [HttpGet("{id}/analysis")]
        public IActionResult Analysis(int id)
        {
            KavezoDbContext context = new KavezoDbContext();
            var fozes = (from x in context.Brews
                         where x.Id == id
                         select x).FirstOrDefault();
            if (fozes == null)
            {
                return NotFound();
            }
            var kave = (from x in context.Coffees
                        where x.Id == fozes.CoffeeId
                        select x).FirstOrDefault();
            if (kave == null)
            {
                return NotFound();
            }

            int napok = DateOnly.FromDateTime(fozes.BrewedAt).DayNumber - kave.RoastDate.DayNumber;
            double tds = 0;
            if (fozes.Tds != null)
            {
                tds = (double)fozes.Tds;
            }
            
            Elemzes elemzes = new Elemzes();
            elemzes.KioldasiArany = Math.Round(BrewAnalyzer.ExtractionYield((double)fozes.DoseG, (double)fozes.WaterG, tds), 1);
            elemzes.Frissesseg = Math.Round(BrewAnalyzer.Freshness(napok));
            elemzes.Napok = napok;
            elemzes.Ertekeles = BrewAnalyzer.Verdict(elemzes.KioldasiArany);
            return Ok(elemzes);
        }

        // POST api/<BrewsController>
        [HttpPost]
        public IActionResult Post([FromBody] UjFozes uj)
        {
            if (string.IsNullOrEmpty(uj.Method) || uj.DoseG <= 0 || uj.WaterG <= uj.DoseG)
            {
                return BadRequest("Hibás adatok!");
            }
            if (uj.Rating < 1 || uj.Rating > 10)
            {
                return BadRequest("Az értékelés 1 és 10 között lehet!");
            }

            KavezoDbContext context = new KavezoDbContext();
            var kave = (from x in context.Coffees
                        where x.Id == uj.CoffeeId
                        select x).FirstOrDefault();
            if (kave == null)
            {
                return BadRequest("Nincs ilyen kávé!");
            }

            Brew fozes = new Brew();
            fozes.CoffeeId = uj.CoffeeId;
            fozes.Method = uj.Method;
            fozes.DoseG = uj.DoseG;
            fozes.WaterG = uj.WaterG;
            fozes.BrewTimeSec = uj.BrewTimeSec;
            fozes.Tds = uj.Tds;
            fozes.Rating = uj.Rating;
            fozes.BrewedAt = DateTime.Now;

            context.Brews.Add(fozes);
            context.SaveChanges();
            return Ok();
        }

        // DELETE api/<BrewsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            KavezoDbContext context = new KavezoDbContext();
            var fozes = (from x in context.Brews
                         where x.Id == id
                         select x).FirstOrDefault();
            if (fozes == null)
            {
                return NotFound();
            }
            context.Brews.Remove(fozes);
            context.SaveChanges();
            return Ok();
        }
    }

    public class UjFozes
    {
        public int CoffeeId { get; set; }
        public string Method { get; set; } = "";
        public decimal DoseG { get; set; }
        public decimal WaterG { get; set; }
        public int BrewTimeSec { get; set; }
        public decimal? Tds { get; set; }
        public byte Rating { get; set; }
    }
}

