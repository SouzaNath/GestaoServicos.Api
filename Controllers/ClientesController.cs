using GestaoServicos.Api.Data;
using GestaoServicos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoServicos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ClientesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<List<Cliente>> Listar()
    {
        return await _db.Clientes.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Cliente>> Criar(Cliente cliente)
    {
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        return Ok(cliente);
    }
}