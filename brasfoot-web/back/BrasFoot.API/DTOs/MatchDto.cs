namespace BrasFoot.API.DTOs;

public class MatchDto
{
    public int Id { get; set; }
    public int Rodada { get; set; }
    public int TimeCasaId { get; set; }
    public string TimeCasaNome { get; set; } = string.Empty;
    public int TimeForaId { get; set; }
    public string TimeForaNome { get; set; } = string.Empty;
    public int GolsTimeCasa { get; set; }
    public int GolsTimeFora { get; set; }
    public DateTime DataHora { get; set; }
}

public class StandingDto
{
    public int Posicao { get; set; }
    public int TeamId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Pontos { get; set; }
    public int PartidasJogadas { get; set; }
    public int Vitorias { get; set; }
    public int Empates { get; set; }
    public int Derrotas { get; set; }
    public int GolsPro { get; set; }
    public int GolsContra { get; set; }
    public int SaldoGols { get; set; }
}
