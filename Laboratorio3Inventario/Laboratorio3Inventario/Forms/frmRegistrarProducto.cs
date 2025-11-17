using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Laboratorio3Inventario.Data;
using Laboratorio3Inventario.Models;
using System.Globalization;

namespace Laboratorio3Inventario.Forms
{
    public partial class frmRegistrarProducto : Form
    {
        private readonly ProductoRepository repo = new ProductoRepository();

        public frmRegistrarProducto()
        {
            InitializeComponent();
        }

        private void frmRegistrarProducto_Load(object sender, EventArgs e)
        {
            CargarProductos();
            dgvRegistro.ClearSelection();
            dgvRegistro.CurrentCell = null;
        }

        private void CargarProductos()
        {
            dgvRegistro.DataSource = repo.ObtenerTodos();
            ResaltarFilasBajoStock();
            dgvRegistro.ClearSelection();
            dgvRegistro.CurrentCell = null;
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtCodigo.Clear();
            txtCategoria.Clear();
            txtPrecioUnitario.Clear();
            txtCantidad.Clear();
            txtStockMinimo.Clear();
        }

        private bool ValidarCamposProducto(out decimal precio, out int cantidad, out int stockMinimo)
        {
            precio = 0;
            cantidad = 0;
            stockMinimo = 0;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.");
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingrese el código del producto.");
                txtCodigo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                MessageBox.Show("Ingrese la categoría del producto.");
                txtCategoria.Focus();
                return false;
            }

            var textoPrecio = txtPrecioUnitario.Text.Replace(",", ".");
            if (!decimal.TryParse(textoPrecio, NumberStyles.Number, CultureInfo.InvariantCulture, out precio))
            {
                MessageBox.Show("Ingrese un precio válido (número).");
                txtPrecioUnitario.Focus();
                return false;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("Ingrese una cantidad válida (entero).");
                txtCantidad.Focus();
                return false;
            }

            if (!int.TryParse(txtStockMinimo.Text, out stockMinimo))
            {
                MessageBox.Show("Ingrese un stock mínimo válido (entero).");
                txtStockMinimo.Focus();
                return false;
            }

            return true;
        }
        private void SoloEnteros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void SoloDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;
            if (e.KeyChar == '.' || e.KeyChar == ',')
            {
                var txt = (TextBox)sender;
                if (!txt.Text.Contains('.') && !txt.Text.Contains(','))
                    return;
            }

            e.Handled = true;
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCamposProducto(out decimal precio, out int cantidad, out int stockMinimo))
                    return;

                var producto = new Producto
                {
                    Nombre = txtNombre.Text,
                    Codigo = txtCodigo.Text,
                    Categoria = txtCategoria.Text,
                    PrecioUnitario = precio,
                    Cantidad = cantidad,
                    StockMinimo = stockMinimo
                };

                repo.Insertar(producto);

                MessageBox.Show("Producto registrado correctamente",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarProductos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvRegistro_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvRegistro.Rows[e.RowIndex];

            var producto = new Producto
            {
                Id = (int)fila.Cells["Id"].Value,
                Nombre = fila.Cells["Nombre"].Value.ToString(),
                Codigo = fila.Cells["Codigo"].Value.ToString(),
                Categoria = fila.Cells["Categoria"].Value.ToString(),
                PrecioUnitario = Convert.ToDecimal(fila.Cells["PrecioUnitario"].Value),
                Cantidad = Convert.ToInt32(fila.Cells["Cantidad"].Value),
                StockMinimo = Convert.ToInt32(fila.Cells["StockMinimo"].Value)
            };

            using (var frm = new frmRegistrarProductoCmd(producto))
            {
                var resultado = frm.ShowDialog();

                if (resultado == DialogResult.OK)
                {
                    CargarProductos();
                    Limpiar();
                }
            }
        }

        private void ResaltarFilasBajoStock()
        {
            foreach (DataGridViewRow fila in dgvRegistro.Rows)
            {
                if (fila.IsNewRow) continue;

                int cantidad = Convert.ToInt32(fila.Cells["Cantidad"].Value);
                int stockMinimo = Convert.ToInt32(fila.Cells["StockMinimo"].Value);

                if (cantidad < stockMinimo)
                {
                    fila.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else
                {
                    fila.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

    }
}
