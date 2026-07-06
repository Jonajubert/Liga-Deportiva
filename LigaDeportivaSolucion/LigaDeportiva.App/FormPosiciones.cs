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
    public partial class FormPosiciones : Form
    {
        public FormPosiciones()
        {
            InitializeComponent();
        }

        private void FormPosiciones_Load(object sender, EventArgs e)
        {
            // Limpio los campos
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            // Registro Completo de posiciones
            dataGridView1.Columns.Add("Equipo", "Equipo");
            dataGridView1.Columns.Add("PJ", "Jugados");
            dataGridView1.Columns.Add("PG", "Ganados");
            dataGridView1.Columns.Add("PE", "Empatados");
            dataGridView1.Columns.Add("PP", "Perdidos");
            dataGridView1.Columns.Add("PTS", "Puntos");

            // Tabla calculada desde el gestor global
            List<FilaPosicion> tabla = Program.GestorGlobal.CalcularTablaPosiciones();

            // se envia al grid
            foreach (FilaPosicion fila in tabla)
            {
                dataGridView1.Rows.Add(
                    fila.NombreEquipo,
                    fila.PartidosJugados,
                    fila.PartidosGanados,
                    fila.PartidosEmpatados,
                    fila.PartidosPerdidos,
                    fila.Puntos
                );
            }
        }

        private void Volver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}