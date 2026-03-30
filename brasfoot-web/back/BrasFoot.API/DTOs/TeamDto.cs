namespace BrasFoot.API.DTOs;

public class TeamDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string NomeTecnico { get; set; } = string.Empty;
}

public class TeamStatsDto
{
    public int Pontos { get; set; }
    public int PartidasJogadas { get; set; }
    public int Vitorias { get; set; }
    public int Empates { get; set; }
    public int Derrotas { get; set; }
    public int GolsPro { get; set; }
    public int GolsContra { get; set; }
}

public class TeamDetailDto : TeamDto
{
    public TeamStatsDto? Stats { get; set; }
    public List<PlayerDto> Players { get; set; } = new();
}
