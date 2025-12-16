using API.Data;
using API.Models.DTOs;
using API.Models.Entities;
using API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmostrasController : ControllerBase
{
    private readonly AppDbContext _db;
    public AmostrasController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<AmostraReadDto>>> GetAll()
    {
        var list = await _db.Amostras
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => new AmostraReadDto(
                a.Id,
                EF.Property<string>(a, "TipoAmostra"),
                a.Nome,
                a.Lote,
                a.Validade,
                a.Quantidade,
                a.FuncionarioQueGuardouId
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AmostraReadDto>> GetById(int id)
    {
        var a = await _db.Amostras.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (a is null) return NotFound();

        var dto = new AmostraReadDto(
            a.Id,
            EF.Property<string>(a, "TipoAmostra"),
            a.Nome,
            a.Lote,
            a.Validade,
            a.Quantidade,
            a.FuncionarioQueGuardouId
        );

        return Ok(dto);
    }

    [HttpPost("envase")]
    public async Task<IActionResult> CreateEnvase(AmostraEnvaseCreateDto dto)
    {
        Guard.Against(dto.Quantidade < 0, "Quantidade não pode ser negativa.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueGuardouId))
            return BadRequest("FuncionarioQueGuardouId inválido.");

        if (!await _db.Prateleiras.AnyAsync(p => p.Id == dto.PrateleiraId))
            return BadRequest("PrateleiraId inválido.");

        if (dto.CaixaContraProvaId is not null &&
            !await _db.CaixasContraProva.AnyAsync(c => c.Id == dto.CaixaContraProvaId))
            return BadRequest("CaixaContraProvaId inválido.");

        var entity = new AmostraEnvase
        {
            Nome = dto.Nome,
            Lote = dto.Lote,
            Validade = dto.Validade,
            Quantidade = dto.Quantidade,
            FuncionarioQueGuardouId = dto.FuncionarioQueGuardouId,
            PrateleiraId = dto.PrateleiraId,
            CaixaContraProvaId = dto.CaixaContraProvaId
        };

        _db.AmostrasEnvase.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id });
    }

    [HttpPost("extracao")]
    public async Task<IActionResult> CreateExtracao(AmostraExtracaoCreateDto dto)
    {
        Guard.Against(dto.Quantidade < 0, "Quantidade não pode ser negativa.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueGuardouId))
            return BadRequest("FuncionarioQueGuardouId inválido.");

        if (!await _db.CaixasCamaraFria.AnyAsync(c => c.Id == dto.CaixaCamaraFriaId))
            return BadRequest("CaixaCamaraFriaId inválido.");

        var entity = new AmostraExtracao
        {
            Nome = dto.Nome,
            Lote = dto.Lote,
            Validade = dto.Validade,
            Quantidade = dto.Quantidade,
            FuncionarioQueGuardouId = dto.FuncionarioQueGuardouId,
            CaixaCamaraFriaId = dto.CaixaCamaraFriaId
        };

        _db.AmostrasExtracao.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Amostras.FindAsync(id);
        if (entity is null) return NotFound();

        _db.Amostras.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
