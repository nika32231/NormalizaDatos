using System;
using System.Collections.Generic;
using System.Globalization;

class Equipo
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
}

class Competicion
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
}

class Partido
{
    public int Id { get; set; }
    public int Equipo1Id { get; set; }
    public int Equipo2Id { get; set; }
    public int CompeticionId { get; set; }
    public string? Resultado { get; set; }
    public DateOnly Fecha { get; set; }
}

class Program
{
    static void Main()
    {
        List<string> datos = new List<string> {
            "Real Madrid;Barcelona;2-1;Liga;2025-10-12",
            "Atlético de Madrid;Sevilla;1-0;Liga;2025-10-13",
            "Barcelona;Valencia;3-2;Copa del Rey;2025-10-14",
            "Sevilla;Real Madrid;0-2;Liga;2025-10-15",
            "Valencia;Atlético de Madrid;1-1;Copa del Rey;2025-10-16",
            "Real Madrid;Atlético de Madrid;2-2;Liga;2025-10-17",
            "Barcelona;Sevilla;4-0;Liga;2025-10-18",
            "Valencia;Real Madrid;0-1;Copa del Rey;2025-10-19",
            "Atlético de Madrid;Barcelona;1-3;Liga;2025-10-20",
            "Sevilla;Valencia;2-2;Copa del Rey;2025-10-21"
        };

        // Sin LINQ: construir listados manteniendo el orden de aparición
        var equiposMap = new Dictionary<string, int>();
        var equipos = new List<Equipo>();
        var competMap = new Dictionary<string, int>();
        var competiciones = new List<Competicion>();
        var partidos = new List<Partido>();

        int nextEquipoId = 1;
        int nextCompetId = 1;
        int nextPartidoId = 1;

        foreach (var linea in datos)
        {
            var parts = linea.Split(';', StringSplitOptions.TrimEntries);
            string local = parts[0];
            string visitante = parts[1];
            string resultado = parts[2];
            string compet = parts[3];
            string fechaTxt = parts[4];

            if (!equiposMap.ContainsKey(local))
            {
                equiposMap[local] = nextEquipoId++;
                equipos.Add(new Equipo { Id = equiposMap[local], Nombre = local });
            }
            if (!equiposMap.ContainsKey(visitante))
            {
                equiposMap[visitante] = nextEquipoId++;
                equipos.Add(new Equipo { Id = equiposMap[visitante], Nombre = visitante });
            }
            if (!competMap.ContainsKey(compet))
            {
                competMap[compet] = nextCompetId++;
                competiciones.Add(new Competicion { Id = competMap[compet], Nombre = compet });
            }

            var partido = new Partido
            {
                Id = nextPartidoId++,
                Equipo1Id = equiposMap[local],
                Equipo2Id = equiposMap[visitante],
                CompeticionId = competMap[compet],
                Resultado = resultado,
                Fecha = DateOnly.ParseExact(fechaTxt, "yyyy-MM-dd", CultureInfo.InvariantCulture)
            };
            partidos.Add(partido);
        }

        // Salida
        Console.WriteLine("Equipos:");
        foreach (var e in equipos)
        {
            Console.WriteLine($"{e.Id}: {e.Nombre}");
        }
        Console.WriteLine();
        Console.WriteLine("Competiciones:");
        foreach (var c in competiciones)
        {
            Console.WriteLine($"{c.Id}: {c.Nombre}");
        }
        Console.WriteLine();
        Console.WriteLine("Partidos:");
        foreach (var p in partidos)
        {
            Console.WriteLine($"{p.Id}: Equipo1={p.Equipo1Id}, Equipo2={p.Equipo2Id}, Competicion={p.CompeticionId}, Resultado={p.Resultado}, Fecha={p.Fecha.ToString("dd/MM/yyyy")}");
        }
    }
}