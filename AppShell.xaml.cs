namespace SistemaCalificacionesMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registrar rutas de navegación si es necesario
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        }
    }
}
