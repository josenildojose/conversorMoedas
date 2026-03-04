using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace conversorMoedas
{
    public partial class Form1 : Form
       
    {
        float valorreal;
        double resultado;
        public Form1()
        {
            InitializeComponent();
        }

        private void gg(object sender, EventArgs e)                       
        {
           
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //saber o valor em R$
            valorreal = float.Parse(txtValorReal.Text);
            //saber o valor em dolar = R$5,27 Regra de três
            //converter de real para dolar
            resultado = valorreal / (5.27);
            //mostrar resultado na label resultado
            //lblresultado.text = resultado.tostring();
            lblResultado.Text = resultado.ToString("F2");
        }
    }
}
