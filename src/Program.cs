using System;
using System.IO;
using System.Windows;

namespace ChanganApp
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            try
            {
                AppSettings settings = AppSettings.Load(MainWindow.FindBaseDir());
                Theme.Apply(settings.Theme, settings.Accent);

                var app = new Application();
                DarkTheme.ApplyTo(app);
                app.Run(new MainWindow());
            }
            catch (Exception ex)
            {
                try
                {
                    File.AppendAllText(
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup_error.log"),
                        DateTime.Now.ToString("u") + Environment.NewLine + ex + Environment.NewLine);
                }
                catch { }
                throw;
            }
        }
    }
}
