// Archivo: FormMenu.cs
// Propósito: Pantalla principal del juego.
// Fecha: 15/05/2026

using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizContabilidad.Forms
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        // Botón para iniciar el juego
        private void btnJugar_Click(object sender, EventArgs e)
        {
            // Creamos e iniciamos el Nivel 1, con puntuación inicial de 0
            FormNivel formNivel = new FormNivel(1, 0);
            
            // Ocultamos el menú actual
            this.Hide();
            
            // Mostramos el nivel y cuando se cierre, volvemos a mostrar el menú
            formNivel.ShowDialog();
            this.Show();
        }

        // Botón para salir de la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
