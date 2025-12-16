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
    public async Task<ActionResult<List<FuncionarioReadDto>>> GetAll()
    {
        var list = await _db.Funcionarios
            .OrderBy(f => f.Id)
            .Select(f => new FuncionarioReadDto(f.Id, f.Nome, f.Matricula, f.Email, f.Cargo))
            .ToListAsync();

        return Ok(list);
    }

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
        var entity = new Funcionario
        {
            Nome = dto.Nome,
            Matricula = dto.Matricula,
            Email = dto.Email,
            Cargo = dto.Cargo
        };

        _db.Funcionarios.Add(entity);
        await _db.SaveChangesAsync();

        var read = new FuncionarioReadDto(entity.Id, entity.Nome, entity.Matricula, entity.Email, entity.Cargo);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, read);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, FuncionarioUpdateDto dto)
    {
        var entity = await _db.Funcionarios.FindAsync(id);
        if (entity is null) return NotFound();

        entity.Nome = dto.Nome;
        entity.Matricula = dto.Matricula;
        entity.Email = dto.Email;
        entity.Cargo = dto.Cargo;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Funcionarios.FindAsync(id);
        if (entity is null) return NotFound();

        _db.Funcionarios.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
