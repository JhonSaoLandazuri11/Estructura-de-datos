using System;
using System.Collections.Generic;

class TorneoFutbol
{
    // Diccionario: Equipo → Conjunto de Jugadores
    private Dictionary<string, HashSet<string>> equipos = new Dictionary<string, HashSet<string>>();

    // Método para registrar un equipo
    public void RegistrarEquipo(string nombreEquipo)
    {
        if (!equipos.ContainsKey(nombreEquipo))
        {
            equipos[nombreEquipo] = new HashSet<string>();
            Console.WriteLine($" Equipo '{nombreEquipo}' registrado correctamente.");
        }
        else
        {
            Console.WriteLine($" El equipo '{nombreEquipo}' ya existe.");
        }
    }

    // Método para registrar un jugador en un equipo
    public void RegistrarJugador(string nombreEquipo, string nombreJugador)
    {
        if (equipos.ContainsKey(nombreEquipo))
        {
            if (equipos[nombreEquipo].Add(nombreJugador))
            {
                Console.WriteLine($" Jugador '{nombreJugador}' agregado al equipo '{nombreEquipo}'.");
            }
            else
            {
                Console.WriteLine($" El jugador '{nombreJugador}' ya está en el equipo '{nombreEquipo}'.");
            }
        }
        else
        {
            Console.WriteLine($" El equipo '{nombreEquipo}' no existe. Regístrelo primero.");
        }
    }

    // Método para mostrar todos los equipos y sus jugadores
    public void MostrarEquipos()
    {
        Console.WriteLine("\n LISTA DE EQUIPOS Y JUGADORES:");
        foreach (var equipo in equipos)
        {
            Console.WriteLine($"- Equipo: {equipo.Key}");
            foreach (var jugador in equipo.Value)
            {
                Console.WriteLine($"   • {jugador}");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        TorneoFutbol torneo = new TorneoFutbol();

        // Registrar equipos
        torneo.RegistrarEquipo("Leones");
        torneo.RegistrarEquipo("Tigres");

        // Registrar jugadores
        torneo.RegistrarJugador("Leones", "Carlos");
        torneo.RegistrarJugador("Leones", "Andrés");
        torneo.RegistrarJugador("Tigres", "Pedro");
        torneo.RegistrarJugador("Tigres", "Juan");
        torneo.RegistrarJugador("Leones", "Robinho");
        torneo.RegistrarJugador("Leones", "Ronaldo");
        torneo.RegistrarJugador("Leones", "Fede");
        torneo.RegistrarJugador("Leones", "Jhon");
        torneo.RegistrarJugador("Leones", "Thiago");
        torneo.RegistrarJugador("Leones", "Marcelo");
        torneo.RegistrarJugador("Leones", "Pepe");
        torneo.RegistrarJugador("Leones", "Vinicuis");
        torneo.RegistrarJugador("Leones", "Mbappe");
        torneo.RegistrarJugador("Leones", "Alex");
        torneo.RegistrarJugador("Leones", "Marco");
        torneo.RegistrarJugador("Leones", "Carlos"); // Intento duplicado


        // Mostrar resultados
        torneo.MostrarEquipos();

        Console.ReadKey();
    }
}
