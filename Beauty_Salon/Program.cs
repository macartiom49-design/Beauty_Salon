using System;
using System.Windows.Forms;

namespace Beauty_Salon
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Login -> Dashboard. La "Deconectare" se revine la pagina de login.
            while (true)
            {
                using (FormLogin login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                FormDashboard dashboard = new FormDashboard();
                Application.Run(dashboard);

                if (!dashboard.Deconectat)
                {
                    return;
                }
            }
        }
    }
}
