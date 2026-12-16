namespace FarmaciaApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Infra.ConfigureDI.Configure();
            Application.Run(new FormPrincipal());
        }
    }
}