namespace BrasFoot.Domain.Entities;

public class Team
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string NomeTecnico { get; set; } = string.Empty;

    public TeamStats? Stats { get; set; }
    public ICollection<Player> Players { get; set; } = new List<Player>();
    public ICollection<Match> HomeMatches { get; set; } = new List<Match>();
    public ICollection<Match> AwayMatches { get; set; } = new List<Match>();
}
