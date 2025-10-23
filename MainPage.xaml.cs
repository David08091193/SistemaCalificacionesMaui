namespace SistemaCalificacionesMaui;

public partial class MainPage : ContentPage
{
    double parcial1 = 0;
    double parcial2 = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularParcial1Clicked(object sender, EventArgs e)
    {
        if (double.TryParse(txtSeg1.Text, out double seguimiento1) &&
            double.TryParse(txtExam1.Text, out double examen1))
        {
            parcial1 = (seguimiento1 * 0.3) + (examen1 * 0.2);
            lblParcial1.Text = $"Nota Parcial 1: {parcial1:F2}";
        }
        else
        {
            DisplayAlert("Error", "Ingrese notas válidas en el Parcial 1", "OK");
        }
    }

    private void OnCalcularParcial2Clicked(object sender, EventArgs e)
    {
        if (double.TryParse(txtSeg2.Text, out double seguimiento2) &&
            double.TryParse(txtExam2.Text, out double examen2))
        {
            parcial2 = (seguimiento2 * 0.3) + (examen2 * 0.2);
            lblParcial2.Text = $"Nota Parcial 2: {parcial2:F2}";
        }
        else
        {
            DisplayAlert("Error", "Ingrese notas válidas en el Parcial 2", "OK");
        }
    }

    private void OnCalcularFinalClicked(object sender, EventArgs e)
    {
        if (pickerEstudiantes.SelectedItem == null)
        {
            DisplayAlert("Error", "Seleccione un estudiante.", "OK");
            return;
        }

        double notaFinal = parcial1 + parcial2;
        lblNotaFinal.Text = $"Nota Final: {notaFinal:F2}";

        string estado;
        if (notaFinal < 5)
            estado = "Reprobado";
        else if (notaFinal < 7)
            estado = "Complementario";
        else
            estado = "Aprobado";

        lblResultado.Text = $"Estado: {estado}";

        // Obtener valores para mostrar en el DisplayAlert
        string nombre = pickerEstudiantes.SelectedItem.ToString();
        string fecha = dpFecha.Date.ToString("dd/MM/yyyy");

        // Mostrar resultado con saltos de línea
        DisplayAlert("Resultados del Estudiante",
            $"Nombre: {nombre}\n" +
            $"Fecha: {fecha}\n" +
            $"Nota Parcial 1: {parcial1:F2}\n" +
            $"Nota Parcial 2: {parcial2:F2}\n" +
            $"Nota Final: {notaFinal:F2}\n" +
            $"Estado: {estado}",
            "OK");
    }
}
