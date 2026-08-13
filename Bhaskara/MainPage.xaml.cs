namespace Bhaskara
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalculaBhaskara_Clicked(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(A.Text);
            double b = Convert.ToDouble(B.Text);
            double c = Convert.ToDouble(C.Text);

            double delta = Math.Pow(b, 2) - 4 * a * c;

            if (delta < 0)
            {
                lbResult.Text = "Raízes Irreiais(Δ < 0)";
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                lbResult.Text = $"x1 = {x1:0.00}   x2 = {x2:0.00}";
            }
        }
    }
}