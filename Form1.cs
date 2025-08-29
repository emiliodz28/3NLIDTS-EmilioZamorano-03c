using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_EmilioZamorano_03c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("se borraron los valores de los textbox");
            tbcelcius.Text = "";
            tbfahrenheit.Text = "";
            tbkelvin.Text = "0";
            /*tbcelcius.Clear();
            tbfahrenheit.Clear();
            tbkelvin:Clear();*/


        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            // Verifica si hay valor en el TextBox de Celsius
            if (!string.IsNullOrEmpty(tbcelcius.Text))
            {
                try
                {
                    double celsius = Convert.ToDouble(tbcelcius.Text);

                    // Conversión
                    double fahrenheit = (celsius * 9 / 5) + 32;
                    double kelvin = celsius + 273.15;

                    // Mostrar resultados en los textbox
                    tbfahrenheit.Text = fahrenheit.ToString("F2");
                    tbkelvin.Text = kelvin.ToString("F2");
                }
                catch
                {
                    MessageBox.Show("Ingrese un valor numérico válido en Celsius");
                }
            }
            else if (!string.IsNullOrEmpty(tbfahrenheit.Text))
            {
                try
                {
                    double fahrenheit = Convert.ToDouble(tbfahrenheit.Text);

                    // Conversión
                    double celsius = (fahrenheit - 32) * 5 / 9;
                    double kelvin = celsius + 273.15;

                    tbcelcius.Text = celsius.ToString("F2");
                    tbkelvin.Text = kelvin.ToString("F2");
                }
                catch
                {
                    MessageBox.Show("Ingrese un valor numérico válido en Fahrenheit");
                }
            }
            else if (!string.IsNullOrEmpty(tbkelvin.Text))
            {
                try
                {
                    double kelvin = Convert.ToDouble(tbkelvin.Text);

                    // Conversión
                    double celsius = kelvin - 273.15;
                    double fahrenheit = (celsius * 9 / 5) + 32;

                    tbcelcius.Text = celsius.ToString("F2");
                    tbfahrenheit.Text = fahrenheit.ToString("F2");
                }
                catch
                {
                    MessageBox.Show("Ingrese un valor numérico válido en Kelvin");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un valor en Celsius, Fahrenheit o Kelvin para calcular.");
            }
        }
    }
}
    
