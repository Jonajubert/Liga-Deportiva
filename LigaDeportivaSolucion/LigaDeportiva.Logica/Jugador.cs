using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LigaDeportiva.Logica
{
    public class Jugador
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public int Edad { get; set; }
        public int IdEquipo { get; set; }
        public bool Seguro { get; set; }
        public bool Afiliado { get; set; }
        public string NombreCompleto
        {
            get { return Apellido + ", " + Nombre; }
        }
    }
}
