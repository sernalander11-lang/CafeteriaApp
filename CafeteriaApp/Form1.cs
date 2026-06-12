using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace CafeteriaApp
{
    public partial class Form1 : Form
    {
        int contador = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtTamaño.Text == "" || txtPrecio.Text == "" || txtCambia.Text== "")
            {
                MessageBox.Show("es necesario que llenes todos los  campos");
                return;
            }

            if(!rdbFria.Checked && ! rdbCaliente.Checked && !rdbLicuados.Checked)
            {
                MessageBox.Show("seleccione un tipo de bebida");
                return;
            }

            Bebida bebida = null;
            if(rdbFria.Checked)
            {
                bebida = new BebidaFria(txtNombre.Text, txtTamaño.Text, float.Parse(txtPrecio.Text),int.Parse(txtCambia.Text));
            }
            else if (rdbCaliente.Checked)
            {
                bebida = new Bebidacaliente(txtNombre.Text, txtTamaño.Text, float.Parse(txtPrecio.Text), float.Parse(txtCambia.Text));
            }
            else if (rdbLicuados.Checked)
            {
                bebida = new Licuados(txtNombre.Text, txtTamaño.Text, float.Parse(txtPrecio.Text),txtCambia.Text);
            }

            if (bebida != null)
            {
                lsbBebidas.Items.Add(bebida.Preparar());
                contador++;
                lblCantidad.Text = contador + "Bebidas Registradas";
            }
            else
            {
                MessageBox.Show("selecciona un tipo de bebida ");
            }
            txtNombre.Clear();
            txtTamaño.Clear();
            txtPrecio.Clear();
            txtCambia.Clear();

            rdbFria.Checked = false;
            rdbCaliente.Checked = false;
            rdbLicuados.Checked = false;

            lblVariable.Text = "";



        }
        

        private void rdbCaliente_CheckedChanged(object sender, EventArgs e)
        {
            lblVariable.Text = "temperatura ";
        }

        private void rdbFria_CheckedChanged(object sender, EventArgs e)
        {
            if(rdbFria.Checked)
            {
                lblVariable.Text = "cantidad de hielos ";
            }
        }
        

        private void rdbLicuados_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbLicuados.Checked)
            {
                lblVariable.Text = "tipo de fruta ";
            }

        }
    }
}
