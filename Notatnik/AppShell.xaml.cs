namespace Notatnik
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.NewPage2), typeof(Views.NewPage2));
        }
    }
}
