using BrasFoot.Domain.Entities;
using BrasFoot.Infrastructure.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace BrasFoot.API.Hubs;

public class MatchHub : Hub
{
    private readonly AppDbContext _db;

    public MatchHub(AppDbContext db)
    {
        _db = db;
    }

    public async Task SimularPartida(int matchId)
    {
        var match = await _db.Matches
            .Include(m => m.TimeCasa).ThenInclude(t => t.Players).ThenInclude(p => p.Spec)
            .Include(m => m.TimeCasa).ThenInclude(t => t.Stats)
            .Include(m => m.TimeFora).ThenInclude(t => t.Players).ThenInclude(p => p.Spec)
            .Include(m => m.TimeFora).ThenInclude(t => t.Stats)
            .FirstOrDefaultAsync(m => m.Id == matchId);

        if (match == null)
        {
            await Clients.Caller.SendAsync("ErroSimulacao", "Partida não encontrada");
            return;
        }

        var rng = new Random();
        var golsCasa = 0;
        var golsFora = 0;

        var titularesCasa = match.TimeCasa.Players
            .Where(p => p.Spec != null && p.Spec.Titularidade == 1).ToList();
        var titularesFora = match.TimeFora.Players
            .Where(p => p.Spec != null && p.Spec.Titularidade == 1).ToList();

        double atacaCasa = titularesCasa.Any() ? titularesCasa.Average(p => p.Spec!.Ataque) : 50;
        double defendeFora = titularesFora.Any() ? titularesFora.Average(p => p.Spec!.Defesa) : 50;
        double atacaFora = titularesFora.Any() ? titularesFora.Average(p => p.Spec!.Ataque) : 50;
        double defendeCasa = titularesCasa.Any() ? titularesCasa.Average(p => p.Spec!.Defesa) : 50;

        // Goal probability per minute: ~0.05–0.12 per team per 90 min
        double probGolCasa = (atacaCasa - defendeFora + 100) / 1600.0;
        double probGolFora = (atacaFora - defendeCasa + 100) / 1600.0;

        for (int minuto = 1; minuto <= 90; minuto++)
        {
            if (rng.NextDouble() < probGolCasa)
            {
                golsCasa++;
                var scorer = EscolherArtilheiro(titularesCasa, rng);
                if (scorer?.Spec != null) scorer.Spec.Gols++;

                await Clients.Caller.SendAsync("EventoPartida", new
                {
                    Minuto = minuto,
                    Tipo = "GOL",
                    Time = match.TimeCasa.Nome,
                    Jogador = scorer?.Nome ?? "Desconhecido",
                    PlacarCasa = golsCasa,
                    PlacarFora = golsFora
                });
            }

            if (rng.NextDouble() < probGolFora)
            {
                golsFora++;
                var scorer = EscolherArtilheiro(titularesFora, rng);
                if (scorer?.Spec != null) scorer.Spec.Gols++;

                await Clients.Caller.SendAsync("EventoPartida", new
                {
                    Minuto = minuto,
                    Tipo = "GOL",
                    Time = match.TimeFora.Nome,
                    Jogador = scorer?.Nome ?? "Desconhecido",
                    PlacarCasa = golsCasa,
                    PlacarFora = golsFora
                });
            }

            await Task.Delay(50);
        }

        match.GolsTimeCasa = golsCasa;
        match.GolsTimeFora = golsFora;

        AtualizarEstatisticas(match.TimeCasa.Stats!, golsCasa, golsFora);
        AtualizarEstatisticas(match.TimeFora.Stats!, golsFora, golsCasa);

        await _db.SaveChangesAsync();

        await Clients.Caller.SendAsync("PartidaFinalizada", new
        {
            MatchId = matchId,
            GolsTimeCasa = golsCasa,
            GolsTimeFora = golsFora,
            NomeTimeCasa = match.TimeCasa.Nome,
            NomeTimeFora = match.TimeFora.Nome
        });
    }

    private static Player? EscolherArtilheiro(List<Player> jogadores, Random rng)
    {
        if (!jogadores.Any()) return null;
        var atacantes = jogadores.Where(p => p.Spec?.Posicao == "ATA" || p.Spec?.Posicao == "MEI").ToList();
        var pool = atacantes.Any() ? atacantes : jogadores;
        return pool[rng.Next(pool.Count)];
    }

    private static void AtualizarEstatisticas(TeamStats stats, int golsPro, int golsContra)
    {
        stats.PartidasJogadas++;
        stats.GolsPro += golsPro;
        stats.GolsContra += golsContra;

        if (golsPro > golsContra)
        {
            stats.Vitorias++;
            stats.Pontos += 3;
        }
        else if (golsPro == golsContra)
        {
            stats.Empates++;
            stats.Pontos += 1;
        }
        else
        {
            stats.Derrotas++;
        }
    }
}
