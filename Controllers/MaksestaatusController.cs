using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaksestaatusController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MaksestaatusController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Maksestaatus>> GetAll()
        {
            return _context.Maksestaatused.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Maksestaatus> Get(int id)
        {
            var ms = _context.Maksestaatused.Find(id);
            return ms == null ? NotFound() : ms;
        }

        [HttpPost]
        public ActionResult<Maksestaatus> Create([FromBody] Maksestaatus ms)
        {
            _context.Maksestaatused.Add(ms);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = ms.Id }, ms);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Maksestaatus updated)
        {
            var ms = _context.Maksestaatused.Find(id);
            if (ms == null) return NotFound();

            ms.Makseseisund = updated.Makseseisund;
            ms.MaksmiseTahtaeg = updated.MaksmiseTahtaeg;
            ms.MakstudSumma = updated.MakstudSumma;
            ms.MaksmiseKuupaev = updated.MaksmiseKuupaev;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ms = _context.Maksestaatused.Find(id);
            if (ms == null) return NotFound();

            _context.Maksestaatused.Remove(ms);
            _context.SaveChanges();
            return NoContent();
        }
    }

}
