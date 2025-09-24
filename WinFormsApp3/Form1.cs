namespace WinFormsApp3 // Цуканов Фёдор Андреевич 
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y;
            bool rez1 = double.TryParse(textBox1.Text, out x);
            if (rez1 == false)
            {
                MessageBox.Show($"Неверный формат числа {textBox1.Text}!");
            }

            bool rez2 = double.TryParse(textBox2.Text, out y);
            if (rez2 == false)
            {
                MessageBox.Show($"Неверный формат числа {textBox2.Text}!");
            }

            double final = (15 * x - 3 * y) * 2;

            label2.Text = final.ToString();


        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}