namespace BrasFoot.Domain.Entities;

public class TeamStats
{
    public int Id { get; set; }
    public int GolsPro { get; set; }
    public int GolsContra { get; set; }
    public int Pontos { get; set; }
    public int Vitorias { get; set; }
    public int Empates { get; set; }
    public int Derrotas { get; set; }
    public int PartidasJogadas { get; set; }

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
}
