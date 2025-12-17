namespace Pyramid
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(textBox1.Text);
            double b = Convert.ToDouble(textBox2.Text);
            double H = Convert.ToDouble(textBox3.Text);
            
            double volume = calculateVolume(a, b, H);

            label6.Text = volume.ToString();

            double Area = calculateArea(a, b, H);

            label7.Text = Area.ToString();
        }
        

        private double calculateVolume(double a, double b, double H)
        {
            return a * b * H / 3;
        }

        private double calculateArea(double a, double b, double H)
        {
            double s1 = Math.Sqrt(H * H + (b * b) / 4.0);
            double s2 = Math.Sqrt(H * H + (a * a) / 4.0);
            return a * b + a * s1 + b * s2; 
        }
    }
}
