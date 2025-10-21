using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarbijaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TarbijaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Tarbija>> GetAll()
        {
            return _context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Tarbija> Get(int id)
        {
            var tarbija = _context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .FirstOrDefault(t => t.Id == id);

            return tarbija == null ? NotFound() : tarbija;
        }

        [HttpPost]
        public ActionResult<Tarbija> Create([FromBody] Tarbija tarbija)
        {
            _context.Tarbijad.Add(tarbija);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = tarbija.Id }, tarbija);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Tarbija updated)
        {
            var tarbija = _context.Tarbijad.Find(id);
            if (tarbija == null) return NotFound();

            tarbija.Nimi = updated.Nimi;
            tarbija.KontaktandmedId = updated.KontaktandmedId;
            tarbija.AsukohtId = updated.AsukohtId;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var tarbija = _context.Tarbijad.Find(id);
            if (tarbija == null) return NotFound();

            _context.Tarbijad.Remove(tarbija);
            _context.SaveChanges();
            return NoContent();
        }
    }

}
