using API.Data;
using API.Models.DTOs;
using API.Models.Entities;
using API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly AppDbContext _db;
    public PedidosController(AppDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create(PedidoCreateDto dto)
    {
        Guard.Against(dto.Itens is null || dto.Itens.Count == 0, "Pedido precisa de pelo menos 1 item.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.SolicitanteId))
            return BadRequest("SolicitanteId inválido.");

        if (dto.Itens.Any(i => i.Quantidade <= 0))
            return BadRequest("Quantidade de item deve ser > 0.");

        var ids = dto.Itens.Select(i => i.AmostraId).Distinct().ToList();
        var existentes = await _db.Amostras.Where(a => ids.Contains(a.Id)).Select(a => a.Id).ToListAsync();

        var faltando = ids.Except(existentes).ToList();
        if (faltando.Count > 0)
            return BadRequest($"Amostras inexistentes: {string.Join(", ", faltando)}");

        var pedido = new PedidoRetirada
        {
            SolicitanteId = dto.SolicitanteId,
            Itens = dto.Itens.Select(i => new PedidoItem { AmostraId = i.AmostraId, Quantidade = i.Quantidade }).ToList()
        };

        _db.PedidosRetirada.Add(pedido);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = pedido.Id }, new { pedido.Id });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pedido = await _db.PedidosRetirada
            .AsNoTracking()
            .Include(p => p.Itens)
            .ThenInclude(i => i.Amostra)
            .FirstOrDefaultAsync(p => p.Id == id);

        return pedido is null ? NotFound() : Ok(pedido);
    }
}
