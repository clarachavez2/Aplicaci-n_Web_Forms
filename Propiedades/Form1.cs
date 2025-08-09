namespace Propiedades
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCambiarColor_Click(object sender, EventArgs e)
        {
            string colorSeleccionado = CboColores.SelectedItem?.ToString();

            if (colorSeleccionado == null)
            {
                MessageBox.Show("Seleccione un color.");
                return;
            }

            switch (colorSeleccionado)
            {
                case "Red":
                    lblEjemplo.ForeColor = Color.Red;
                    break;
                case "Green":
                    lblEjemplo.ForeColor = Color.Green;
                    break;
                case "Blue":
                    lblEjemplo.ForeColor = Color.Blue;
                    break;
                case "Black":
                    lblEjemplo.ForeColor = Color.Black;
                    break;
                default:
                    MessageBox.Show("Color no válido.");
                    break;
            }

        }

        private void txtTamañoFuente_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtTamañoFuente.Text, out int tamaño))
            {
                lblEjemplo.Font = new Font(lblEjemplo.Font.FontFamily, tamaño);
            }
            else
            {
                MessageBox.Show("Ingrese un número válido para el tamaño de fuente.");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CboColores.Items.AddRange(new string[] { "Red", "Green", "Blue", "Black" });
            CboColores.SelectedIndex = 0;
        }
    }
}
