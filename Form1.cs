namespace TemperatureConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double temp;

            if (!double.TryParse(txtTemperature.Text, out temp))
            {
                MessageBox.Show("Please enter a valid temperature.");
                return;
            }

            if (cmbConversion.SelectedItem == null)
            {
                MessageBox.Show("Please select a conversion type.");
                return;
            }

            double result = 0;

            switch (cmbConversion.SelectedItem.ToString())
            {
                case "Celsius to Fahrenheit":
                    result = (temp * 9 / 5) + 32;
                    lblResult.Text = "Result: " + result.ToString("F2") + " °F";
                    break;

                case "Fahrenheit to Celsius":
                    result = (temp - 32) * 5 / 9;
                    lblResult.Text = "Result: " + result.ToString("F2") + " °C";
                    break;

                case "Celsius to Kelvin":
                    result = temp + 273.15;
                    lblResult.Text = "Result: " + result.ToString("F2") + " K";
                    break;

                case "Kelvin to Celsius":
                    result = temp - 273.15;
                    lblResult.Text = "Result: " + result.ToString("F2") + " °C";
                    break;
                case "Fahrenheit to Kelvin":
                    result = (temp - 32) * 5 / 9 + 273.15;
                    lblResult.Text = "Result: " + result.ToString("F2") + " K";
                    break;

                case "Kelvin to Fahrenheit":
                    result = (temp - 273.15) * 9 / 5 + 32;
                    lblResult.Text = "Result: " + result.ToString("F2") + " °F";
                    break;
            }
        }

        private void cmbConversion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTemperature_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTemperature.Clear();
            cmbConversion.SelectedIndex = -1;
            lblResult.Text = "Result:";
        }
    }
}
