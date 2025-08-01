namespace Ejercicio2_IC_6932084
{
    public partial class MainPage : ContentPage
    {
     

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            try
            {
                //convierte el texto en valores double
                double A = double.Parse(entryA.Text);
                double B = double.Parse(entryB.Text);

                //ejecuta la formula
                double resultado = Math.Pow(A + B, 2) / 2;

                resultadoLabel.Text = $"Resultado: {resultado}";
            }
            catch
            {
                resultadoLabel.Text = "ingrese valores validos para A y B.";
            }
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double A = double.Parse(entryA.Text);
                double B = double.Parse(entryB.Text);

                double resultado = Math.Pow(A + B, 2) / 2;

                resultadoLabel.Text = $"Resultado: {resultado}";
            }
            catch
            //si no ingresamos los valores validos muestra el mensaje 
            {
                resultadoLabel.Text = "ingrese valores validos para A y B.";
            }
        }
    }
}
