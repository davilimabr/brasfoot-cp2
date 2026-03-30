namespace BrasFoot.Domain.Entities;

public class PlayerSpec
{
    public int Id { get; set; }
    public int Ataque { get; set; }
    public int Defesa { get; set; }
    public double Resistencia { get; set; }
    public int Titularidade { get; set; } // 1 = titular, 0 = reserva
    public int Gols { get; set; }
    public string Posicao { get; set; } = string.Empty;

    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;
}
