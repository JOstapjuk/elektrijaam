using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeadmeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeadmeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Seade>> GetSeadmed()
        {
            return _context.Seadmed.ToList();
        }

        [HttpPost]
        public ActionResult<Seade> PostSeade([FromBody] Seade seade)
        {
            // hooldusaeg ei saa olla minevikus
            if (seade.JargmineHooldusaeg < DateTime.Now)
            {
                return BadRequest("Järgmine hooldusaeg ei saa olla minevikus.");
            }

            // jääkmaksumus ei tohi olla suurem kui soetusmaksumus
            if (seade.Jaakmaksumus > seade.Soetusmaksumus)
            {
                return BadRequest("Jääkmaksumus ei saa olla suurem kui soetusmaksumus.");
            }

            _context.Seadmed.Add(seade);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetSeadmed), new { id = seade.Id }, seade);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSeade(int id)
        {
            var seade = _context.Seadmed.Find(id);
            if (seade == null)
            {
                return NotFound();
            }

            _context.Seadmed.Remove(seade);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateSeade(int id, [FromBody] Seade updatedSeade)
        {
            var seade = _context.Seadmed.Find(id);
            if (seade == null)
            {
                return NotFound("Seadet ei leitud.");
            }

            // hooldusaeg ei tohi olla minevikus
            if (updatedSeade.JargmineHooldusaeg < DateTime.Now)
            {
                return BadRequest("Järgmine hooldusaeg ei saa olla minevikus.");
            }

            // jääkmaksumus ei tohi olla suurem kui soetusmaksumus
            if (updatedSeade.Jaakmaksumus > updatedSeade.Soetusmaksumus)
            {
                return BadRequest("Jääkmaksumus ei saa olla suurem kui soetusmaksumus.");
            }

            // Uuendame väljad
            seade.Nimetus = updatedSeade.Nimetus;
            seade.Tootja = updatedSeade.Tootja;
            seade.JargmineHooldusaeg = updatedSeade.JargmineHooldusaeg;
            seade.Jaakmaksumus = updatedSeade.Jaakmaksumus;
            seade.Soetusmaksumus = updatedSeade.Soetusmaksumus;
            seade.Aktiivne = updatedSeade.Aktiivne;

            _context.SaveChanges();
            return NoContent();
        }


        // Näita kõiki seadmeid, mida on vaja hooldada (hoolduskuupäev minevikus)
        [HttpGet("hooldusvajadus")]
        public ActionResult<List<Seade>> GetHooldusVajadus()
        {
            var now = DateTime.Now;
            return _context.Seadmed.Where(s => s.JargmineHooldusaeg < now).ToList();
        }

        // Näita seadmete soetusmaksumust kokku
        [HttpGet("soetusmaksumus/summa")]
        public ActionResult<decimal> GetSoetusmaksumusSumma()
        {
            return _context.Seadmed.Sum(s => s.Soetusmaksumus);
        }

        // Näita seadmete jääkmaksumust kokku
        [HttpGet("jaakmaksumus/summa")]
        public ActionResult<decimal> GetJaakmaksumusSumma()
        {
            return _context.Seadmed.Sum(s => s.Jaakmaksumus);
        }

        // Näita mitteaktiivseid seadmeid
        [HttpGet("mitteaktiivsed")]
        public ActionResult<List<Seade>> GetMitteaktiivsed()
        {
            return _context.Seadmed.Where(s => !s.Aktiivne).ToList();
        }

        // Näita aktiivseid seadmeid
        [HttpGet("aktiivsed")]
        public ActionResult<List<Seade>> GetAktiivsed()
        {
            return _context.Seadmed.Where(s => s.Aktiivne).ToList();
        }
    }
}
