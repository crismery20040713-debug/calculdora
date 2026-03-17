namespace calculadora;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    double ObtenerNumero(Entry campo)
    {
        double numero = 0;

        if (!string.IsNullOrWhiteSpace(campo.Text))
        {
            double.TryParse(campo.Text, out numero);
        }

        return numero;
    }

    private void Sumar_Clicked(object sender, EventArgs e)
    {
        double n1 = ObtenerNumero(Numero1);
        double n2 = ObtenerNumero(Numero2);

        Resultado.Text = (n1 + n2).ToString();
    }

    private void Restar_Clicked(object sender, EventArgs e)
    {
        double n1 = ObtenerNumero(Numero1);
        double n2 = ObtenerNumero(Numero2);

        Resultado.Text = (n1 - n2).ToString();
    }

    private void Multiplicar_Clicked(object sender, EventArgs e)
    {
        double n1 = ObtenerNumero(Numero1);
        double n2 = ObtenerNumero(Numero2);

        Resultado.Text = (n1 * n2).ToString();
    }

    private void Dividir_Clicked(object sender, EventArgs e)
    {
        double n1 = ObtenerNumero(Numero1);
        double n2 = ObtenerNumero(Numero2);

        if (n2 == 0)
        {
            Resultado.Text = "No se puede dividir entre 0";
            return;
        }

        Resultado.Text = (n1 / n2).ToString();
    }
}