namespace BrasFoot.API.DTOs;

public class PlayerSpecDto
{
    public int Ataque { get; set; }
    public int Defesa { get; set; }
    public double Resistencia { get; set; }
    public int Titularidade { get; set; }
    public int Gols { get; set; }
    public string Posicao { get; set; } = string.Empty;
}

public class PlayerDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int TeamId { get; set; }
    public PlayerSpecDto? Spec { get; set; }
}
