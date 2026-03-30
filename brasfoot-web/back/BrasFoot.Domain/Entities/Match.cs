namespace BrasFoot.Domain.Entities;

public class Match
{
    public int Id { get; set; }
    public int Rodada { get; set; }
    public int TimeCasaId { get; set; }
    public Team TimeCasa { get; set; } = null!;
    public int TimeForaId { get; set; }
    public Team TimeFora { get; set; } = null!;
    public int GolsTimeCasa { get; set; }
    public int GolsTimeFora { get; set; }
    public DateTime DataHora { get; set; }
}
