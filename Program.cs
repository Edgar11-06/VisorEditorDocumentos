using System;
using System.Windows.Forms;

namespace VisorEditorDocumentos
{
    /// <summary>
    /// Punto de entrada de la aplicación.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Habilitar estilos visuales modernos de Windows
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Configurar el manejo global de excepciones no capturadas
            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show(
                    $"Error inesperado:\n{e.Exception.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            };

            Application.Run(new MainForm());
        }
    }
}
