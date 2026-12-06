using GestaoServicos.Api.Data;
using GestaoServicos.Api.Dtos;
using GestaoServicos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoServicos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdensController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdensController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<OrdemServico>> Criar(CriarOrdemDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Defeito))
            return BadRequest("Informe o defeito.");

        if (!await _db.Clientes.AnyAsync(c => c.Id == dto.ClienteId))
            return BadRequest("Cliente não encontrado.");

        var ordem = new OrdemServico
        {
            ClienteId = dto.ClienteId,
            Defeito = dto.Defeito
        };

        _db.Ordens.Add(ordem);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obter), new { id = ordem.Id }, ordem);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrdemServico>> Obter(int id)
    {
        var ordem = await _db.Ordens
            .Include(o => o.Cliente)
            .Include(o => o.Itens)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (ordem is null)
            return NotFound();

        return ordem;
    }

    [HttpPost("{id}/itens")]
    public async Task<ActionResult> AdicionarItem(int id, AdicionarItemDto dto)
    {
        if (dto.Quantidade <= 0 || dto.ValorUnitario <= 0)
            return BadRequest("Quantidade e valor devem ser maiores que zero.");

        if (!await _db.Ordens.AnyAsync(o => o.Id == id))
            return NotFound();

        var item = new ItemOrcamento
        {
            OrdemServicoId = id,
            Descricao = dto.Descricao,
            Quantidade = dto.Quantidade,
            ValorUnitario = dto.ValorUnitario
        };

        _db.Itens.Add(item);
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpGet]
    public async Task<List<OrdemServico>> Listar()
    {
        return await _db.Ordens
            .Include(o => o.Cliente)
            .Include(o => o.Itens)
            .OrderByDescending(o => o.Id)
            .ToListAsync();
    }

    [HttpDelete("{id}/itens/{itemId}")]
    public async Task<ActionResult> RemoverItem(int id, int itemId)
    {
        var item = await _db.Itens
            .FirstOrDefaultAsync(i => i.Id == itemId && i.OrdemServicoId == id);

        if (item is null)
            return NotFound();

        _db.Itens.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }








}