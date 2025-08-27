using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaAPI.Data;
using MinhaAPI.Models;

namespace MinhaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _contextDB;

        public ClienteController(AppDbContext contextDB)
        {
            _contextDB = contextDB;
        }

        // GET: api/Cliente
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _contextDB.Clientes.ToListAsync();
            return Ok(clientes);
        }

        // GET: api/Cliente/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var cliente = await _contextDB.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound($"Cliente com ID {id} não encontrado");
            }
            return Ok(cliente);
        }

        // POST: api/Cliente
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Clientes cliente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _contextDB.Clientes.Add(cliente);
            await _contextDB.SaveChangesAsync();
            return Ok("Cliente criado com sucesso");
        }

        // PUT: api/Cliente/5
        [HttpPut("{id}")]
       
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Clientes cliente)
        {
            if (id != cliente.Id)
            {
                return BadRequest("ID do cliente não corresponde ao ID da rota");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _contextDB.Entry(cliente).State = EntityState.Modified;
            try
            {
                await _contextDB.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_contextDB.Clientes.Any(e => e.Id == id))
                {
                    return NotFound($"Cliente com ID {id} não encontrado");
                }
                else
                {
                    throw;
                }
            }
            return Ok("Cliente atualizado com sucesso");
        }

        // DELETE: api/Cliente/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var cliente = await _contextDB.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound($"Cliente com ID {id} não encontrado");
            }

            _contextDB.Clientes.Remove(cliente);
            await _contextDB.SaveChangesAsync();
            return Ok("Cliente removido com sucesso");
        }

  
    }
}
