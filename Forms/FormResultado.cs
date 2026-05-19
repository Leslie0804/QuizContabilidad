// Archivo: FormResultado.cs
// Propósito: Pantalla final que muestra la puntuación total y retroalimentación.
// Fecha: 15/05/2026

using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizContabilidad.Forms
{
    public partial class FormResultado : Form
    {
        private int puntuacionFinal;

        // Constructor que recibe la puntuación total lograda en los 5 niveles
        public FormResultado(int puntuacion)
        {
            InitializeComponent();
            puntuacionFinal = puntuacion;
            MostrarResultados();
        }

        // Método para evaluar la puntuación y mostrar un mensaje acorde
        private void MostrarResultados()
        {
            lblPuntuacion.Text = $"{puntuacionFinal} / 250";

            // Calculamos el rendimiento (máximo 250 puntos: 5 niveles * 5 preguntas * 10 puntos)
            if (puntuacionFinal >= 220)
            {
                lblMensaje.Text = "¡Excelente!\nTienes un dominio sobresaliente de la Contabilidad Básica.";
                lblMensaje.ForeColor = Color.DarkGreen;
            }
            else if (puntuacionFinal >= 150)
            {
                lblMensaje.Text = "¡Bien!\nTienes buenos conocimientos, pero aún puedes mejorar.";
                lblMensaje.ForeColor = Color.Orange;
            }
            else
            {
                lblMensaje.Text = "Necesitas estudiar más.\nTe recomendamos repasar los conceptos básicos.";
                lblMensaje.ForeColor = Color.IndianRed;
            }
        }

        // Botón para volver al menú principal
        private void btnVolverMenu_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra esta ventana y regresa a FormMenu (que estaba oculto)
        }
    }
}
