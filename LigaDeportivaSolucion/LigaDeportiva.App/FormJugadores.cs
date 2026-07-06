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
    public partial class FormJugadores : Form
    {

        // Guarda el DNI del jugador seleccionado en la grilla
        private string dniJugadorSeleccionado = "";

        public FormJugadores()
        {
            InitializeComponent();
        }

        private void FormJugadores_Load(object sender, EventArgs e)
        {
            // Asociamos el evento KeyPress para que DNI y Edad solo acepten números
            txtDni.KeyPress += SoloNumeros_KeyPress;
            txtEdad.KeyPress += SoloNumeros_KeyPress;
            ActualizarGrilla();
            CargarComboClubes();
        }

        // Evento reutilizable para permitir solamente números en determinados TextBox
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite teclas de control como Backspace, Delete, etc.
            // Bloquea cualquier carácter que no sea numérico
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validaciones de campos vacíos
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtDni.Text) ||
                    string.IsNullOrWhiteSpace(txtEdad.Text))
                {
                    MessageBox.Show("Por favor, complete los campos principales (Nombre, DNI y Edad).", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validación adicional: el DNI debe contener solamente números
                // Esto refuerza la validación aunque el KeyPress ya bloquee letras al escribir
                if (!txtDni.Text.All(char.IsDigit))
                {
                    MessageBox.Show("El DNI solo puede contener números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Conversión de la edad
                if (!int.TryParse(txtEdad.Text, out int edad))
                {
                    MessageBox.Show("La edad debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Obtener el ID del equipo seleccionado en el combo
                
                // Si el combo solo tiene nombres, buscamos el ID correspondiente:
                string nombreClub = cboClubes.SelectedItem?.ToString() ?? "";
                Equipo equipoEncontrado = null;
                foreach (var equipo in Program.GestorGlobal.ListaEquipos)
                {
                    if (equipo.Nombre == nombreClub)
                    {
                        equipoEncontrado = equipo;
                        break; 
                        // salgo del ciclo

                    }
                }

                if (equipoEncontrado == null)
                {
                    MessageBox.Show("Debe seleccionar un club válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validación de edad según la categoría del equipo seleccionado
                // Buscamos la categoría correspondiente al equipo para comparar EdadMin y EdadMax
                Categoria categoriaEncontrada = null;
                foreach (var categoria in Program.GestorGlobal.ListaCategorias)
                {
                    if (categoria.Nombre == equipoEncontrado.NombreCategoria)
                    {
                        categoriaEncontrada = categoria;
                        break; 
                    }
                }

                if (categoriaEncontrada == null)
                {
                    MessageBox.Show("No se encontró la categoría correspondiente al equipo seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (edad < categoriaEncontrada.EdadMin || edad > categoriaEncontrada.EdadMax)
                {
                    MessageBox.Show(
                        $"La edad ingresada no corresponde a la categoría {categoriaEncontrada.Nombre}.\n" +
                        $"Edad permitida: desde {categoriaEncontrada.EdadMin} hasta {categoriaEncontrada.EdadMax} años.",
                        "Validación de edad",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                int idEquipo = equipoEncontrado.Id;

                // recupero los datos del jugador desde los TextBox y CheckBox
                string dni = txtDni.Text.Trim();
                string nombre = txtNombre.Text.Trim();
                string apellido = txtApellido.Text.Trim(); // <-- ¡Ahora sí lo lee del nuevo TextBox!
                bool seguro = chkSeguro.Checked;     // Da true si está tildado, false si no
                bool afiliado = chkAfiliado.Checked; // Da true si está tildado, false si no

                // llamada correspondiente al gestor para dar de alta al jugador
                Program.GestorGlobal.AltaJugador(dni, nombre, apellido, edad, idEquipo, seguro, afiliado);

                MessageBox.Show("Jugador registrado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // se limpian los campos 
                txtNombre.Clear();
                txtApellido.Clear();
                txtDni.Clear();
                txtEdad.Clear();

                ActualizarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarGrilla()
        {
            dgvJugadores.DataSource = null;
            dgvJugadores.DataSource = Program.GestorGlobal.ListaJugadores.ToList();
            
        }

        private void CargarComboClubes()
        {
            cboClubes.Items.Clear();
            // Traemos los clubes que ya guardamos en el otro formulario
            foreach (var equipo in Program.GestorGlobal.ListaEquipos)
            {
                cboClubes.Items.Add(equipo.Nombre);
            }
            if (cboClubes.Items.Count > 0) cboClubes.SelectedIndex = 0;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Volver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvJugadores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evita error si se hace clic en el encabezado
            if (e.RowIndex < 0)
                return;

            // Tomamos la fila seleccionada
            DataGridViewRow fila = dgvJugadores.Rows[e.RowIndex];

            // Guardamos el DNI para saber qué jugador modificar o eliminar
            dniJugadorSeleccionado = fila.Cells["Dni"].Value.ToString();

            // Cargamos los datos del jugador en los controles
            txtDni.Text = fila.Cells["Dni"].Value.ToString();
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
            txtEdad.Text = fila.Cells["Edad"].Value.ToString();

            chkSeguro.Checked = Convert.ToBoolean(fila.Cells["Seguro"].Value);
            chkAfiliado.Checked = Convert.ToBoolean(fila.Cells["Afiliado"].Value);

            // Buscamos el equipo del jugador para mostrarlo en el combo
            int idEquipo = Convert.ToInt32(fila.Cells["IdEquipo"].Value);

            foreach (var equipo in Program.GestorGlobal.ListaEquipos)
            {
                if (equipo.Id == idEquipo)
                {
                    cboClubes.SelectedItem = equipo.Nombre;
                    break;
                }
            }
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            try
            {
                Program.GestorGlobal.BajaJugador(dniJugadorSeleccionado);

                MessageBox.Show("Jugador dado de baja.");

                ActualizarGrilla();

                txtNombre.Clear();
                txtApellido.Clear();
                txtDni.Clear();
                txtEdad.Clear();

                dniJugadorSeleccionado = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                string nuevoDni = txtDni.Text.Trim();
                string nuevoNombre = txtNombre.Text.Trim();
                string nuevoApellido = txtApellido.Text.Trim();

                int nuevaEdad = int.Parse(txtEdad.Text);

                string nombreClub = cboClubes.SelectedItem.ToString();

                Equipo equipoEncontrado = null;

                foreach (var equipo in Program.GestorGlobal.ListaEquipos)
                {
                    if (equipo.Nombre == nombreClub)
                    {
                        equipoEncontrado = equipo;
                        break;
                    }
                }

                int nuevoIdEquipo = equipoEncontrado.Id;

                bool nuevoSeguro = chkSeguro.Checked;
                bool nuevoAfiliado = chkAfiliado.Checked;

                Program.GestorGlobal.ModificarJugador(
                    dniJugadorSeleccionado,
                    nuevoDni,
                    nuevoNombre,
                    nuevoApellido,
                    nuevaEdad,
                    nuevoIdEquipo,
                    nuevoSeguro,
                    nuevoAfiliado
                );

                MessageBox.Show("Jugador modificado correctamente.");

                ActualizarGrilla();

                txtNombre.Clear();
                txtApellido.Clear();
                txtDni.Clear();
                txtEdad.Clear();

                dniJugadorSeleccionado = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            {
                // 1. Verificamos que haya un club seleccionado
                if (cboClubes.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un equipo.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Tomamos el nombre del equipo seleccionado en el combo
                string nombreClub = cboClubes.SelectedItem.ToString();

                // 3. Buscamos el equipo correspondiente
                Equipo equipoEncontrado = null;

                foreach (var equipo in Program.GestorGlobal.ListaEquipos)
                {
                    if (equipo.Nombre == nombreClub)
                    {
                        equipoEncontrado = equipo;
                        break;
                    }
                }

                if (equipoEncontrado == null)
                {
                    MessageBox.Show("No se encontró el equipo seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. Creamos una lista auxiliar con los jugadores de ese equipo
                List<Jugador> jugadoresDelEquipo = new List<Jugador>();

                foreach (var jugador in Program.GestorGlobal.ListaJugadores)
                {
                    if (jugador.IdEquipo == equipoEncontrado.Id)
                    {
                        jugadoresDelEquipo.Add(jugador);
                    }
                }

                // 5. Mostramos en la grilla solo los jugadores encontrados
                dgvJugadores.DataSource = null;
                dgvJugadores.DataSource = jugadoresDelEquipo.ToList();

                // 6. Mensaje informativo
                MessageBox.Show("Consulta realizada correctamente.");
            }
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            ActualizarGrilla();
        }
    }
}
