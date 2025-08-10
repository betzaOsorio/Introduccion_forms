namespace Introduccion_formularios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSaludo_Click(object sender, EventArgs e)
        {
            label1.Text = "¡Hola, WinForms!";
            btnSaludo.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (double.TryParse(textBox1.Text, out double temperatura))
            {
                double resultado = 0;

                if (comboBox1.SelectedItem.ToString() == "Celsius a Fahrenheit")
                {
                    resultado = (temperatura * 9 / 5) + 32;
                    lblResult.Text = $"{resultado:F2} °F";
                }
                else if (comboBox1.SelectedItem.ToString() == "Fahrenheit a Celsius")
                {
                    resultado = (temperatura - 32) * 5 / 9;
                    lblResult.Text = $"{resultado:F2} °C";
                }
                else
                {
                    errorProvider1.SetError(comboBox1, "Seleccione una conversión válida.");
                    return;
                }
            }
            else
            {
                errorProvider1.SetError(textBox1, "Ingrese un número válido.");

            }
        }


        private bool Validar(out double numero1, out double numero2)
        {
            numero1 = 0;
            numero2 = 0;

            if (!double.TryParse(txt1.Text, out numero1))
            {
                MessageBox.Show("Ingrese un número válido.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!double.TryParse(txt2.Text, out numero2))
            {
                MessageBox.Show("Ingrese un número válido.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            if (Validar(out double numero1, out double numero2))
            {
                double resultado = numero1 + numero2;
                lblresultado.Text = "Resultado: " + resultado;
            }
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            if (Validar(out double numero1, out double numero2))
            {
                double resultado = numero1 - numero2;
                lblresultado.Text = "Resultado: " + resultado;
            }
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            if (Validar(out double numero1, out double numero2))
            {
                double resultado = numero1 * numero2;
                lblresultado.Text = "Resultado: " + resultado;
            }
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            if (Validar(out double numero1, out double numero2))
            {
                if (numero2 == 0)
                {
                    MessageBox.Show("No se puede dividir por cero.", "Error de división", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                double resultado = numero1 / numero2;
                lblresultado.Text = "Resultado: " + resultado;
            }
        }
    }
}

