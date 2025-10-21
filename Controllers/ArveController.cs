using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArveController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ArveController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Kõik arved
        [HttpGet]
        public ActionResult<List<Arve>> GetAllArved()
        {
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .ToList();
        }

        // POST: Lisa uus arve
        [HttpPost]
        public ActionResult<Arve> PostArve([FromBody] Arve arve)
        {
            var tarbija = _context.Tarbijad.Find(arve.TarbijaId);
            if (tarbija == null)
            {
                return BadRequest("Sellist tarbijat ei leitud.");
            }

            if (arve.Maksestaatus == null)
            {
                return BadRequest("Maksestaatus on nõutud.");
            }

            var maksestaatus = new Maksestaatus
            {
                Makseseisund = arve.Maksestaatus.Makseseisund,
                MaksmiseTahtaeg = arve.Maksestaatus.MaksmiseTahtaeg,
                MakstudSumma = arve.Maksestaatus.MakstudSumma,
                MaksmiseKuupaev = arve.Maksestaatus.MaksmiseKuupaev
            };
            _context.Maksestaatused.Add(maksestaatus);
            _context.SaveChanges();

            arve.MaksestaatusId = maksestaatus.Id;
            arve.Maksestaatus = null;
            arve.Tarbija = null;

            _context.Arved.Add(arve);
            _context.SaveChanges();

            var createdArve = _context.Arved
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .Include(a => a.Maksestaatus)
                .FirstOrDefault(a => a.Id == arve.Id);

            return CreatedAtAction(nameof(GetTarbijaArved), new { tarbijaId = arve.TarbijaId }, createdArve);
        }



        // PUT: Uuenda arvet
        [HttpPut("{id}")]
        public IActionResult UpdateArve(int id, [FromBody] Arve updatedArve)
        {
            var arve = _context.Arved
                .Include(a => a.Maksestaatus)
                .FirstOrDefault(a => a.Id == id);

            if (arve == null)
            {
                return NotFound("Arvet ei leitud.");
            }

            arve.Kuupaev = updatedArve.Kuupaev;
            arve.Summa = updatedArve.Summa;
            arve.TarbimiseKogus = updatedArve.TarbimiseKogus;

            if (arve.Maksestaatus != null && updatedArve.Maksestaatus != null)
            {
                arve.Maksestaatus.Makseseisund = updatedArve.Maksestaatus.Makseseisund;
                arve.Maksestaatus.MaksmiseTahtaeg = updatedArve.Maksestaatus.MaksmiseTahtaeg;
                arve.Maksestaatus.MakstudSumma = updatedArve.Maksestaatus.MakstudSumma;
                arve.Maksestaatus.MaksmiseKuupaev = updatedArve.Maksestaatus.MaksmiseKuupaev;
            }

            _context.SaveChanges();
            return NoContent();
        }

        // DELETE: Kustuta arve
        [HttpDelete("{id}")]
        public IActionResult DeleteArve(int id)
        {
            var arve = _context.Arved.Include(a => a.Maksestaatus).FirstOrDefault(a => a.Id == id);
            if (arve == null)
            {
                return NotFound();
            }

            if (arve.Maksestaatus != null)
            {
                _context.Maksestaatused.Remove(arve.Maksestaatus);
            }

            _context.Arved.Remove(arve);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpGet("maksmata")]
        public ActionResult<List<Arve>> GetMaksmataArved()
        {
            return _context.Arved.Include(a => a.Maksestaatus)
                .Where(a => a.Maksestaatus.Makseseisund == false)
                .ToList();
        }

        [HttpGet("maksmata/uletatud")]
        public ActionResult<List<Arve>> GetMaksmataUletatudArved()
        {
            var now = DateTime.Now;
            return _context.Arved.Include(a => a.Maksestaatus)
                .Where(a => !a.Maksestaatus.Makseseisund && a.Maksestaatus.MaksmiseTahtaeg < now)
                .ToList();
        }

        [HttpGet("tarbija/{tarbijaId}/maksmata")]
        public ActionResult<List<Arve>> GetTarbijaMaksmataArved(int tarbijaId)
        {
            return _context.Arved.Include(a => a.Maksestaatus)
                .Where(a => a.TarbijaId == tarbijaId && !a.Maksestaatus.Makseseisund)
                .ToList();
        }

        [HttpGet("tarbija/{tarbijaId}/maksmata/uletatud")]
        public ActionResult<List<Arve>> GetTarbijaMaksmataUletatudArved(int tarbijaId)
        {
            var now = DateTime.Now;
            return _context.Arved.Include(a => a.Maksestaatus)
                .Where(a => a.TarbijaId == tarbijaId && !a.Maksestaatus.Makseseisund && a.Maksestaatus.MaksmiseTahtaeg < now)
                .ToList();
        }

        [HttpGet("tarbija/{tarbijaId}")]
        public ActionResult<List<Arve>> GetTarbijaArved(int tarbijaId)
        {
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Where(a => a.TarbijaId == tarbijaId)
                .ToList();
        }

        [HttpGet("tarbija/{tarbijaId}/summa")]
        public ActionResult<decimal> GetTarbijaArveteSumma(int tarbijaId)
        {
            return _context.Arved
                .Where(a => a.TarbijaId == tarbijaId)
                .Sum(a => a.Summa);
        }
    }
}
