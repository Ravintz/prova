using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using provaLuis.Data;
using provaLuis.Models;

namespace provaLuis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendedorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VendedorController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vendedor>>> GetVendedores() => await _context.Vendedores.ToListAsync();

        [HttpPost]
        public async Task<ActionResult<Vendedor>> PostVendedor(Vendedor vendedor)
        {
            _context.Vendedores.Add(vendedor);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVendedores), new { id = vendedor.Codigo }, vendedor);
        }

        [HttpPut("{codigo}")]
        public async Task<IActionResult> PutVendedor(int codigo, Vendedor vendedor)
        {
            if (codigo != vendedor.Codigo) return BadRequest();
            _context.Entry(vendedor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{codigo}")]
        public async Task<IActionResult> DeleteVendedor(int codigo)
        {
            var vendedor = await _context.Vendedores.FindAsync(codigo);
            if (vendedor == null) return NotFound();
            _context.Vendedores.Remove(vendedor);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("salario/{valor}")]
        public async Task<ActionResult<IEnumerable<Vendedor>>> GetVendedorPorSalario(decimal valor)
        {
            return await _context.Vendedores.Where(v => v.Salario > valor).ToListAsync();
        }
    }
}