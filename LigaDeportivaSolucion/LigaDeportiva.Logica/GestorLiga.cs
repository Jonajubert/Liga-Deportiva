using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq; // Nos sirve para ordenar la tabla de posiciones fácilmente

namespace LigaDeportiva.Logica
{
    public class GestorLiga
    {
        public List<Categoria> ListaCategorias { get; private set; }
        public List<Equipo> ListaEquipos { get; private set; }
        public List<Jugador> ListaJugadores { get; private set; }
        public List<Partido> HistorialPartidos { get; private set; }

        private int contadorEquipos = 0;

        public GestorLiga()
        {
            ListaCategorias = new List<Categoria>();
            ListaEquipos = new List<Equipo>();
            ListaJugadores = new List<Jugador>();
            HistorialPartidos = new List<Partido>();

            CargarCategoriasIniciales();
            CargarDatosIniciales();
            
        }

        // Datos iniciales para pruebas 

        private void CargarDatosIniciales()
        {
            //equipos

            AltaEquipo("Equipo1", "Primera");
            AltaEquipo("Equipo2", "Primera");

            AltaEquipo("Equipo3", "Juvenil");
            AltaEquipo("Equipo4", "Juvenil");

            AltaEquipo("Equipo5", "Primera");
            AltaEquipo("Equipo6", "Primera");

            AltaEquipo("Equipo7", "Juvenil");
            AltaEquipo("Equipo8", "Juvenil");

            AltaEquipo("Equipo9", "Infantil");
            AltaEquipo("Equipo10", "Infantil");

            //jugadores eq1

            AltaJugador("10000001", "Nombre1", "Apellido1", 20, 1, true, true);
            AltaJugador("10000002", "Nombre2", "Apellido2", 21, 1, true, false);
            AltaJugador("10000003", "Nombre3", "Apellido3", 22, 1, false, true);
            AltaJugador("10000004", "Nombre4", "Apellido4", 23, 1, true, true);
            AltaJugador("10000005", "Nombre5", "Apellido5", 24, 1, false, false);
            AltaJugador("10000006", "Nombre6", "Apellido6", 25, 1, true, false);
            AltaJugador("10000007", "Nombre7", "Apellido7", 24, 1, true, false);
            AltaJugador("10000008", "Nombre8", "Apellido8", 23, 1, true, false);
            AltaJugador("10000009", "Nombre9", "Apellido9", 25, 1, true, false);
            

            //jugadores eq2

            AltaJugador("20000001", "Nombre7", "Apellido7", 20, 2, true, true);
            AltaJugador("20000002", "Nombre8", "Apellido8", 21, 2, true, false);
            AltaJugador("20000003", "Nombre9", "Apellido9", 22, 2, false, true);
            AltaJugador("20000004", "Nombre10", "Apellido10", 23, 2, true, true);
            AltaJugador("20000005", "Nombre11", "Apellido11", 24, 2, false, false);
            AltaJugador("20000006", "Nombre12", "Apellido12", 25, 2, true, false);
            AltaJugador("20000007", "Nombre13", "Apellido13", 25, 2, true, false);
            AltaJugador("20000008", "Nombre14", "Apellido14", 24, 2, true, false);
            AltaJugador("20000009", "Nombre15", "Apellido15", 25, 2, true, false);

            // jugadores eq 3

            AltaJugador("30000001", "Nombre13", "Apellido13", 16, 3, true, true);
            AltaJugador("30000002", "Nombre14", "Apellido14", 16, 3, false, true);
            AltaJugador("30000003", "Nombre15", "Apellido15", 17, 3, true, false);
            AltaJugador("30000004", "Nombre16", "Apellido16", 17, 3, true, true);
            AltaJugador("30000005", "Nombre17", "Apellido17", 16, 3, false, false);
            AltaJugador("30000006", "Nombre18", "Apellido18", 17, 3, true, false);
            AltaJugador("30000007", "Nombre19", "Apellido19", 17, 3, true, false);
            AltaJugador("30000008", "Nombre20", "Apellido20", 16, 3, true, false);
            AltaJugador("30000009", "Nombre21", "Apellido21", 17, 3, true, false);

            //jugadores eq 4

            AltaJugador("40000001", "Nombre19", "Apellido19", 16, 4, true, true);
            AltaJugador("40000002", "Nombre20", "Apellido20", 16, 4, false, true);
            AltaJugador("40000003", "Nombre21", "Apellido21", 17, 4, true, false);
            AltaJugador("40000004", "Nombre22", "Apellido22", 17, 4, true, true);
            AltaJugador("40000005", "Nombre23", "Apellido23", 16, 4, false, false);
            AltaJugador("40000006", "Nombre24", "Apellido24", 17, 4, true, false);
            AltaJugador("40000007", "Nombre25", "Apellido25", 17, 4, true, false);
            AltaJugador("40000008", "Nombre26", "Apellido26", 16, 4, true, false);
            AltaJugador("40000009", "Nombre27", "Apellido27", 17, 4, true, false);

            //jugadores eq5

            AltaJugador("50000001", "Nombre25", "Apellido25", 20, 5, true, true);
            AltaJugador("50000002", "Nombre26", "Apellido26", 21, 5, true, false);
            AltaJugador("50000003", "Nombre27", "Apellido27", 22, 5, false, true);
            AltaJugador("50000004", "Nombre28", "Apellido28", 23, 5, true, true);
            AltaJugador("50000005", "Nombre29", "Apellido29", 24, 5, false, false);
            AltaJugador("50000006", "Nombre30", "Apellido30", 25, 5, true, false);
            AltaJugador("50000007", "Nombre31", "Apellido31", 25, 5, true, false);
            AltaJugador("50000008", "Nombre32", "Apellido32", 24, 5, true, false);
            AltaJugador("50000009", "Nombre33", "Apellido33", 25, 5, true, false);

            //jugadores eq6

            AltaJugador("60000001", "Nombre31", "Apellido31", 20, 6, true, true);
            AltaJugador("60000002", "Nombre32", "Apellido32", 21, 6, true, false);
            AltaJugador("60000003", "Nombre33", "Apellido33", 22, 6, false, true);
            AltaJugador("60000004", "Nombre34", "Apellido34", 23, 6, true, true);
            AltaJugador("60000005", "Nombre35", "Apellido35", 24, 6, false, false);
            AltaJugador("60000006", "Nombre36", "Apellido36", 25, 6, true, false);
            AltaJugador("60000007", "Nombre37", "Apellido37", 25, 6, true, false);
            AltaJugador("60000008", "Nombre38", "Apellido38", 25, 6, true, false);
            AltaJugador("60000009", "Nombre39", "Apellido39", 25, 6, true, false);

            //jugadores eq7

            AltaJugador("70000001", "Nombre37", "Apellido37", 16, 7, true, true);
            AltaJugador("70000002", "Nombre38", "Apellido38", 16, 7, true, false);
            AltaJugador("70000003", "Nombre39", "Apellido39", 17, 7, false, true);
            AltaJugador("70000004", "Nombre40", "Apellido40", 17, 7, true, true);
            AltaJugador("70000005", "Nombre41", "Apellido41", 16, 7, false, false);
            AltaJugador("70000006", "Nombre42", "Apellido42", 17, 7, true, false);
            AltaJugador("70000007", "Nombre43", "Apellido43", 17, 7, true, false);
            AltaJugador("70000008", "Nombre44", "Apellido44", 17, 7, true, false);
            AltaJugador("70000009", "Nombre45", "Apellido45", 17, 7, true, false);

            //jugadores eq8

            AltaJugador("80000001", "Nombre43", "Apellido43", 16, 8, true, true);
            AltaJugador("80000002", "Nombre44", "Apellido44", 16, 8, true, false);
            AltaJugador("80000003", "Nombre45", "Apellido45", 17, 8, false, true);
            AltaJugador("80000004", "Nombre46", "Apellido46", 17, 8, true, true);
            AltaJugador("80000005", "Nombre47", "Apellido47", 16, 8, false, false);
            AltaJugador("80000006", "Nombre48", "Apellido48", 17, 8, true, false);
            AltaJugador("80000007", "Nombre49", "Apellido49", 17, 8, true, false);
            AltaJugador("80000008", "Nombre50", "Apellido50", 16, 8, true, false);
            AltaJugador("80000009", "Nombre52", "Apellido51", 17, 8, true, false);

            //jugadores eq9

            AltaJugador("90000001", "Nombre49", "Apellido49", 10, 9, true, true);
            AltaJugador("90000002", "Nombre50", "Apellido50", 11, 9, true, false);
            AltaJugador("90000003", "Nombre51", "Apellido51", 9, 9, false, true);
            AltaJugador("90000004", "Nombre52", "Apellido52", 12, 9, true, true);
            AltaJugador("90000005", "Nombre53", "Apellido53", 8, 9, false, false);
            AltaJugador("90000006", "Nombre54", "Apellido54", 10, 9, true, false);
            AltaJugador("90000007", "Nombre55", "Apellido55", 10, 9, true, false);
            AltaJugador("90000008", "Nombre56", "Apellido56", 10, 9, true, false);
            AltaJugador("90000009", "Nombre57", "Apellido57", 10, 9, true, false);

            //jugadores eq10

            AltaJugador("91000001", "Nombre55", "Apellido55", 11, 10, true, true);
            AltaJugador("91000002", "Nombre56", "Apellido56", 10, 10, true, false);
            AltaJugador("91000003", "Nombre57", "Apellido57", 9, 10, false, true);
            AltaJugador("91000004", "Nombre58", "Apellido58", 12, 10, true, true);
            AltaJugador("91000005", "Nombre59", "Apellido59", 8, 10, false, false);
            AltaJugador("91000006", "Nombre60", "Apellido60", 11, 10, true, false);
            AltaJugador("91000007", "Nombre61", "Apellido61", 11, 10, true, false);
            AltaJugador("91000008", "Nombre62", "Apellido62", 11, 10, true, false);
            AltaJugador("91000009", "Nombre63", "Apellido63", 11, 10, true, false);

        }

