using WinFormsApp6.Forms;
using WinFormsApp6.Repositories;
using WinFormsApp6.Repositories.Interfaces;
using WinFormsApp6.Services;
using Microsoft.Extensions.Configuration;

namespace WinFormsApp6
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Cargar configuración
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString = configuration.GetConnectionString("DefaultConnection");

            // Crear repositorio y servicio
            IUserRepository userRepository = new UserRepository(connectionString);
            UserService userService = new UserService(userRepository);

            // Mostrar el formulario principal
            Application.Run(new UsersListForm(userService));
        }
    }
}