using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LigaDeportiva.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // --- SECCIÓN DE REPORTES EN ARCHIVOS (.TXT) ---

        // Botón para exportar el Reporte General (Equipos, Jugadores, Partidos)
        private void btnReporteGeneral_Click(object sender, EventArgs e)
        {
            SaveFileDialog selectorDestino = new SaveFileDialog();
            selectorDestino.Filter = "Archivo de Texto|*.txt";
            selectorDestino.Title = "Guardar Reporte General de la Liga";
            selectorDestino.FileName = "reporte_general_liga.txt";

            if (selectorDestino.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Llamamos al atributo GestorGlobal de Program.cs para escribir el archivo
                    Program.GestorGlobal.GenerarReporteGeneral(selectorDestino.FileName);

                    MessageBox.Show("¡El reporte general se ha generado con éxito en la ruta seleccionada!",
                                    "Reporte Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar el archivo: " + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Botón para exportar la Tabla de Posiciones y sus Destacados (Tema 1)
        private void btnReporteEstadistico_Click(object sender, EventArgs e)
        {
            SaveFileDialog selectorDestino = new SaveFileDialog();
            selectorDestino.Filter = "Archivo de Texto|*.txt";
            selectorDestino.Title = "Guardar Tabla de Posiciones";
            selectorDestino.FileName = "tabla_posiciones_liga.txt";

            if (selectorDestino.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Llamamos al método que calcula y escribe la estadística en el archivo
                    Program.GestorGlobal.GenerarReporteEstadistico(selectorDestino.FileName);

                    MessageBox.Show("¡La tabla de posiciones se ha exportado con éxito!",
                                    "Estadísticas Listas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar el archivo: " + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- SECCIÓN DE APERTURA DE VENTANAS SECUNDARIAS ---

        private void btnEquipos_Click(object sender, EventArgs e)
        {
            // Aquí abriremos la ventana de Equipos más adelante
            FormEquipos ventanaEquipos = new FormEquipos();
            ventanaEquipos.ShowDialog();
        }

        private void btnJugadores_Click(object sender, EventArgs e)
        {
            // Aquí abriremos la ventana de Jugadores más adelante
            FormJugadores ventanaJugadores = new FormJugadores();
            ventanaJugadores.ShowDialog();
        }

        private void btnPartidos_Click(object sender, EventArgs e)
        {
            // Aquí abriremos la ventana de Partidos más adelante
            FormPartidos ventanaPartidos = new FormPartidos();
            ventanaPartidos.ShowDialog();
        }

        private void btnVerTabla_Click(object sender, EventArgs e)
        {
            // Aquí abriremos la ventana de Estadísticas más adelante
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // 1. Nombre del archivo de texto
            string nombreArchivo = "Reporte_General_Jugadores.txt";

            // 2. Creamos y escribimos el archivo directamente
            using (System.IO.StreamWriter escritor = new System.IO.StreamWriter(nombreArchivo))
            {
                escritor.WriteLine("==================================================");
                escritor.WriteLine("            REPORTE GENERAL DE JUGADORES          ");
                escritor.WriteLine("==================================================");
                escritor.WriteLine($"Fecha de generación: {System.DateTime.Now.ToString("dd/MM/yyyy HH:mm")}");
                escritor.WriteLine("--------------------------------------------------\n");

                // 3. Recorremos la lista global de jugadores
                foreach (var jug in Program.GestorGlobal.ListaJugadores)
                {
                    // Usamos las variables clásicas de tu clase Jugador (Apellido, Nombre, Club, Dni)
                    escritor.WriteLine($"Jugador: {jug.Apellido}, {jug.Nombre} | DNI: {jug.Dni}");
                }
            }

            // 4. Cartelito de aviso
            MessageBox.Show($"¡Reporte general exportado con éxito!\nGuardado como: {nombreArchivo}\n(Lo encontrás en la carpeta bin/Debug)", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // 1.Definimos el nombre del archivo para el ranking
            string nombreArchivo = "Ranking_Tabla_Posiciones.txt";

            // 2. Traemos la lista de equipos y la ordenamos de mayor a menor puntaje
            var listaEquipos = Program.GestorGlobal.ListaEquipos;
            var listaOrdenada = listaEquipos.OrderByDescending(eq => eq.Puntos).ToList();

            // 3. Usamos StreamWriter para crear y escribir el archivo de texto
            using (System.IO.StreamWriter escritor = new System.IO.StreamWriter(nombreArchivo))
            {
                escritor.WriteLine("==================================================");
                escritor.WriteLine("               TABLA DE POSICIONES                ");
                escritor.WriteLine("==================================================");
                escritor.WriteLine($"Fecha de actualización: {System.DateTime.Now.ToString("dd/MM/yyyy HH:mm")}");
                escritor.WriteLine("--------------------------------------------------");
                escritor.WriteLine(string.Format("{0,-5} | {1,-20} | {2,-15} | {3,-6}", "Pos", "Club / Equipo", "Categoría", "Pts"));
                escritor.WriteLine("--------------------------------------------------");

                int puesto = 1;
                // 4. Recorremos la lista ordenada y la guardamos en el archivo
                foreach (var eq in listaOrdenada)
                {
                    // Usamos tus variables exactas que funcionaron en la grilla
                    escritor.WriteLine(string.Format("{0,-5} | {1,-20} | {2,-15} | {3,-6}",
                        puesto + "°",
                        eq.Nombre,
                        eq.NombreCategoria,
                        eq.Puntos));

                    puesto++;
                }
                escritor.WriteLine("==================================================");
            }
                // 5. Cartel de éxito
                MessageBox.Show($"¡Tabla de posiciones exportada con éxito!\nGuardado como: {nombreArchivo}\n(Revisá la carpeta bin/Debug)", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormPosiciones ventanaPosiciones = new FormPosiciones();
            ventanaPosiciones.ShowDialog();
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            FormHistorialPartidos ventanaHistorial = new FormHistorialPartidos();
            ventanaHistorial.ShowDialog();
        }
    }
}