        private void CargarCategoriasIniciales()
        {
            ListaCategorias.Add(new Categoria { Nombre = "Infantil", EdadMin = 2, EdadMax = 12, CupoMin = 9 });
            ListaCategorias.Add(new Categoria { Nombre = "Cadete", EdadMin = 13, EdadMax = 15, CupoMin = 9 });
            ListaCategorias.Add(new Categoria { Nombre = "Juvenil", EdadMin = 16, EdadMax = 17, CupoMin = 9 });
            ListaCategorias.Add(new Categoria { Nombre = "Primera", EdadMin = 18, EdadMax = 34, CupoMin = 9 });
            ListaCategorias.Add(new Categoria { Nombre = "Veterano", EdadMin = 35, EdadMax = 99, CupoMin = 10 });
        }



        // --- ABM EQUIPOS ---

        public void AltaEquipo(string club, string nombreCategoria)
        {
            // BUCLE TRADICIONAL: Validar que no exista el mismo club en la misma categoría
            foreach (Equipo eq in ListaEquipos)
            {
                if (eq.Club.Equals(club, StringComparison.OrdinalIgnoreCase) &&
                    eq.NombreCategoria.Equals(nombreCategoria, StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Ya existe ese club registrado en esa misma categoría.");
                }
            }

            contadorEquipos++;
            Equipo nuevoEquipo = new Equipo
            {
                Id = contadorEquipos,
                Club = club,
                NombreCategoria = nombreCategoria,
                Nombre = club + " - " + nombreCategoria
            };
            ListaEquipos.Add(nuevoEquipo);
        }

        public void BajaEquipo(int idEquipo)
        {
            // BUCLE TRADICIONAL: Buscar el equipo por ID
            Equipo equipoEncontrado = null;
            foreach (Equipo e in ListaEquipos)
            {
                if (e.Id == idEquipo)
                {
                    equipoEncontrado = e;
                    break;
                }
            }

            if (equipoEncontrado == null)
                throw new Exception("No se encontró ningún equipo con ese ID.");

            // BUCLE TRADICIONAL: Validar si el equipo tiene jugadores asignados
            bool tieneJugadores = false;
            foreach (Jugador j in ListaJugadores)
            {
                if (j.IdEquipo == idEquipo)
                {
                    tieneJugadores = true;
                    break;
                }
            }

            if (tieneJugadores)
                throw new Exception("No se puede borrar, el equipo tiene jugadores asignados.");

            ListaEquipos.Remove(equipoEncontrado);
        }

        public void ModificarEquipo(int idEquipo, string nuevoClub, string nuevaCategoria)
        {
            // BUCLE TRADICIONAL: Buscar el equipo a modificar
            Equipo equipoEncontrado = null;
            foreach (Equipo e in ListaEquipos)
            {
                if (e.Id == idEquipo)
                {
                    equipoEncontrado = e;
                    break;
                }
            }

            if (equipoEncontrado == null)
                throw new Exception("No se encontró ningún equipo con ese ID.");

            equipoEncontrado.Club = nuevoClub;
            equipoEncontrado.NombreCategoria = nuevaCategoria;
            equipoEncontrado.Nombre = nuevoClub + " - " + nuevaCategoria;
        }

        // --- ABM JUGADORES ---

        public void AltaJugador(string dni, string nombre, string apellido, int edad, int idEquipo, bool seguro, bool afiliado)
        {
            // BUCLE TRADICIONAL: Validar DNI existente (Lo que me preguntaste recién)
            foreach (Jugador j in ListaJugadores)
            {
                if (j.Dni == dni)
                {
                    throw new Exception("El DNI indicado ya existe.");
                }
            }

            // BUCLE TRADICIONAL: Buscar si el equipo elegido existe
            Equipo equipoElegido = null;
            foreach (Equipo e in ListaEquipos)
            {
                if (e.Id == idEquipo)
                {
                    equipoElegido = e;
                    break;
                }
            }

            if (equipoElegido == null)
                throw new Exception("El equipo seleccionado no existe.");

            // BUCLE TRADICIONAL: Buscar la categoría del equipo para validar la edad
            Categoria categ = null;
            foreach (Categoria c in ListaCategorias)
            {
                if (c.Nombre == equipoElegido.NombreCategoria)
                {
                    categ = c;
                    break;
                }
            }

            if (categ != null)
            {
                if (edad < categ.EdadMin || edad > categ.EdadMax)
                    throw new Exception($"La edad no es válida para la categoría {categ.Nombre} ({categ.EdadMin} a {categ.EdadMax} años).");
            }

            Jugador nuevoJugador = new Jugador
            {
                Dni = dni,
                Nombre = nombre,
                Apellido = apellido,
                Edad = edad,
                IdEquipo = idEquipo,
                Seguro = seguro,
                Afiliado = afiliado
            };
            ListaJugadores.Add(nuevoJugador);
        }

        public void BajaJugador(string dni)
        {
            // Buscar el jugador por DNI
            Jugador jugadorEncontrado = null;

            foreach (Jugador j in ListaJugadores)
            {
                if (j.Dni == dni)
                {
                    jugadorEncontrado = j;
                    break;
                }
            }

            if (jugadorEncontrado == null)
                throw new Exception("No se encontró ningún jugador con ese DNI.");

            // Eliminar el jugador encontrado
            ListaJugadores.Remove(jugadorEncontrado);
        }

        public void ModificarJugador(string dniOriginal, string nuevoDni, string nuevoNombre, string nuevoApellido,
                             int nuevaEdad, int nuevoIdEquipo, bool nuevoSeguro, bool nuevoAfiliado)
        {
            // Buscar el jugador original por DNI
            Jugador jugadorEncontrado = null;

            foreach (Jugador j in ListaJugadores)
            {
                if (j.Dni == dniOriginal)
                {
                    jugadorEncontrado = j;
                    break;
                }
            }

            if (jugadorEncontrado == null)
                throw new Exception("No se encontró ningún jugador con ese DNI.");

            // Validar que el nuevo DNI no pertenezca a otro jugador
            foreach (Jugador j in ListaJugadores)
            {
                if (j.Dni == nuevoDni && j.Dni != dniOriginal)
                {
                    throw new Exception("El nuevo DNI ya pertenece a otro jugador.");
                }
            }

            // Modificar los datos del jugador
            jugadorEncontrado.Dni = nuevoDni;
            jugadorEncontrado.Nombre = nuevoNombre;
            jugadorEncontrado.Apellido = nuevoApellido;
            jugadorEncontrado.Edad = nuevaEdad;
            jugadorEncontrado.IdEquipo = nuevoIdEquipo;
            jugadorEncontrado.Seguro = nuevoSeguro;
            jugadorEncontrado.Afiliado = nuevoAfiliado;
        }

        // --- MÓDULO DE REGISTRO DE PARTIDOS ---

        public void RegistrarPartido(Partido nuevoPartido)
        {
            if (nuevoPartido.EquipoLocal.Id == nuevoPartido.EquipoVisitante.Id)
                throw new Exception("Un equipo no puede disputar un partido contra sí mismo.");

            if (nuevoPartido.EquipoLocal.NombreCategoria != nuevoPartido.EquipoVisitante.NombreCategoria)
                throw new Exception("Los equipos deben pertenecer a la misma categoría para jugar.");

            if (nuevoPartido.TitularesLocal.Count != 5)
                throw new Exception("El equipo local debe tener exactamente 5 jugadores titulares.");

            if (nuevoPartido.TitularesVisitante.Count != 5)
                throw new Exception("El equipo visitante debe tener exactamente 5 jugadores titulares.");

            if (nuevoPartido.SuplentesLocal.Count > 3)
                throw new Exception("El equipo local no puede exceder los 3 jugadores suplentes.");

            if (nuevoPartido.SuplentesVisitante.Count > 3)
                throw new Exception("El equipo visitante no puede exceder los 3 jugadores suplentes.");

            HistorialPartidos.Add(nuevoPartido);
        }

        // --- MÓDULO DE ESTADÍSTICAS (TEMA 1) ---

        public List<FilaPosicion> CalcularTablaPosiciones()
        {
            List<FilaPosicion> tabla = new List<FilaPosicion>();

            foreach (Equipo eq in ListaEquipos)
            {
                tabla.Add(new FilaPosicion
                {
                    NombreEquipo = eq.Nombre,
                    PartidosJugados = 0,
                    PartidosGanados = 0,
                    PartidosEmpatados = 0,
                    PartidosPerdidos = 0
                });
            }

            foreach (Partido part in HistorialPartidos)
            {
                // BUCLE TRADICIONAL: Buscar la fila del local
                FilaPosicion filaLocal = null;
                foreach (FilaPosicion f in tabla)
                {
                    if (f.NombreEquipo == part.EquipoLocal.Nombre)
                    {
                        filaLocal = f;
                        break;
                    }
                }

                // BUCLE TRADICIONAL: Buscar la fila del visitante
                FilaPosicion filaVisitante = null;
                foreach (FilaPosicion f in tabla)
                {
                    if (f.NombreEquipo == part.EquipoVisitante.Nombre)
                    {
                        filaVisitante = f;
                        break;
                    }
                }

                if (filaLocal == null || filaVisitante == null) continue;

                filaLocal.PartidosJugados++;
                filaVisitante.PartidosJugados++;

                if (part.GolesLocal > part.GolesVisitante)
                {
                    filaLocal.PartidosGanados++;
                    filaVisitante.PartidosPerdidos++;
                }
                else if (part.GolesVisitante > part.GolesLocal)
                {
                    filaVisitante.PartidosGanados++;
                    filaLocal.PartidosPerdidos++;
                }
                else
                {
                    filaLocal.PartidosEmpatados++;
                    filaVisitante.PartidosEmpatados++;
                }
            }

            // ORDENAMIENTO MANUAL (Método Burbuja para ordenar por puntos de Mayor a Menor)
            // Esto reemplaza al .OrderBy de LINQ para que veas la matemática pura
            for (int i = 0; i < tabla.Count - 1; i++)
            {
                for (int j = 0; j < tabla.Count - i - 1; j++)
                {
                    // Si el de la derecha tiene más puntos que el de la izquierda, los cambiamos de lugar
                    if (tabla[j].Puntos < tabla[j + 1].Puntos)
                    {
                        FilaPosicion temporal = tabla[j];
                        tabla[j] = tabla[j + 1];
                        tabla[j + 1] = temporal;
                    }
                }
            }

            return tabla;
        }
    
        // --- NUEVO: GENERACIÓN DE ARCHIVOS DE TEXTO (REPORTES) ---

        public void GenerarReporteGeneral(string rutaArchivo)
        {
            // Usamos StreamWriter para crear y escribir el archivo
            using (System.IO.StreamWriter escritor = new System.IO.StreamWriter(rutaArchivo))
            {
                escritor.WriteLine("==================================================");
                escritor.WriteLine("           REPORTE GENERAL DE LA LIGA             ");
                escritor.WriteLine("==================================================\n");

                // 1. Sección de Equipos
                escritor.WriteLine("--- EQUIPOS REGISTRADOS ---");
                foreach (var eq in ListaEquipos)
                {
                    escritor.WriteLine($"ID: {eq.Id} | Club: {eq.Club} | Categoría: {eq.NombreCategoria}");
                }
                escritor.WriteLine();

                // 2. Sección de Jugadores
                escritor.WriteLine("--- JUGADORES REGISTRADOS ---");
                foreach (var jug in ListaJugadores)
                {
                    // Buscamos el nombre del equipo del jugador para que el reporte sea más lindo
                    var eq = ListaEquipos.Find(e => e.Id == jug.IdEquipo);
                    string nombreEquipo = eq != null ? eq.Nombre : "Sin Equipo";

                    escritor.WriteLine($"DNI: {jug.Dni} | Nombre: {jug.Apellido}, {jug.Nombre} | Edad: {jug.Edad} | Equipo: {nombreEquipo}");
                }
                escritor.WriteLine();

                // 3. Sección de Historial de Partidos
                escritor.WriteLine("--- HISTORIAL DE PARTIDOS DISPUTADOS ---");
                foreach (var part in HistorialPartidos)
                {
                    escritor.WriteLine($"Fecha: {part.Fecha.ToShortDateString()} {part.Horario} | Lugar: {part.Lugar} | Cat: {part.Categoria}");
                    escritor.WriteLine($"   RESULTADO: {part.EquipoLocal.Nombre} ({part.GolesLocal}) vs ({part.GolesVisitante}) {part.EquipoVisitante.Nombre}");
                    escritor.WriteLine("--------------------------------------------------");
                }
            }
        }

        public void GenerarReporteEstadistico(string rutaArchivo)
        {
            // Obtenemos la tabla de posiciones calculada en tiempo real
            List<FilaPosicion> tabla = CalcularTablaPosiciones();

            using (System.IO.StreamWriter escritor = new System.IO.StreamWriter(rutaArchivo))
            {
                escritor.WriteLine("==================================================");
                escritor.WriteLine("         TABLA DE POSICIONES Y ESTADÍSTICAS        ");
                escritor.WriteLine("==================================================\n");

                // Encabezados de la tabla con espacios fijos para que quede alineado como una planilla
                escritor.WriteLine(string.Format("{0,-25} {1,-5} {2,-5} {3,-5} {4,-5} {5,-5}", "Equipo", "PJ", "PG", "PE", "PP", "PTS"));
                escritor.WriteLine("----------------------------------------------------------------------");

                foreach (var fila in tabla)
                {
                    escritor.WriteLine(string.Format("{0,-25} {1,-5} {2,-5} {3,-5} {4,-5} {5,-5}",
                        fila.NombreEquipo, fila.PartidosJugados, fila.PartidosGanados, fila.PartidosEmpatados, fila.PartidosPerdidos, fila.Puntos));
                }
                escritor.WriteLine("\n==================================================");
                escritor.WriteLine("               RESUMEN DESTACADO                  ");
                escritor.WriteLine("==================================================");

                // Buscamos el equipo con más victorias y más derrotas directamente de la tabla ordenada
                if (tabla.Count > 0)
                {
                    // Como la tabla está ordenada de mayor a menor puntaje, podemos buscar los extremos usando LINQ
                    var masGanador = tabla.OrderByDescending(f => f.PartidosGanados).First();
                    var masPerdedor = tabla.OrderByDescending(f => f.PartidosPerdidos).First();

                    escritor.WriteLine($"Equipo con más victorias: {masGanador.NombreEquipo} ({masGanador.PartidosGanados} ganados)");
                    escritor.WriteLine($"Equipo con más derrotas: {masPerdedor.NombreEquipo} ({masPerdedor.PartidosPerdidos} perdidos)");
                }
                else
                {
                    escritor.WriteLine("No hay datos suficientes para calcular destacados.");
                }
            }
        }
    }
}