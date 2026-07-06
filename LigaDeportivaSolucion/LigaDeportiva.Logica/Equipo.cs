using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LigaDeportiva.Logica
{
    public class Equipo
    {
        public int Id { get; set; }
        public string Club { get; set; }
        public string NombreCategoria { get; set; }
        public string Nombre { get; set; }
        public int Puntos { get; set; } = 0;
    }
}
