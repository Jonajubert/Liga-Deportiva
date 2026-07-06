using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LigaDeportiva.Logica
{
    public class FilaPosicion
    {
        // Guardamos el equipo al que le corresponden estos números
        public string NombreEquipo { get; set; }

        // Atributos obligatorios del enunciado
        public int PartidosJugados { get; set; }
        public int PartidosGanados { get; set; }
        public int PartidosEmpatados { get; set; }
        public int PartidosPerdidos { get; set; }

        // Los puntos totales se calculan automáticamente con una propiedad de solo lectura:
        // (Ganado = 3 pts, Empatado = 1 pt, Perdido = 0 pts)
        public int Puntos
        {
            get
            {
                return (PartidosGanados * 3) + (PartidosEmpatados * 1);
            }
        }
    }
}
