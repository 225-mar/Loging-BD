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
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            frmRegistro menu = new frmRegistro();
            menu.Show();
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            ver menu = new ver();
            menu.Show();
        }
    }
}
