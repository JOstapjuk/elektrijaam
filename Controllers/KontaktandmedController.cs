using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KontaktandmedController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KontaktandmedController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Kontaktandmed>> GetAll()
        {
            return _context.Kontaktandmed.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Kontaktandmed> Get(int id)
        {
            var kontakt = _context.Kontaktandmed.Find(id);
            return kontakt == null ? NotFound() : kontakt;
        }

        [HttpPost]
        public ActionResult<Kontaktandmed> Create([FromBody] Kontaktandmed kontakt)
        {
            _context.Kontaktandmed.Add(kontakt);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = kontakt.Id }, kontakt);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Kontaktandmed updated)
        {
            var kontakt = _context.Kontaktandmed.Find(id);
            if (kontakt == null) return NotFound();

            kontakt.Telefon = updated.Telefon;
            kontakt.Email = updated.Email;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var kontakt = _context.Kontaktandmed.Find(id);
            if (kontakt == null) return NotFound();

            _context.Kontaktandmed.Remove(kontakt);
            _context.SaveChanges();
            return NoContent();
        }
    }

}
