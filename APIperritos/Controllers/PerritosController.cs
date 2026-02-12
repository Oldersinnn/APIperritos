using APIperritos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIperritos.Data;

namespace APIperritos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerritosController : Controller
    {
        private readonly PerrosDBContext _context;

        public PerritosController(PerrosDBContext context)
        {
            _context = context;
        }

        // GET: api/perritos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Perrito>>> Get()
        {
            return await _context.Perritos.ToListAsync();
        }

        // GET: api/perritos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Perrito>> Get(int id)
        {
            var perrito = await _context.Perritos.FindAsync(id);

            if (perrito == null)
                return NotFound();

            return perrito;
        }

        // POST: api/perritos
        [HttpPost]
        public async Task<ActionResult<Perrito>> Post(Perrito perrito)
        {
            _context.Perritos.Add(perrito);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = perrito.IdPerro }, perrito);
        }

        // PUT: api/perritos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Perrito perrito)
        {
            if (id != perrito.IdPerro)
                return BadRequest();

            _context.Entry(perrito).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/perritos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var perrito = await _context.Perritos.FindAsync(id);

            if (perrito == null)
                return NotFound();

            _context.Perritos.Remove(perrito);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
