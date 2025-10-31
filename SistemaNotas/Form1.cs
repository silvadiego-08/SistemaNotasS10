using SistemaNotas.Vista;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaNotas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void carreraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmCarrera().Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var choice = MessageBox.Show("¿Desea salir del sistema?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (choice == DialogResult.Yes)
            {
                Application.Exit();
            }

        }
    }
}
