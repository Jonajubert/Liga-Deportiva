using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LigaDeportiva.Logica;

namespace LigaDeportiva.App
{
    public partial class FormEquipos : Form
    {
        private int idEquipoSeleccionado = 0;

        public FormEquipos()
        {
            InitializeComponent();
        }

        private void FormEquipos_Load(object sender, EventArgs e)
        {
            CargarComboCategorias();
            ActualizarGrilla();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtClub.Text))
                {
                    MessageBox.Show("Por favor, ingrese el nombre del club.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string club = txtClub.Text.Trim();

                if (cboCategorias.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar una categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string categoria = cboCategorias.SelectedItem?.ToString() ?? "";

                Program.GestorGlobal.AltaEquipo(club, categoria);

                MessageBox.Show("Equipo registrado con éxito.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtClub.Clear();

                ActualizarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarGrilla()
        {
            dgvEquipos.DataSource = null;
            dgvEquipos.AutoGenerateColumns = true;
            
            dgvEquipos.DataSource = Program.GestorGlobal.ListaEquipos.ToList();

            dgvEquipos.ClearSelection();

        }

        private void CargarComboCategorias()
        {
            cboCategorias.Items.Clear();
            foreach (var cat in Program.GestorGlobal.ListaCategorias)
            {
                cboCategorias.Items.Add(cat.Nombre);
            }
            if (cboCategorias.Items.Count > 0) cboCategorias.SelectedIndex = 0;
        }

        private void Volver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            try
            {
                int idEquipo = Convert.ToInt32(dgvEquipos.CurrentRow.Cells["Id"].Value);
                Program.GestorGlobal.BajaEquipo(idEquipo);
                MessageBox.Show("El equipo fue dado de baja de manera exitosa !");
                ActualizarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Verificamos que el usuario haya seleccionado un equipo de la grilla
                if (idEquipoSeleccionado == 0)
                {
                    MessageBox.Show("Debe seleccionar un equipo de la grilla para modificar.",
                                    "Atención",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // 2. Validamos que el nombre del club no esté vacío
                if (string.IsNullOrWhiteSpace(txtClub.Text))
                {
                    MessageBox.Show("Debe ingresar el nombre del club.",
                                    "Atención",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // 3. Obtenemos los nuevos datos ingresados
                string nuevoClub = txtClub.Text.Trim();
                string nuevaCategoria = cboCategorias.SelectedItem.ToString();

                // 4. Llamamos a la lógica para modificar el equipo
                Program.GestorGlobal.ModificarEquipo(idEquipoSeleccionado, nuevoClub, nuevaCategoria);

                // 5. Actualizamos la grilla para reflejar los cambios
                ActualizarGrilla();

                // 6. Limpiamos los controles para una nueva operación
                txtClub.Clear();
                cboCategorias.SelectedIndex = 0;

                // Reiniciamos el ID seleccionado
                idEquipoSeleccionado = 0;

                // 7. Informamos que la modificación fue exitosa
                MessageBox.Show("Equipo modificado correctamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void dgvEquipos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idEquipoSeleccionado = Convert.ToInt32(dgvEquipos.Rows[e.RowIndex].Cells["Id"].Value);

                txtClub.Text = dgvEquipos.Rows[e.RowIndex].Cells["Club"].Value.ToString();

                cboCategorias.Text = dgvEquipos.Rows[e.RowIndex].Cells["NombreCategoria"].Value.ToString();
            }
        }
    }
}