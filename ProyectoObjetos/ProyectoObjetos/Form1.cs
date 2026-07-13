using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyectoObjetos
{
    public partial class progfiltro : Form
    {
        private ConexionBD conexion = new ConexionBD();

        public progfiltro()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarComboBoxJuegos();
            CargarCombosAlta();
            EjecutarFiltro();
        }

        private void filtro_Click(object sender, EventArgs e)
        {
            EjecutarFiltro();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAltaAmigo.Text) || string.IsNullOrWhiteSpace(txtAltaJuego.Text) || cmbAltaPlataforma.SelectedValue == null)
            {
                MessageBox.Show("Por favor, completá el nombre del amigo, el título del juego y seleccioná una plataforma.");
                return;
            }

            string nombreNuevoAmigo = txtAltaAmigo.Text.Trim();
            string tituloNuevoJuego = txtAltaJuego.Text.Trim();
            int idPlataforma = Convert.ToInt32(cmbAltaPlataforma.SelectedValue);

            if (conexion.AgregarAmigoJuegoYBiblioteca(nombreNuevoAmigo, tituloNuevoJuego, idPlataforma))
            {
                MessageBox.Show($"¡Se agregó a {nombreNuevoAmigo} jugando a {tituloNuevoJuego} con éxito!");
                txtAltaAmigo.Clear();
                txtAltaJuego.Clear();
                ConfigurarComboBoxJuegos();
                EjecutarFiltro();
            }
            else
            {
                MessageBox.Show("No se pudo agregar el registro.");
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (plataforma.CurrentRow?.Cells["Amigo"]?.Value != null)
            {
                string nombreAmigo = plataforma.CurrentRow.Cells["Amigo"].Value.ToString() ?? string.Empty;
                string tituloJuego = plataforma.CurrentRow.Cells["Juego"].Value.ToString() ?? string.Empty;
                string nombrePlataforma = plataforma.CurrentRow.Cells["Plataforma"].Value.ToString() ?? string.Empty;

                var respuesta = MessageBox.Show($"¿Seguro que querés a {nombreAmigo} jugando {tituloJuego} en {nombrePlataforma}?",
                                                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    if (conexion.EliminarDeBiblioteca(nombreAmigo, tituloJuego, nombrePlataforma))
                    {
                        MessageBox.Show("Registro eliminado correctamente.");
                        EjecutarFiltro();
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccioná una fila de la tabla para eliminar.");
            }
        }

        private void eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            string juegoSeleccionado = juego.Text;

            if (juegoSeleccionado == "[Todos]" || string.IsNullOrWhiteSpace(juegoSeleccionado))
            {
                MessageBox.Show("Por favor, seleccioná un juego real de la lista para poder eliminarlo.");
                return;
            }

            // Dejamos solo la confirmación de seguridad para evitar accidentes
            var respuesta = MessageBox.Show($"¿Seguro que querés eliminar el juego '{juegoSeleccionado}' de raíz?\nEsto también lo borrará de las bibliotecas de tus amigos.",
                                            "Confirmar eliminación total", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta == DialogResult.Yes)
            {
                if (conexion.EliminarJuegoTotal(juegoSeleccionado))
                {
                    // Recarga la lista e impacta el cambio al instante sin carteles extra
                    ConfigurarComboBoxJuegos();
                    EjecutarFiltro();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el juego. Verificá la conexión con MySQL.");
                }
            }
        }

        private void ConfigurarComboBoxJuegos()
        {
            // 1. Rompemos el enlace de datos por completo
            juego.DataSource = null;

            // 2. Limpiamos manualmente cualquier residuo que haya quedado en la lista
            juego.Items.Clear();

            // 3. Traemos la lista fresca desde MySQL
            List<Juego> listaJuegos = conexion.ObtenerJuegos();

            // 4. Cargamos los títulos uno por uno a mano para que Windows Forms se entere del cambio
            juego.Items.Add("[Todos]");
            foreach (var j in listaJuegos)
            {
                juego.Items.Add(j.Titulo);
            }

            // 5. Dejamos seleccionada la primera opción por defecto
            juego.SelectedIndex = 0;
        }

        private void CargarCombosAlta()
        {
            cmbAltaPlataforma.DataSource = conexion.ObtenerPlataformas();
            cmbAltaPlataforma.DisplayMember = "Nombre";
            cmbAltaPlataforma.ValueMember = "IdPlataforma";
        }

        private void EjecutarFiltro()
        {
            List<string> listaPlataformas = new List<string>();
            if (chkPC.Checked) listaPlataformas.Add("PC");
            if (chkconsola.Checked) listaPlataformas.Add("Consola");
            if (chkmovil.Checked) listaPlataformas.Add("Móvil");

            string filtroAmigo = textBox1.Text;

            // Leemos directo con el método manual seleccionado
            string filtroJuego = juego.SelectedItem?.ToString() ?? "[Todos]";

            List<ResultadoFiltro> datos = conexion.ObtenerDatosFiltrados(filtroAmigo, filtroJuego, listaPlataformas);
            plataforma.DataSource = datos;
        }

        // Enlaces de eventos del diseñador
        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void juego_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbAltaPlataforma_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbAltaJuego_SelectedIndexChanged(object sender, EventArgs e) { }
        private void plataforma_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void chkPC_CheckedChanged(object sender, EventArgs e) { }
        private void chkconsola_CheckedChanged(object sender, EventArgs e) { }
        private void chkmovil_CheckedChanged(object sender, EventArgs e) { }

        private void juego_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Mostramos el menú flotante en la pantalla (Asegurate de usar el nombre de tu ContextMenuStrip)
                contextMenuStrip1.Show(juego, e.Location);
            }
        }

        private void editarNombreDeEsteJuegoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string juegoActual = juego.Text;

            if (juegoActual == "[Todos]" || string.IsNullOrWhiteSpace(juegoActual))
            {
                MessageBox.Show("Por favor, seleccioná un juego real de la lista para poder editarlo.");
                return;
            }

            // Mostramos una ventanita emergente para que escriban el nuevo nombre
            string nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                $"Escribí el nuevo nombre para '{juegoActual}':",
                "Editar Juego",
                juegoActual
            );

            // Si el usuario canceló o lo dejó vacío, no hacemos nada
            if (string.IsNullOrWhiteSpace(nuevoNombre) || nuevoNombre.Trim() == juegoActual)
            {
                return;
            }

            // Llamamos a MySQL para que actualice el nombre
            if (conexion.ModificarJuego(juegoActual, nuevoNombre.Trim()))
            {
                MessageBox.Show("¡Juego actualizado con éxito!");

                // Recargamos la interfaz para que muestre el nombre nuevo
                ConfigurarComboBoxJuegos();
                EjecutarFiltro();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el nombre del juego.");
            }
        }
    }
}