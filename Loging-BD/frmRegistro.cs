using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Loging_BD
{
    public partial class frmRegistro : Form
    {
        public frmRegistro()
        {
            InitializeComponent();
        }

        public bool EsEmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string email = txtEmail.Text;
            string pass1 = txtPassword1.Text;
            string pass2 = txtPassword2.Text;
            string telefono = txtTelefono.Text;
            DateTime fechaNacimiento = dtpFechaNacimiento.Value;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(pass1))
            {
                MessageBox.Show("El usuario, nombre y contraseña son obligatorios.");
                return;
            }

            if (!EsEmailValido(email))
            {
                MessageBox.Show("Ingrese un formato de correo electrónico valido");
                return;
            }

            if (pass1 != pass2)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            bd conexion = new bd();
            if (conexion.RegistrarUsuario(usuario, pass1, nombre, apellido, email, telefono, fechaNacimiento))
            {
                MessageBox.Show("¡Usuario registrado con éxito!");
                this.Close();
            }
            else
            {
                MessageBox.Show("No se pudo completar el registro.");
            }
        }

        private void txtMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
