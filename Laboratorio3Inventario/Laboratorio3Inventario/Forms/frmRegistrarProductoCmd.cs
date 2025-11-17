using Laboratorio3Inventario.Models;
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
using System.Globalization;

namespace Laboratorio3Inventario.Forms
{
    public partial class frmRegistrarProductoCmd : Form
    {
        private readonly Producto _productoOriginal;

        private readonly ProductoRepository _repo = new ProductoRepository();

        public frmRegistrarProductoCmd(Producto producto)
        {
            InitializeComponent();
            _productoOriginal = producto;
        }

        private bool ValidarCamposProductoCmd(out decimal precio, out int cantidad, out int stockMinimo)
        {
            precio = 0;
            cantidad = 0;
            stockMinimo = 0;

            if (string.IsNullOrWhiteSpace(txtNombreCmd.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.");
                txtNombreCmd.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCodigoCmd.Text))
            {
                MessageBox.Show("Ingrese el código del producto.");
                txtCodigoCmd.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategoriaCmd.Text))
            {
                MessageBox.Show("Ingrese la categoría del producto.");
                txtCategoriaCmd.Focus();
                return false;
            }

            var textoPrecio = txtPrecioUnitarioCmd.Text.Replace(",", ".");
            if (!decimal.TryParse(textoPrecio, NumberStyles.Number, CultureInfo.InvariantCulture, out precio))
            {
                MessageBox.Show("Ingrese un precio válido (número).");
                txtPrecioUnitarioCmd.Focus();
                return false;
            }

            if (!int.TryParse(txtCantidadCmd.Text, out cantidad))
            {
                MessageBox.Show("Ingrese una cantidad válida (entero).");
                txtCantidadCmd.Focus();
                return false;
            }

            if (!int.TryParse(txtStockMinimoCmd.Text, out stockMinimo))
            {
                MessageBox.Show("Ingrese un stock mínimo válido (entero).");
                txtStockMinimoCmd.Focus();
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

        private void frmRegistrarProductoCmd_Load(object sender, EventArgs e)
        {
            txtNombreCmd.Text = _productoOriginal.Nombre;
            txtCodigoCmd.Text = _productoOriginal.Codigo;
            txtCategoriaCmd.Text = _productoOriginal.Categoria;
            txtPrecioUnitarioCmd.Text = _productoOriginal.PrecioUnitario.ToString();
            txtCantidadCmd.Text = _productoOriginal.Cantidad.ToString();
            txtStockMinimoCmd.Text = _productoOriginal.StockMinimo.ToString();
        }


        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposProductoCmd(out decimal precio, out int cantidad, out int stockMinimo))
                return;

            var productoActualizado = new Producto
            {
                Id = _productoOriginal.Id,
                Nombre = txtNombreCmd.Text,
                Codigo = txtCodigoCmd.Text,
                Categoria = txtCategoriaCmd.Text,
                PrecioUnitario = precio,
                Cantidad = cantidad,
                StockMinimo = stockMinimo
            };

            _repo.Actualizar(productoActualizado);

            MessageBox.Show("Producto actualizado", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
