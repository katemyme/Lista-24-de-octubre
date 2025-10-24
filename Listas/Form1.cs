using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Listas
{
    public partial class Form1 : Form
    {
        List<string> frutas = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void tbFrutas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                frutas.Add(tbFrutas.Text);  
                tbFrutas.Clear();
                tbFrutas.Focus();
                lbFrutas.Text = MostrarFrutas();


            }

        }

        public string MostrarFrutas()
        {
            String msn = "";
            foreach (string fruta in frutas)
            {
                msn += fruta + " | ";
            }
            return msn;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            frutas.Sort();
            lblListaO.Text = MostrarFrutas();

        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (frutas.Count > 0)
            {
                frutas.RemoveAt(frutas.Count - 1);
                lblListaO.Text = MostrarFrutas();
                lbFrutas.Text = MostrarFrutas();
            }
        }
    }
}
