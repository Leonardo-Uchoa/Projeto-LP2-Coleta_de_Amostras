using API.Data;
using API.Models.DTOs;
using API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmostrasExtracaoController : ControllerBase
{
    private readonly AppDbContext _db;
    public AmostrasExtracaoController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AmostraExtracaoReadDto>>> GetAll()
        => Ok(await _db.AmostrasExtracao.OrderBy(a => a.Id)
            .Select(a => new AmostraExtracaoReadDto(a.Id, a.Nome, a.Lote, a.Validade, a.TamanhoEmMl, a.CaixaCamaraFriaNumero, a.FuncionarioQueGuardouId))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AmostraExtracaoReadDto>> GetById(int id)
    {
        var a = await _db.AmostrasExtracao.FindAsync(id);
        if (a is null) return NotFound();
        return Ok(new AmostraExtracaoReadDto(a.Id, a.Nome, a.Lote, a.Validade, a.TamanhoEmMl, a.CaixaCamaraFriaNumero, a.FuncionarioQueGuardouId));
    }

    [HttpPost]
    public async Task<ActionResult<AmostraExtracaoReadDto>> Create(AmostraExtracaoCreateDto dto)
    {
        if (dto.TamanhoEmMl <= 0 || dto.CaixaCamaraFriaNumero <= 0)
            return BadRequest("TamanhoEmMl e CaixaCamaraFriaNumero devem ser > 0.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueGuardouId))
            return BadRequest("FuncionarioQueGuardouId inválido.");

        var a = new AmostraExtracao
        {
            Nome = dto.Nome,
            Lote = dto.Lote,
            Validade = dto.Validade,
            TamanhoEmMl = dto.TamanhoEmMl,
            CaixaCamaraFriaNumero = dto.CaixaCamaraFriaNumero,
            FuncionarioQueGuardouId = dto.FuncionarioQueGuardouId
        };

        _db.AmostrasExtracao.Add(a);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = a.Id },
            new AmostraExtracaoReadDto(a.Id, a.Nome, a.Lote, a.Validade, a.TamanhoEmMl, a.CaixaCamaraFriaNumero, a.FuncionarioQueGuardouId));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AmostraExtracaoUpdateDto dto)
    {
        var a = await _db.AmostrasExtracao.FindAsync(id);
        if (a is null) return NotFound();

        if (dto.TamanhoEmMl <= 0 || dto.CaixaCamaraFriaNumero <= 0)
            return BadRequest("TamanhoEmMl e CaixaCamaraFriaNumero devem ser > 0.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueGuardouId))
            return BadRequest("FuncionarioQueGuardouId inválido.");

        a.Nome = dto.Nome;
        a.Lote = dto.Lote;
        a.Validade = dto.Validade;
        a.TamanhoEmMl = dto.TamanhoEmMl;
        a.CaixaCamaraFriaNumero = dto.CaixaCamaraFriaNumero;
        a.FuncionarioQueGuardouId = dto.FuncionarioQueGuardouId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.AmostrasExtracao.FindAsync(id);
        if (a is null) return NotFound();
        _db.AmostrasExtracao.Remove(a);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
