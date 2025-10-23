namespace SistemaCalificacionesMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Abrir primero LoginPage
            return new Window(new LoginPage());
        }
    }
}
