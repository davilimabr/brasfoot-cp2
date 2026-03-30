using BrasFoot.API.DTOs;
using BrasFoot.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BrasFoot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MatchesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/matches
    [HttpGet]
    public async Task<ActionResult<List<MatchDto>>> GetAll()
    {
        var matches = await _db.Matches
            .Include(m => m.TimeCasa)
            .Include(m => m.TimeFora)
            .OrderBy(m => m.Rodada)
            .ThenBy(m => m.DataHora)
            .Select(m => new MatchDto
            {
                Id = m.Id,
                Rodada = m.Rodada,
                TimeCasaId = m.TimeCasaId,
                TimeCasaNome = m.TimeCasa.Nome,
                TimeForaId = m.TimeForaId,
                TimeForaNome = m.TimeFora.Nome,
                GolsTimeCasa = m.GolsTimeCasa,
                GolsTimeFora = m.GolsTimeFora,
                DataHora = m.DataHora
            })
            .ToListAsync();

        return Ok(matches);
    }

    // GET /api/matches/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<MatchDto>> GetById(int id)
    {
        var match = await _db.Matches
            .Include(m => m.TimeCasa)
            .Include(m => m.TimeFora)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (match is null)
            return NotFound();

        return Ok(new MatchDto
        {
            Id = match.Id,
            Rodada = match.Rodada,
            TimeCasaId = match.TimeCasaId,
            TimeCasaNome = match.TimeCasa.Nome,
            TimeForaId = match.TimeForaId,
            TimeForaNome = match.TimeFora.Nome,
            GolsTimeCasa = match.GolsTimeCasa,
            GolsTimeFora = match.GolsTimeFora,
            DataHora = match.DataHora
        });
    }

    // GET /api/matches/round/{rodada}
    [HttpGet("round/{rodada}")]
    public async Task<ActionResult<List<MatchDto>>> GetByRound(int rodada)
    {
        var matches = await _db.Matches
            .Include(m => m.TimeCasa)
            .Include(m => m.TimeFora)
            .Where(m => m.Rodada == rodada)
            .OrderBy(m => m.DataHora)
            .Select(m => new MatchDto
            {
                Id = m.Id,
                Rodada = m.Rodada,
                TimeCasaId = m.TimeCasaId,
                TimeCasaNome = m.TimeCasa.Nome,
                TimeForaId = m.TimeForaId,
                TimeForaNome = m.TimeFora.Nome,
                GolsTimeCasa = m.GolsTimeCasa,
                GolsTimeFora = m.GolsTimeFora,
                DataHora = m.DataHora
            })
            .ToListAsync();

        return Ok(matches);
    }
}
