using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace temporizador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnComvertir_Click(object sender, EventArgs e)
        {
            double valor;
         
            if (!double.TryParse(txtValor.Text, out valor))
            {
                MessageBox.Show("Por favor, introduce un valor numérico válido.");
                return;
            }

            string unidadOrigen = cmbUnidadOrigen.SelectedItem.ToString();
            string unidadDestino = cmbUnidaDestino.SelectedItem.ToString();
            double resultado = 0;

            switch (unidadOrigen)
            {
                case "Metros":
                    if (unidadDestino == "Centímetros")
                        resultado = valor * 100;
                    else if (unidadDestino == "Pulgadas")
                        resultado = valor * 39.3701;
                    else
                        resultado = valor; 
                    break;
                case "Centímetros":
                    if (unidadDestino == "Metros")
                        resultado = valor / 100;
                    else if (unidadDestino == "Pulgadas")
                        resultado = valor / 2.54;
                    else
                        resultado = valor; 
                    break;
                case "Pulgadas":
                    if (unidadDestino == "Metros")
                        resultado = valor / 39.3701;
                    else if (unidadDestino == "Centímetros")
                        resultado = valor * 2.54;
                    else
                        resultado = valor; 
                    break;
            }

           
            txtResultado.Text = resultado.ToString("N4"); 
        }
    }
    }

