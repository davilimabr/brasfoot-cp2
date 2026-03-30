using BrasFoot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BrasFoot.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (db.Teams.Any())
            return;

        // ----------------------------------------------------------------
        // Helper record to keep player definition concise
        // ----------------------------------------------------------------
        static Player MakePlayer(string nome, int teamId) =>
            new() { Nome = nome, TeamId = teamId };

        static PlayerSpec MakeSpec(int playerId, string posicao, int ataque, int defesa,
            double resistencia, int titularidade) =>
            new()
            {
                PlayerId = playerId,
                Posicao = posicao,
                Ataque = ataque,
                Defesa = defesa,
                Resistencia = resistencia,
                Titularidade = titularidade,
                Gols = 0
            };

        // ----------------------------------------------------------------
        // Teams
        // ----------------------------------------------------------------
        var teams = new List<Team>
        {
            new() { Nome = "Flamengo",    NomeTecnico = "Tite"             }, // [0]
            new() { Nome = "Santos",      NomeTecnico = "Fábio Carille"    }, // [1]
            new() { Nome = "Palmeiras",   NomeTecnico = "Abel Ferreira"    }, // [2]
            new() { Nome = "Corinthians", NomeTecnico = "Ramón Díaz"       }, // [3]
            new() { Nome = "São Paulo",   NomeTecnico = "Luís Zubeldía"    }, // [4]
            new() { Nome = "Grêmio",      NomeTecnico = "Renato Gaúcho"    }, // [5]
            new() { Nome = "Vasco",       NomeTecnico = "Álvaro Pacheco"   }, // [6]
            new() { Nome = "Botafogo",    NomeTecnico = "Artur Jorge"      }, // [7]
        };

        await db.Teams.AddRangeAsync(teams);
        await db.SaveChangesAsync(); // ids are now populated

        // ----------------------------------------------------------------
        // TeamStats – all zeroed out
        // ----------------------------------------------------------------
        var allStats = teams.Select(t => new TeamStats { TeamId = t.Id }).ToList();
        await db.TeamStats.AddRangeAsync(allStats);

        // ----------------------------------------------------------------
        // Players and PlayerSpecs
        // Each team: 1 GOL + 2 ZAG + 2 LAT + 3 MEI + 3 ATA (titular=1)
        //            + 5 reserves (titular=0): 1 GOL + 1 ZAG + 1 MEI + 1 ATA + 1 LAT
        // ----------------------------------------------------------------

        // We'll collect all players first, save to get ids, then add specs.
        var playerDefs = new List<(Player Player, string Posicao, int Ataque, int Defesa, double Resistencia, int Titularidade)>();

        void AddTeamPlayers(Team team,
            // Titular lineup  (11 players)
            string gol,
            (string n, int a, int d, double r)[] zags,
            (string n, int a, int d, double r)[] lats,
            (string n, int a, int d, double r)[] meis,
            (string n, int a, int d, double r)[] atas,
            // Reserves         (5 players)
            (string n, int a, int d, double r) resGol,
            (string n, int a, int d, double r) resZag,
            (string n, int a, int d, double r) resLat,
            (string n, int a, int d, double r) resMei,
            (string n, int a, int d, double r) resAta)
        {
            playerDefs.Add((new Player { Nome = gol,      TeamId = team.Id }, "GOL", 10,  88, 1.2, 1));
            foreach (var z in zags) playerDefs.Add((new Player { Nome = z.n, TeamId = team.Id }, "ZAG", z.a, z.d, z.r, 1));
            foreach (var l in lats) playerDefs.Add((new Player { Nome = l.n, TeamId = team.Id }, "LAT", l.a, l.d, l.r, 1));
            foreach (var m in meis) playerDefs.Add((new Player { Nome = m.n, TeamId = team.Id }, "MEI", m.a, m.d, m.r, 1));
            foreach (var a in atas) playerDefs.Add((new Player { Nome = a.n, TeamId = team.Id }, "ATA", a.a, a.d, a.r, 1));
            // Reserves
            playerDefs.Add((new Player { Nome = resGol.n, TeamId = team.Id }, "GOL", resGol.a, resGol.d, resGol.r, 0));
            playerDefs.Add((new Player { Nome = resZag.n, TeamId = team.Id }, "ZAG", resZag.a, resZag.d, resZag.r, 0));
            playerDefs.Add((new Player { Nome = resLat.n, TeamId = team.Id }, "LAT", resLat.a, resLat.d, resLat.r, 0));
            playerDefs.Add((new Player { Nome = resMei.n, TeamId = team.Id }, "MEI", resMei.a, resMei.d, resMei.r, 0));
            playerDefs.Add((new Player { Nome = resAta.n, TeamId = team.Id }, "ATA", resAta.a, resAta.d, resAta.r, 0));
        }

        // ---- Flamengo (FLA) ----
        AddTeamPlayers(teams[0],
            gol: "Diego Alves",
            zags: new[] { ("Léo Pereira", 42, 85, 1.3), ("Fabricio Bruno", 38, 83, 1.2) },
            lats: new[] { ("Filipe Luís", 72, 76, 1.4), ("Matheuzinho",    65, 70, 1.3) },
            meis: new[] { ("Gerson",      75, 68, 1.5), ("De La Cruz",     78, 62, 1.4), ("Erick Pulgar", 65, 70, 1.3) },
            atas: new[] { ("Pedro",       88, 40, 1.4), ("Gabigol",        85, 38, 1.3), ("Bruno Henrique", 80, 44, 1.5) },
            resGol: ("Hugo Souza",    8, 78, 1.0),
            resZag: ("David Luiz",   35, 80, 1.1),
            resLat: ("Ayrton Lucas", 68, 65, 1.2),
            resMei: ("Lorran",       70, 55, 1.3),
            resAta: ("Carlinhos",    72, 35, 1.2));

        // ---- Santos (SAN) ----
        AddTeamPlayers(teams[1],
            gol: "João Paulo",
            zags: new[] { ("Messias",      40, 80, 1.2), ("Joaquim",       38, 78, 1.1) },
            lats: new[] { ("Dodô",         65, 68, 1.3), ("Kevyson",       60, 65, 1.2) },
            meis: new[] { ("Jean Lucas",   70, 65, 1.4), ("Giuliano",      72, 60, 1.3), ("Diego Pituca", 65, 70, 1.4) },
            atas: new[] { ("Guilherme",    80, 38, 1.3), ("Marcos Leonardo", 82, 35, 1.4), ("Soteldo", 77, 42, 1.5) },
            resGol: ("Pegorari",    8, 72, 0.9),
            resZag: ("Alex",        32, 74, 1.0),
            resLat: ("Sandry",      62, 60, 1.1),
            resMei: ("Cazares",     68, 55, 1.2),
            resAta: ("Willian",     74, 36, 1.2));

        // ---- Palmeiras (PAL) ----
        AddTeamPlayers(teams[2],
            gol: "Weverton",
            zags: new[] { ("Gustavo Gómez", 44, 88, 1.3), ("Murilo",        40, 85, 1.2) },
            lats: new[] { ("Marcos Rocha",  68, 72, 1.3), ("Piquerez",      70, 70, 1.4) },
            meis: new[] { ("Zé Rafael",     68, 72, 1.4), ("Raphael Veiga", 82, 60, 1.5), ("Richard Rios", 75, 65, 1.4) },
            atas: new[] { ("Endrick",        88, 42, 1.4), ("Flaco López",  84, 38, 1.3), ("Dudu",         78, 46, 1.5) },
            resGol: ("Marcelo Lomba", 8, 80, 1.0),
            resZag: ("Naves",         38, 78, 1.1),
            resLat: ("Mayke",         64, 66, 1.2),
            resMei: ("Atuesta",       70, 58, 1.2),
            resAta: ("Rony",          72, 40, 1.3));

        // ---- Corinthians (COR) ----
        AddTeamPlayers(teams[3],
            gol: "Cássio",
            zags: new[] { ("Balbuena",    42, 84, 1.2), ("Caetano",       38, 80, 1.1) },
            lats: new[] { ("Fagner",      65, 70, 1.3), ("Fábio Santos",  64, 68, 1.2) },
            meis: new[] { ("Renato Augusto", 78, 62, 1.3), ("Maycon",     68, 70, 1.4), ("Du Queiroz", 65, 68, 1.3) },
            atas: new[] { ("Yuri Alberto", 83, 40, 1.4), ("Romero",       80, 42, 1.3), ("Wesley",      75, 38, 1.4) },
            resGol: ("Carlos Miguel",  8, 76, 0.9),
            resZag: ("Gil",           36, 78, 1.0),
            resLat: ("Rafael Ramos",  62, 64, 1.1),
            resMei: ("Giulio Dourado", 65, 58, 1.2),
            resAta: ("Gustavo Mosquito", 70, 36, 1.2));

        // ---- São Paulo (SAO) ----
        AddTeamPlayers(teams[4],
            gol: "Rafael",
            zags: new[] { ("Arboleda",    44, 86, 1.3), ("Diego Costa",   40, 82, 1.2) },
            lats: new[] { ("Igor Vinícius", 66, 70, 1.3), ("Welington",   68, 68, 1.4) },
            meis: new[] { ("Lucas",        80, 62, 1.5), ("Alisson",       72, 65, 1.4), ("Pablo Maia", 68, 70, 1.4) },
            atas: new[] { ("Calleri",      84, 38, 1.3), ("David",         80, 40, 1.4), ("Ferreira",    75, 42, 1.4) },
            resGol: ("Jandrei",      8, 74, 0.9),
            resZag: ("Alan Franco",  38, 76, 1.0),
            resLat: ("Rafinha",      62, 62, 1.1),
            resMei: ("Galoppo",      68, 58, 1.2),
            resAta: ("André Anderson", 70, 36, 1.2));

        // ---- Grêmio (GRE) ----
        AddTeamPlayers(teams[5],
            gol: "Marchesín",
            zags: new[] { ("Rodrigo Caio",  42, 83, 1.2), ("Kannemann",    40, 84, 1.3) },
            lats: new[] { ("João Pedro",     64, 68, 1.3), ("Reinaldo",     68, 66, 1.3) },
            meis: new[] { ("Villasanti",     70, 70, 1.4), ("Carballo",     72, 65, 1.3), ("Pepê",        78, 58, 1.5) },
            atas: new[] { ("Suárez",         85, 36, 1.3), ("Diego Costa",  78, 40, 1.3), ("Cristaldo",   76, 42, 1.4) },
            resGol: ("Gabriel Grando", 8, 72, 0.9),
            resZag: ("Rodrigo Ely",    36, 76, 1.0),
            resLat: ("Fábio",          60, 62, 1.1),
            resMei: ("Edenilson",      68, 60, 1.2),
            resAta: ("André",          72, 36, 1.2));

        // ---- Vasco (VAS) ----
        AddTeamPlayers(teams[6],
            gol: "Léo Jardim",
            zags: new[] { ("Léo",           40, 82, 1.2), ("João Victor",   38, 80, 1.1) },
            lats: new[] { ("Paulo Henrique", 64, 68, 1.3), ("Piton",         66, 66, 1.3) },
            meis: new[] { ("Praxedes",       68, 66, 1.3), ("Sforza",        70, 65, 1.4), ("Payet",        80, 55, 1.3) },
            atas: new[] { ("Vegetti",        82, 38, 1.3), ("Rossi",         76, 40, 1.3), ("Erick",         72, 42, 1.4) },
            resGol: ("Keiller",       8, 70, 0.9),
            resZag: ("Anderson",      34, 74, 1.0),
            resLat: ("Puma Rodríguez", 62, 60, 1.1),
            resMei: ("Jair",           65, 60, 1.2),
            resAta: ("Rayan",          68, 34, 1.2));

        // ---- Botafogo (BOT) ----
        AddTeamPlayers(teams[7],
            gol: "Gatito Fernández",
            zags: new[] { ("Alexander Barboza", 44, 86, 1.3), ("Philipe Sampaio", 40, 82, 1.2) },
            lats: new[] { ("Marçal",             68, 70, 1.4), ("Damián Suárez",   65, 68, 1.3) },
            meis: new[] { ("Marlon Freitas",      72, 68, 1.4), ("Tchê Tchê",       70, 70, 1.4), ("Eduardo",     75, 62, 1.4) },
            atas: new[] { ("Tiquinho Soares",     85, 38, 1.3), ("Savarino",        80, 42, 1.4), ("Júnior Santos", 76, 40, 1.4) },
            resGol: ("Lucas Perri",      8, 75, 0.9),
            resZag: ("Victor Cuesta",   36, 76, 1.0),
            resLat: ("Rafael",           60, 62, 1.1),
            resMei: ("Danilo Barbosa",   68, 62, 1.2),
            resAta: ("Diego Hernández",  70, 36, 1.2));

        // Save all players to get their IDs
        var allPlayers = playerDefs.Select(pd => pd.Player).ToList();
        await db.Players.AddRangeAsync(allPlayers);
        await db.SaveChangesAsync();

        // Build PlayerSpecs now that player IDs are populated
        var allSpecs = playerDefs.Select(pd => MakeSpec(
            pd.Player.Id,
            pd.Posicao,
            pd.Ataque,
            pd.Defesa,
            pd.Resistencia,
            pd.Titularidade)).ToList();

        await db.PlayerSpecs.AddRangeAsync(allSpecs);
        await db.SaveChangesAsync();
    }
}
