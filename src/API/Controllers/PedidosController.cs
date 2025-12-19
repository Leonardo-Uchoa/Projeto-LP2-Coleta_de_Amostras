using API.Data;
using API.Models.DTOs;
using API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly AppDbContext _db;
    public PedidosController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PedidoReadDto>>> GetAll()
        => Ok(await _db.Pedidos.OrderByDescending(p => p.CriadoEm)
            .Select(p => new PedidoReadDto(p.Id, p.CriadoEm, p.SolicitanteId, p.FuncionarioQueVaiRetirarId, p.LoteAmostra, p.Origem, p.LocalNumero, p.Quantidade))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PedidoReadDto>> GetById(int id)
    {
        var p = await _db.Pedidos.FindAsync(id);
        if (p is null) return NotFound();
        return Ok(new PedidoReadDto(p.Id, p.CriadoEm, p.SolicitanteId, p.FuncionarioQueVaiRetirarId, p.LoteAmostra, p.Origem, p.LocalNumero, p.Quantidade));
    }

    [HttpPost]
    public async Task<ActionResult<PedidoReadDto>> Create(PedidoCreateDto dto)
    {
        if (dto.Quantidade <= 0 || dto.LocalNumero <= 0 || string.IsNullOrWhiteSpace(dto.LoteAmostra))
            return BadRequest("Quantidade e LocalNumero devem ser > 0, e LoteAmostra é obrigatório.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.SolicitanteId))
            return BadRequest("SolicitanteId inválido.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueVaiRetirarId))
            return BadRequest("FuncionarioQueVaiRetirarId inválido.");

        var p = new Pedido
        {
            SolicitanteId = dto.SolicitanteId,
            FuncionarioQueVaiRetirarId = dto.FuncionarioQueVaiRetirarId,
            LoteAmostra = dto.LoteAmostra,
            Origem = dto.Origem,
            LocalNumero = dto.LocalNumero,
            Quantidade = dto.Quantidade
        };

        _db.Pedidos.Add(p);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = p.Id },
            new PedidoReadDto(p.Id, p.CriadoEm, p.SolicitanteId, p.FuncionarioQueVaiRetirarId, p.LoteAmostra, p.Origem, p.LocalNumero, p.Quantidade));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PedidoUpdateDto dto)
    {
        var p = await _db.Pedidos.FindAsync(id);
        if (p is null) return NotFound();

        if (dto.Quantidade <= 0 || dto.LocalNumero <= 0 || string.IsNullOrWhiteSpace(dto.LoteAmostra))
            return BadRequest("Quantidade e LocalNumero devem ser > 0, e LoteAmostra é obrigatório.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.SolicitanteId))
            return BadRequest("SolicitanteId inválido.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueVaiRetirarId))
            return BadRequest("FuncionarioQueVaiRetirarId inválido.");

        p.SolicitanteId = dto.SolicitanteId;
        p.FuncionarioQueVaiRetirarId = dto.FuncionarioQueVaiRetirarId;
        p.LoteAmostra = dto.LoteAmostra;
        p.Origem = dto.Origem;
        p.LocalNumero = dto.LocalNumero;
        p.Quantidade = dto.Quantidade;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Pedidos.FindAsync(id);
        if (p is null) return NotFound();
        _db.Pedidos.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
