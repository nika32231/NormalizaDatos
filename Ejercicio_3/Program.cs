using System;
using System.Linq;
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

        // Con LINQ (sintaxis tipo SQL)
        var tokenized = from d in datos
                        let t = d.Split(';', StringSplitOptions.TrimEntries)
                        select t;

        // Equipos: usar query para obtener nombres y agrupar para distinct manteniendo orden de aparición
        var equipoNombresQuery = from t in tokenized
                                 from nombre in new[] { t[0], t[1] }
                                 group nombre by nombre into g
                                 select g.Key;

        var equipoNombres = equipoNombresQuery.ToList();
        var equipos = (from en in equipoNombres
                       select en).Select((nombre, idx) => new Equipo { Id = idx + 1, Nombre = nombre }).ToList();

        var equipoLookup = equipos.ToDictionary(e => e.Nombre!, e => e.Id);

        // Competiciones con query
        var competNombresQuery = from t in tokenized
                                 select t[3];
        var competNombres = competNombresQuery.Distinct().ToList();
        var competiciones = competNombres.Select((nombre, idx) => new Competicion { Id = idx + 1, Nombre = nombre }).ToList();
        var competLookup = competiciones.ToDictionary(c => c.Nombre!, c => c.Id);

        // Partidos: reconstruir en orden original usando Select con índice
        var partidos = tokenized.Select((t, idx) => new Partido
        {
            Id = idx + 1,
            Equipo1Id = equipoLookup[t[0]],
            Equipo2Id = equipoLookup[t[1]],
            CompeticionId = competLookup[t[3]],
            Resultado = t[2],
            Fecha = DateOnly.ParseExact(t[4], "yyyy-MM-dd", CultureInfo.InvariantCulture)
        }).ToList();

        // Salida
        Console.WriteLine("Equipos:");
        foreach (var e in equipos) Console.WriteLine($"{e.Id}: {e.Nombre}");
        Console.WriteLine();
        Console.WriteLine("Competiciones:");
        foreach (var c in competiciones) Console.WriteLine($"{c.Id}: {c.Nombre}");
        Console.WriteLine();
        Console.WriteLine("Partidos:");
        foreach (var p in partidos)
        {
            Console.WriteLine($"{p.Id}: Equipo1={p.Equipo1Id}, Equipo2={p.Equipo2Id}, Competicion={p.CompeticionId}, Resultado={p.Resultado}, Fecha={p.Fecha.ToString("dd/MM/yyyy")}");
        }
    }
}