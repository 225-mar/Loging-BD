using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Loging_BD
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;database=login;uid=root;pwd=root;";
        MySqlConnection cn;
        public Form1()
        {
            InitializeComponent();

            try
            {

                cn = new MySqlConnection(connectionString);
                cn.Open();
                MessageBox.Show("Conexion Exitosa");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error al crear la conexión: " + ex.Message);
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Debe ingresar usuario y contraseña.");
                return;
            }

            bd bd = new bd();

            if (bd.ValidarLogin(usuario, contraseña))
            {
                MessageBox.Show("¡Login exitoso!");
                this.Hide();

                menu verForm = new menu();
                verForm.Show();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
