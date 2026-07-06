using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LigaDeportiva.Logica
{
    public class Partido
    {
        // Datos básicos del encuentro
        public DateTime Fecha { get; set; }
        public string Horario { get; set; }
        public string Lugar { get; set; }
        public string Categoria { get; set; }

        // Equipos que se enfrentan (Guardamos el objeto Equipo completo, no solo el nombre)
        public Equipo EquipoLocal { get; set; }
        public Equipo EquipoVisitante { get; set; }

        // Resultado final
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }

        // Listas de jugadores que disputaron el partido
        public List<Jugador> TitularesLocal { get; set; }
        public List<Jugador> SuplentesLocal { get; set; }
        public List<Jugador> TitularesVisitante { get; set; }
        public List<Jugador> SuplentesVisitante { get; set; }

        // Constructor: Nos aseguramos de que las listas de jugadores se inicien vacías 
        // para que no tiren error de "objeto no establecido como instancia" (NullReferenceException)
        public Partido()
        {
            TitularesLocal = new List<Jugador>();
            SuplentesLocal = new List<Jugador>();
            TitularesVisitante = new List<Jugador>();
            SuplentesVisitante = new List<Jugador>();
        }
    }
}
