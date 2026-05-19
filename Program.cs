// Archivo: Program.cs
// Propósito: Punto de entrada principal de la aplicación.
// Fecha: 15/05/2026

using System;
using System.Windows.Forms;
using QuizContabilidad.Forms;

namespace QuizContabilidad
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Habilitamos los estilos visuales modernos de Windows
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Iniciamos la aplicación abriendo el menú principal
            Application.Run(new FormMenu());
        }
    }
}
