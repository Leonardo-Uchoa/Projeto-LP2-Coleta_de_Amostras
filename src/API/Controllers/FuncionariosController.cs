using API.Data;
using API.Models.DTOs;
using API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FuncionariosController : ControllerBase
{
    private readonly AppDbContext _db;
    public FuncionariosController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FuncionarioReadDto>>> GetAll()
        => Ok(await _db.Funcionarios
            .OrderBy(f => f.Id)
            .Select(f => new FuncionarioReadDto(f.Id, f.Nome, f.Matricula, f.Email, f.Cargo))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FuncionarioReadDto>> GetById(int id)
    {
        var f = await _db.Funcionarios.FindAsync(id);
        if (f is null) return NotFound();
        return Ok(new FuncionarioReadDto(f.Id, f.Nome, f.Matricula, f.Email, f.Cargo));
    }

    [HttpPost]
    public async Task<ActionResult<FuncionarioReadDto>> Create(FuncionarioCreateDto dto)
    {
        if (await _db.Funcionarios.AnyAsync(x => x.Matricula == dto.Matricula))
            return Conflict("Matrícula já cadastrada.");

        var f = new Funcionario { Nome = dto.Nome, Matricula = dto.Matricula, Email = dto.Email, Cargo = dto.Cargo };
        _db.Funcionarios.Add(f);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = f.Id },
            new FuncionarioReadDto(f.Id, f.Nome, f.Matricula, f.Email, f.Cargo));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, FuncionarioUpdateDto dto)
    {
        var f = await _db.Funcionarios.FindAsync(id);
        if (f is null) return NotFound();

        if (await _db.Funcionarios.AnyAsync(x => x.Id != id && x.Matricula == dto.Matricula))
            return Conflict("Matrícula já cadastrada.");

        f.Nome = dto.Nome; f.Matricula = dto.Matricula; f.Email = dto.Email; f.Cargo = dto.Cargo;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var f = await _db.Funcionarios.FindAsync(id);
        if (f is null) return NotFound();
        _db.Funcionarios.Remove(f);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
