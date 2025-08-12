using modelos.entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistas.formulario
{
    public partial class frmActualizar: Form
    {
        public frmActualizar()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmActualizar_Load(object sender, EventArgs e)
        {
            Cargar();
            insertarCargar();
            cargarZapato();
        }
        private void Cargar()
        {
            cbCategoria.DataSource = null;
            cbCategoria.DataSource = categoria.cargarCategoria();
            cbCategoria.DisplayMember = "Nombre";
            cbCategoria.ValueMember = "Id";
            cbCategoria.SelectedIndex = -1;
        }

        private void insertarCargar()
        {
            cbInsertarCategoria.DataSource = null;
            cbInsertarCategoria.DataSource = categoria.cargarCategoria();
            cbInsertarCategoria.DisplayMember = "Nombre";
            cbInsertarCategoria.ValueMember = "Id";
            cbInsertarCategoria.SelectedIndex = -1;
        }

        private void cargarZapato()
        {
            dgvZapato.DataSource = null;
            dgvZapato.DataSource = zapatos.cargar_zapatos();

            dgvActualizar.DataSource = null;
            dgvActualizar.DataSource = zapatos.cargar_zapatos();

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            try
            {
                zapatos p = new zapatos();
                if (string.IsNullOrWhiteSpace(txtinsertarNombre.Text))
                {
                    MessageBox.Show("Debe ingresar un nombre", "Error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPrecioInsertar.Text) || !double.TryParse(txtPrecioInsertar.Text, out double precio))
                {
                    MessageBox.Show("Debe ingresar un precio válido", "Error");
                    return;
                }

                if (cbInsertarCategoria.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar una categoría", "Error");
                    return;
                }
                p.Nombre = txtinsertarNombre.Text;
                p.Precio = double.Parse(txtPrecioInsertar.Text);
                p.FechaCreacion = dtpInsertarFecha.Value;
                p.ImageURL = "";
                p.IdCategoria = Convert.ToInt32(cbInsertarCategoria.SelectedValue);
                p.insertar();
                cargarZapato();
            }
            catch (Exception es)
            {

                MessageBox.Show("error" + es, "Error de informacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            zapatos eliminar = new zapatos();
            int id = int.Parse(dgvActualizar.CurrentRow.Cells[0].Value.ToString());
            string registroEliminar = dgvActualizar.CurrentRow.Cells[1].Value.ToString();
            DialogResult respuesta = MessageBox.Show("quieres eliminar a ese pobre registro\n" + registroEliminar,
                "advertencia eliminaras un registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                if (eliminar.eliminarZapato(id) == true)
                {
                    MessageBox.Show("registro eliminado\n" + registroEliminar,
                        "eliminando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarZapato();
                }
            }
            else
            {
               
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre", "Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrecio.Text) || !double.TryParse(txtPrecio.Text, out double precio))
            {
                MessageBox.Show("Debe ingresar un precio válido", "Error");
                return;
            }

            if (cbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una categoría", "Error");
                return;
            }
            zapatos zapatos = new zapatos();
            zapatos.Nombre = txtNombre.Text;
            zapatos.Precio = double.Parse(txtPrecio.Text);
            zapatos.FechaCreacion = dtpFecha.Value;
            zapatos.Categoria = cbCategoria.Text;
            zapatos.IdZapato = int.Parse(dgvZapato.CurrentRow.Cells[0].Value.ToString());

            if (zapatos.actulizar() == true)
            {
                MessageBox.Show("registro actualizado correctamente", "actualizando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarZapato();
            }
            else
            {
                MessageBox.Show("error al actualizar el registro", "Error de informacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvZapato_DoubleClick(object sender, EventArgs e)
        {
            txtNombre.Text = dgvZapato.CurrentRow.Cells[1].Value.ToString();
            txtPrecio.Text = dgvZapato.CurrentRow.Cells[2].Value.ToString();
            cbCategoria.Text = dgvZapato.CurrentRow.Cells[4].Value.ToString();


        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvZapato.DataSource = null;
                dgvZapato.DataSource = zapatos.buscar(txtBuscar.Text);
            }
            catch (Exception es)
            {

                MessageBox.Show("error" + es);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dgvZapato.DataSource = null;
                dgvZapato.DataSource = zapatos.buscar(txtBuscar.Text);
            }
            catch (Exception es)
            {

                MessageBox.Show("error" + es);
            }
        }
    }
}
