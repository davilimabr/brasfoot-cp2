using BrasFoot.API.DTOs;
using BrasFoot.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BrasFoot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly AppDbContext _db;

    public PlayersController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/players
    [HttpGet]
    public async Task<ActionResult<List<PlayerDto>>> GetAll()
    {
        var players = await _db.Players
            .Include(p => p.Spec)
            .Select(p => new PlayerDto
            {
                Id = p.Id,
                Nome = p.Nome,
                TeamId = p.TeamId,
                Spec = p.Spec == null ? null : new PlayerSpecDto
                {
                    Ataque = p.Spec.Ataque,
                    Defesa = p.Spec.Defesa,
                    Resistencia = p.Spec.Resistencia,
                    Titularidade = p.Spec.Titularidade,
                    Gols = p.Spec.Gols,
                    Posicao = p.Spec.Posicao
                }
            })
            .ToListAsync();

        return Ok(players);
    }

    // GET /api/players/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerDto>> GetById(int id)
    {
        var player = await _db.Players
            .Include(p => p.Spec)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (player is null)
            return NotFound();

        var dto = new PlayerDto
        {
            Id = player.Id,
            Nome = player.Nome,
            TeamId = player.TeamId,
            Spec = player.Spec is null ? null : new PlayerSpecDto
            {
                Ataque = player.Spec.Ataque,
                Defesa = player.Spec.Defesa,
                Resistencia = player.Spec.Resistencia,
                Titularidade = player.Spec.Titularidade,
                Gols = player.Spec.Gols,
                Posicao = player.Spec.Posicao
            }
        };

        return Ok(dto);
    }
}
