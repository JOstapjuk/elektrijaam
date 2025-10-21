using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsukohtController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AsukohtController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Asukoht>> GetAll()
        {
            return _context.Asukohad.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Asukoht> Get(int id)
        {
            var asukoht = _context.Asukohad.Find(id);
            return asukoht == null ? NotFound() : asukoht;
        }

        [HttpPost]
        public ActionResult<Asukoht> Create([FromBody] Asukoht asukoht)
        {
            _context.Asukohad.Add(asukoht);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = asukoht.Id }, asukoht);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Asukoht updated)
        {
            var asukoht = _context.Asukohad.Find(id);
            if (asukoht == null) return NotFound();

            asukoht.Tanav = updated.Tanav;
            asukoht.Maja = updated.Maja;
            asukoht.Linn = updated.Linn;
            asukoht.Postiindeks = updated.Postiindeks;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var asukoht = _context.Asukohad.Find(id);
            if (asukoht == null) return NotFound();

            _context.Asukohad.Remove(asukoht);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
