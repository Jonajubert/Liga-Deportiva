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
    public partial class FormPartidos : Form
    {
        public FormPartidos()
        {
            InitializeComponent();
        }

        private void FormPartidos_Load(object sender, EventArgs e)
        {
            // Limpiamos todos los combos al abrir el formulario
            cboCategoria.Items.Clear();
            cboLocal.Items.Clear();
            cboVisitante.Items.Clear();

            // Cargamos las categ disponibles desde la logica global
            foreach (var categoria in Program.GestorGlobal.ListaCategorias)
            {
                cboCategoria.Items.Add(categoria.Nombre);
            }

            // Si hay categorias ya cargadas, seleccionamos la primera por defecto
            if (cboCategoria.Items.Count > 0)
            {
                cboCategoria.SelectedIndex = 0;
            }

            // Configuramos las listas para poder seleccionar varios jugadores
            lstTitularesLocal.SelectionMode = SelectionMode.MultiExtended;
            lstSuplentesLocal.SelectionMode = SelectionMode.MultiExtended;
            lstTitularesVisitante.SelectionMode = SelectionMode.MultiExtended;
            lstSuplentesVisitante.SelectionMode = SelectionMode.MultiExtended;

            lstTitularesLocal.DisplayMember = "NombreCompleto";
            lstSuplentesLocal.DisplayMember = "NombreCompleto";
            lstTitularesVisitante.DisplayMember = "NombreCompleto";
            lstSuplentesVisitante.DisplayMember = "NombreCompleto";
        }

        private void btnRegistrarPartido_Click(object sender, EventArgs e)
        {
            try
            {
                // validar categoria y equipos
                string categoria = cboCategoria.SelectedItem?.ToString() ?? "";
                string nombreLocal = cboLocal.SelectedItem?.ToString() ?? "";
                string nombreVisitante = cboVisitante.SelectedItem?.ToString() ?? "";

                if (string.IsNullOrEmpty(categoria))
                {
                    MessageBox.Show("Debe seleccionar una categoría.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(nombreLocal) || string.IsNullOrEmpty(nombreVisitante))
                {
                    MessageBox.Show("Debe seleccionar ambos equipos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (nombreLocal == nombreVisitante)
                {
                    MessageBox.Show("Un equipo no puede jugar contra sí mismo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // validar fecha/hora y lugar
                if (string.IsNullOrWhiteSpace(txtHorario.Text) ||
                    string.IsNullOrWhiteSpace(txtLugar.Text))
                {
                    MessageBox.Show("Debe completar horario y lugar del encuentro.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // validar que gles sean itn y validar que goles sean numeros validos y no negativos
                if (!int.TryParse(txtGolesLocal.Text, out int golesLocal) ||
                    !int.TryParse(txtGolesVisitante.Text, out int golesVisitante) ||
                    golesLocal < 0 || golesVisitante < 0)
                {
                    MessageBox.Show("Los goles deben ser un numero igual o mayor a 0.", "Validación",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // validar cantidad de titulares y suplentes
                if (lstTitularesLocal.SelectedItems.Count != 5)
                {
                    MessageBox.Show("Debe seleccionar exactamente 5 titulares para el equipo local.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lstTitularesVisitante.SelectedItems.Count != 5)
                {
                    MessageBox.Show("Debe seleccionar exactamente 5 titulares para el equipo visitante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lstSuplentesLocal.SelectedItems.Count > 3)
                {
                    MessageBox.Show("El equipo local no puede tener más de 3 suplentes.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lstSuplentesVisitante.SelectedItems.Count > 3)
                {
                    MessageBox.Show("El equipo visitante no puede tener más de 3 suplentes.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Buscar Equipo
                Equipo equipoLocal = null;
                Equipo equipoVisitante = null;

                foreach (var eq in Program.GestorGlobal.ListaEquipos)
                {
                    if (eq.Nombre == nombreLocal)
                        equipoLocal = eq;

                    if (eq.Nombre == nombreVisitante)
                        equipoVisitante = eq;
                }

                if (equipoLocal == null || equipoVisitante == null)
                {
                    MessageBox.Show("Error al recuperar los datos de los equipos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validamos que ningún jugador local esté seleccionado como titular y suplente al mismo tiempo
                foreach (Jugador titular in lstTitularesLocal.SelectedItems)
                {
                    foreach (Jugador suplente in lstSuplentesLocal.SelectedItems)
                    {
                        if (titular.Dni == suplente.Dni)
                        {
                            MessageBox.Show(
                                "Un jugador del equipo local no puede ser titular y suplente al mismo tiempo.",
                                "Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                // Validamos que ningún jugador visitante esté seleccionado como titular y suplente al mismo tiempo
                foreach (Jugador titular in lstTitularesVisitante.SelectedItems)
                {
                    foreach (Jugador suplente in lstSuplentesVisitante.SelectedItems)
                    {
                        if (titular.Dni == suplente.Dni)
                        {
                            MessageBox.Show(
                                "Un jugador del equipo visitante no puede ser titular y suplente al mismo tiempo.",
                                "Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                // Crea el objeto Partido
                Partido nuevoPartido = new Partido();

                nuevoPartido.Fecha = dtpFecha.Value;
                nuevoPartido.Horario = txtHorario.Text.Trim();
                nuevoPartido.Lugar = txtLugar.Text.Trim();
                nuevoPartido.Categoria = categoria;
                nuevoPartido.EquipoLocal = equipoLocal;
                nuevoPartido.EquipoVisitante = equipoVisitante;
                nuevoPartido.GolesLocal = golesLocal;
                nuevoPartido.GolesVisitante = golesVisitante;

                // carga de titulares 
                foreach (var item in lstTitularesLocal.SelectedItems)
                {
                    nuevoPartido.TitularesLocal.Add((Jugador)item);
                }
                                
                foreach (var item in lstSuplentesLocal.SelectedItems)
                {
                    nuevoPartido.SuplentesLocal.Add((Jugador)item);
                }
                                
                foreach (var item in lstTitularesVisitante.SelectedItems)
                {
                    nuevoPartido.TitularesVisitante.Add((Jugador)item);
                }

                foreach (var item in lstSuplentesVisitante.SelectedItems)
                {
                    nuevoPartido.SuplentesVisitante.Add((Jugador)item);
                }

                // Resgistra el partido en la logica global
                Program.GestorGlobal.RegistrarPartido(nuevoPartido);

                // Actualizar posiicones
                if (golesLocal > golesVisitante)
                {
                    equipoLocal.Puntos += 3;
                }
                else if (golesVisitante > golesLocal)
                {
                    equipoVisitante.Puntos += 3;
                }
                else
                {
                    equipoLocal.Puntos += 1;
                    equipoVisitante.Puntos += 1;
                }

                MessageBox.Show("Partido registrado con exito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpieza de campos
                txtGolesLocal.Clear();
                txtGolesVisitante.Clear();
                txtHorario.Clear();
                txtLugar.Clear();

                lstTitularesLocal.ClearSelected();
                lstSuplentesLocal.ClearSelected();
                lstTitularesVisitante.ClearSelected();
                lstSuplentesVisitante.ClearSelected();
            }
            catch (Exception ex) // errores
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Volver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpiamos combos de equipos
            cboLocal.Items.Clear();
            cboVisitante.Items.Clear();

            cboLocal.Text = "";
            cboVisitante.Text = "";

            cboLocal.SelectedIndex = -1;
            cboVisitante.SelectedIndex = -1;

            // Limpiamos listas de jugadores
            lstTitularesLocal.Items.Clear();
            lstSuplentesLocal.Items.Clear();
            lstTitularesVisitante.Items.Clear();
            lstSuplentesVisitante.Items.Clear();

            if (cboCategoria.SelectedIndex == -1)
                return;

            string categoriaSeleccionada = cboCategoria.SelectedItem.ToString();

            foreach (var equipo in Program.GestorGlobal.ListaEquipos)
            {
                if (equipo.NombreCategoria == categoriaSeleccionada)
                {
                    cboLocal.Items.Add(equipo.Nombre);
                    cboVisitante.Items.Add(equipo.Nombre);
                }
            }

            if (cboLocal.Items.Count >= 2)
            {
                cboLocal.SelectedIndex = 0;
                cboVisitante.SelectedIndex = 1;
            }
        }

        private void cboLocal_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpiamos las listas del equipo local
            lstTitularesLocal.Items.Clear();
            lstSuplentesLocal.Items.Clear();

            if (cboLocal.SelectedIndex == -1)
                return;

            string nombreEquipo = cboLocal.SelectedItem.ToString();

            // Buscamos el equipo seleccionado
            Equipo equipoSeleccionado = null;

            foreach (var equipo in Program.GestorGlobal.ListaEquipos)
            {
                if (equipo.Nombre == nombreEquipo)
                {
                    equipoSeleccionado = equipo;
                    break;
                }
            }

            if (equipoSeleccionado == null)
                return;

            // Cargamos todos los jugadores del equipo
            foreach (var jugador in Program.GestorGlobal.ListaJugadores)
            {
                if (jugador.IdEquipo == equipoSeleccionado.Id)
                {
                    lstTitularesLocal.Items.Add(jugador);
                    lstSuplentesLocal.Items.Add(jugador);
                }
            }
        }

        private void cboVisitante_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpiamos las listas del equipo visitante
            lstTitularesVisitante.Items.Clear();
            lstSuplentesVisitante.Items.Clear();

            if (cboVisitante.SelectedIndex == -1)
                return;

            string nombreEquipo = cboVisitante.SelectedItem.ToString();

            Equipo equipoSeleccionado = null;

            foreach (var equipo in Program.GestorGlobal.ListaEquipos)
            {
                if (equipo.Nombre == nombreEquipo)
                {
                    equipoSeleccionado = equipo;
                    break;
                }
            }

            if (equipoSeleccionado == null)
                return;

            foreach (var jugador in Program.GestorGlobal.ListaJugadores)
            {
                if (jugador.IdEquipo == equipoSeleccionado.Id)
                {
                    lstTitularesVisitante.Items.Add(jugador);
                    lstSuplentesVisitante.Items.Add(jugador);
                }
            }
        }
    }
}
