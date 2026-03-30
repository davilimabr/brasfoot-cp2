using BrasFoot.API.DTOs;
using BrasFoot.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BrasFoot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StandingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public StandingsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/standings
    [HttpGet]
    public async Task<ActionResult<List<StandingDto>>> GetStandings()
    {
        var teams = await _db.Teams
            .Include(t => t.Stats)
            .ToListAsync();

        var standings = teams
            .Select((t, _) => new StandingDto
            {
                TeamId = t.Id,
                Nome = t.Nome,
                Pontos = t.Stats?.Pontos ?? 0,
                PartidasJogadas = t.Stats?.PartidasJogadas ?? 0,
                Vitorias = t.Stats?.Vitorias ?? 0,
                Empates = t.Stats?.Empates ?? 0,
                Derrotas = t.Stats?.Derrotas ?? 0,
                GolsPro = t.Stats?.GolsPro ?? 0,
                GolsContra = t.Stats?.GolsContra ?? 0,
                SaldoGols = (t.Stats?.GolsPro ?? 0) - (t.Stats?.GolsContra ?? 0)
            })
            .OrderByDescending(s => s.Pontos)
            .ThenByDescending(s => s.SaldoGols)
            .ThenByDescending(s => s.GolsPro)
            .ThenBy(s => s.Nome)
            .ToList();

        // Assign positions after ordering
        for (int i = 0; i < standings.Count; i++)
            standings[i].Posicao = i + 1;

        return Ok(standings);
    }
}
