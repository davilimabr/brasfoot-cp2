using BrasFoot.API.DTOs;
using BrasFoot.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BrasFoot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TeamsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/teams
    [HttpGet]
    public async Task<ActionResult<List<TeamDto>>> GetAll()
    {
        var teams = await _db.Teams
            .Select(t => new TeamDto
            {
                Id = t.Id,
                Nome = t.Nome,
                NomeTecnico = t.NomeTecnico
            })
            .ToListAsync();

        return Ok(teams);
    }

    // GET /api/teams/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<TeamDetailDto>> GetById(int id)
    {
        var team = await _db.Teams
            .Include(t => t.Stats)
            .Include(t => t.Players)
                .ThenInclude(p => p.Spec)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (team is null)
            return NotFound();

        var dto = new TeamDetailDto
        {
            Id = team.Id,
            Nome = team.Nome,
            NomeTecnico = team.NomeTecnico,
            Stats = team.Stats is null ? null : new TeamStatsDto
            {
                Pontos = team.Stats.Pontos,
                PartidasJogadas = team.Stats.PartidasJogadas,
                Vitorias = team.Stats.Vitorias,
                Empates = team.Stats.Empates,
                Derrotas = team.Stats.Derrotas,
                GolsPro = team.Stats.GolsPro,
                GolsContra = team.Stats.GolsContra
            },
            Players = team.Players.Select(p => new PlayerDto
            {
                Id = p.Id,
                Nome = p.Nome,
                TeamId = p.TeamId,
                Spec = p.Spec is null ? null : new PlayerSpecDto
                {
                    Ataque = p.Spec.Ataque,
                    Defesa = p.Spec.Defesa,
                    Resistencia = p.Spec.Resistencia,
                    Titularidade = p.Spec.Titularidade,
                    Gols = p.Spec.Gols,
                    Posicao = p.Spec.Posicao
                }
            }).ToList()
        };

        return Ok(dto);
    }

    // GET /api/teams/{id}/players
    [HttpGet("{id}/players")]
    public async Task<ActionResult<List<PlayerDto>>> GetPlayers(int id)
    {
        var teamExists = await _db.Teams.AnyAsync(t => t.Id == id);
        if (!teamExists)
            return NotFound();

        var players = await _db.Players
            .Include(p => p.Spec)
            .Where(p => p.TeamId == id)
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
}
