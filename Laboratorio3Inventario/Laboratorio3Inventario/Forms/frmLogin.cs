using Laboratorio3Inventario.Data;
using Laboratorio3Inventario.Forms;
using Laboratorio3Inventario.Helpers;
using Laboratorio3Inventario.Models;
using RepoDb;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Laboratorio3Inventario
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            CrearUsuarioPorDefecto();
        }

        private void CrearUsuarioPorDefecto()
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                bool existe = connection.QueryAll<Usuario>().Any();

                if (!existe)
                {
                    var usuario = new Usuario
                    {
                        NombreUsuario = "admin",
                        ContrasenaHash = Encriptador.EncriptarClave("admin123")
                    };

                    connection.Insert(usuario);

                    MessageBox.Show(
                        "Se creó el usuario por defecto:\nUsuario: admin\nContraseña: admin123",
                        "Usuario inicial",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuarioTexto = txtUsuario.Text.Trim();
            string claveTexto = txtContrasenia.Text;

            if (string.IsNullOrWhiteSpace(usuarioTexto) || string.IsNullOrWhiteSpace(claveTexto))
            {
                MessageBox.Show("Ingrese usuario y contraseña.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string hashIngresado = Encriptador.EncriptarClave(claveTexto);

            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                var usuario = connection.Query<Usuario>(u =>
                    u.NombreUsuario == usuarioTexto &&
                    u.ContrasenaHash == hashIngresado
                ).FirstOrDefault();

                if (usuario == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtContrasenia.Clear();
                    txtContrasenia.Focus();
                    return;
                }
            }

            var frm = new frmRegistrarProducto();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
    }
}
