using LigaDeportiva.Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LigaDeportiva.App
{
    public partial class FormHistorialPartidos : Form
    {
        public FormHistorialPartidos()
        {
            InitializeComponent();
        }

        private void FormHistorialPartidos_Load(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void CargarHistorial()
        {

            
            dgvHistorial.Rows.Clear();
            dgvHistorial.Columns.Clear();

            dgvHistorial.Columns.Add("Fecha", "Fecha");
            dgvHistorial.Columns.Add("Categoria", "Categoría");
            dgvHistorial.Columns.Add("Local", "Local");
            dgvHistorial.Columns.Add("GolesLocal", "GL");
            dgvHistorial.Columns.Add("GolesVisitante", "GV");
            dgvHistorial.Columns.Add("Visitante", "Visitante");
            dgvHistorial.Columns.Add("Lugar", "Lugar");

            foreach (Partido partido in Program.GestorGlobal.HistorialPartidos)
            {
                dgvHistorial.Rows.Add(
                    partido.Fecha.ToShortDateString(),
                    partido.Categoria,
                    partido.EquipoLocal.Nombre,
                    partido.GolesLocal,
                    partido.GolesVisitante,
                    partido.EquipoVisitante.Nombre,
                    partido.Lugar
                );
            }
        }

    

        private void dgvHistorial_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evita error si se hace clic en el encabezado
            if (e.RowIndex < 0)
                return;

            // Buscamos el partido correspondiente a la fila seleccionada
            Partido partido = Program.GestorGlobal.HistorialPartidos[e.RowIndex];

            StringBuilder texto = new StringBuilder();

            texto.AppendLine("FORMACIONES DEL PARTIDO");
            texto.AppendLine("----------------------------------------");
            texto.AppendLine($"{partido.EquipoLocal.Nombre} {partido.GolesLocal} - {partido.GolesVisitante} {partido.EquipoVisitante.Nombre}");
            texto.AppendLine();

            texto.AppendLine("EQUIPO LOCAL - TITULARES");
            foreach (Jugador jugador in partido.TitularesLocal)
            {
                texto.AppendLine($"{jugador.Apellido}, {jugador.Nombre}");
            }

            texto.AppendLine();
            texto.AppendLine("EQUIPO LOCAL - SUPLENTES");
            foreach (Jugador jugador in partido.SuplentesLocal)
            {
                texto.AppendLine($"{jugador.Apellido}, {jugador.Nombre}");
            }

            texto.AppendLine();
            texto.AppendLine("EQUIPO VISITANTE - TITULARES");
            foreach (Jugador jugador in partido.TitularesVisitante)
            {
                texto.AppendLine($"{jugador.Apellido}, {jugador.Nombre}");
            }

            texto.AppendLine();
            texto.AppendLine("EQUIPO VISITANTE - SUPLENTES");
            foreach (Jugador jugador in partido.SuplentesVisitante)
            {
                texto.AppendLine($"{jugador.Apellido}, {jugador.Nombre}");
            }

            txtFormaciones.Text = texto.ToString();
        }

        private void Volver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
