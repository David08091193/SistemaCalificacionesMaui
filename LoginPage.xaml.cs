using Microsoft.Maui.Controls;

namespace SistemaCalificacionesMaui
{
    public partial class LoginPage : ContentPage
    {
        private string[] usuarios = { "Carlos", "Ana", "Jose" };
        private string[] contrasenas = { "carlos123", "ana123", "jose123" };

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string usuarioIngresado = txtUsuario.Text?.Trim();
            string passwordIngresado = txtPassword.Text?.Trim();

            bool encontrado = false;

            for (int i = 0; i < usuarios.Length; i++)
            {
                if (usuarios[i] == usuarioIngresado && contrasenas[i] == passwordIngresado)
                {
                    encontrado = true;

                    // Mensaje de bienvenida
                    await DisplayAlert("Bienvenido", $"Hola {usuarios[i]}, sesión iniciada correctamente", "OK");

                    // Abrir AppShell (página principal con Shell)
                    Application.Current.MainPage = new AppShell();

                    break;
                }
            }

            if (!encontrado)
            {
                await DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
            }
        }
    }
}
