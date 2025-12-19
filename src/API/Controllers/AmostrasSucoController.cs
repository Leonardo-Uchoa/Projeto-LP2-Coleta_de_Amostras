using API.Data;
using API.Models.DTOs;
using API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmostrasSucoController : ControllerBase
{
    private readonly AppDbContext _db;
    public AmostrasSucoController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AmostraSucoReadDto>>> GetAll()
        => Ok(await _db.AmostrasSuco.OrderBy(a => a.Id)
            .Select(a => new AmostraSucoReadDto(a.Id, a.Nome, a.Lote, a.Validade, a.TamanhoEmMl, a.PrateleiraContraProvaNumero, a.FuncionarioQueGuardouId))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AmostraSucoReadDto>> GetById(int id)
    {
        var a = await _db.AmostrasSuco.FindAsync(id);
        if (a is null) return NotFound();
        return Ok(new AmostraSucoReadDto(a.Id, a.Nome, a.Lote, a.Validade, a.TamanhoEmMl, a.PrateleiraContraProvaNumero, a.FuncionarioQueGuardouId));
    }

    [HttpPost]
    public async Task<ActionResult<AmostraSucoReadDto>> Create(AmostraSucoCreateDto dto)
    {
        if (dto.TamanhoEmMl <= 0 || dto.PrateleiraContraProvaNumero <= 0)
            return BadRequest("TamanhoEmMl e PrateleiraContraProvaNumero devem ser > 0.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueGuardouId))
            return BadRequest("FuncionarioQueGuardouId inválido.");

        var a = new AmostraSuco
        {
            Nome = dto.Nome,
            Lote = dto.Lote,
            Validade = dto.Validade,
            TamanhoEmMl = dto.TamanhoEmMl,
            PrateleiraContraProvaNumero = dto.PrateleiraContraProvaNumero,
            FuncionarioQueGuardouId = dto.FuncionarioQueGuardouId
        };

        _db.AmostrasSuco.Add(a);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = a.Id },
            new AmostraSucoReadDto(a.Id, a.Nome, a.Lote, a.Validade, a.TamanhoEmMl, a.PrateleiraContraProvaNumero, a.FuncionarioQueGuardouId));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AmostraSucoUpdateDto dto)
    {
        var a = await _db.AmostrasSuco.FindAsync(id);
        if (a is null) return NotFound();

        if (dto.TamanhoEmMl <= 0 || dto.PrateleiraContraProvaNumero <= 0)
            return BadRequest("TamanhoEmMl e PrateleiraContraProvaNumero devem ser > 0.");

        if (!await _db.Funcionarios.AnyAsync(f => f.Id == dto.FuncionarioQueGuardouId))
            return BadRequest("FuncionarioQueGuardouId inválido.");

        a.Nome = dto.Nome;
        a.Lote = dto.Lote;
        a.Validade = dto.Validade;
        a.TamanhoEmMl = dto.TamanhoEmMl;
        a.PrateleiraContraProvaNumero = dto.PrateleiraContraProvaNumero;
        a.FuncionarioQueGuardouId = dto.FuncionarioQueGuardouId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.AmostrasSuco.FindAsync(id);
        if (a is null) return NotFound();
        _db.AmostrasSuco.Remove(a);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
