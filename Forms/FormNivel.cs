// Archivo: FormNivel.cs
// Propósito: Pantalla que muestra las preguntas del nivel actual y maneja la lógica de respuestas.
// Fecha: 15/05/2026

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuizContabilidad.Modelos;
using QuizContabilidad.Datos;

namespace QuizContabilidad.Forms
{
    public partial class FormNivel : Form
    {
        // Variables para controlar el estado del juego
        private int nivelActual;
        private int puntuacionTotal;
        private int puntuacionNivel;
        
        // Lista de preguntas para el nivel actual
        private List<Pregunta> preguntasNivel;
        
        // Índice de la pregunta que se está mostrando actualmente
        private int indicePreguntaActual;
        
        // Contador de respuestas correctas en este nivel
        private int correctasEnNivel;

        // Constructor que recibe el nivel a jugar y la puntuación que ya trae el jugador
        public FormNivel(int nivel, int puntuacionAcumulada)
        {
            InitializeComponent();
            
            nivelActual = nivel;
            puntuacionTotal = puntuacionAcumulada;
            puntuacionNivel = 0;
            indicePreguntaActual = 0;
            correctasEnNivel = 0;

            CargarPreguntasDelNivel();
            MostrarPreguntaActual();
        }

        // Método para cargar la lista de preguntas según el nivel
        private void CargarPreguntasDelNivel()
        {
            switch (nivelActual)
            {
                case 1:
                    preguntasNivel = BancoPreguntasNivel1.ObtenerPreguntas();
                    lblTituloNivel.Text = "NIVEL 1 - Tipos de Cuentas";
                    break;
                case 2:
                    preguntasNivel = BancoPreguntasNivel2.ObtenerPreguntas();
                    lblTituloNivel.Text = "NIVEL 2 - Clasificación de Cuentas";
                    break;
                case 3:
                    preguntasNivel = BancoPreguntasNivel3.ObtenerPreguntas();
                    lblTituloNivel.Text = "NIVEL 3 - Cuentas T y Movimientos";
                    break;
                case 4:
                    preguntasNivel = BancoPreguntasNivel4.ObtenerPreguntas();
                    lblTituloNivel.Text = "NIVEL 4 - Asientos de Diario";
                    break;
                case 5:
                    preguntasNivel = BancoPreguntasNivel5.ObtenerPreguntas();
                    lblTituloNivel.Text = "NIVEL 5 - Estados Financieros";
                    break;
            }
        }

        // Método para mostrar la pregunta actual en la pantalla
        private void MostrarPreguntaActual()
        {
            // Actualizamos etiquetas de progreso y puntuación
            lblProgreso.Text = $"Pregunta {indicePreguntaActual + 1} de {preguntasNivel.Count}";
            lblPuntuacion.Text = $"Puntos totales: {puntuacionTotal}";

            // Obtenemos la pregunta actual de la lista
            Pregunta preguntaActual = preguntasNivel[indicePreguntaActual];
            
            // Mostramos el enunciado
            lblEnunciado.Text = preguntaActual.Enunciado;

            // Ocultamos todos los botones primero (por si la pregunta tiene menos de 4 opciones)
            btnOpcion1.Visible = false;
            btnOpcion2.Visible = false;
            btnOpcion3.Visible = false;
            btnOpcion4.Visible = false;

            // Mostramos y asignamos el texto solo a los botones que tengan una opción disponible
            if (preguntaActual.Opciones.Length > 0)
            {
                btnOpcion1.Text = preguntaActual.Opciones[0];
                btnOpcion1.Visible = true;
            }
            if (preguntaActual.Opciones.Length > 1)
            {
                btnOpcion2.Text = preguntaActual.Opciones[1];
                btnOpcion2.Visible = true;
            }
            if (preguntaActual.Opciones.Length > 2)
            {
                btnOpcion3.Text = preguntaActual.Opciones[2];
                btnOpcion3.Visible = true;
            }
            if (preguntaActual.Opciones.Length > 3)
            {
                btnOpcion4.Text = preguntaActual.Opciones[3];
                btnOpcion4.Visible = true;
            }
        }

        // Evento que se dispara al hacer clic en CUALQUIER botón de opción
        private void btnOpcion_Click(object sender, EventArgs e)
        {
            Button botonPresionado = (Button)sender;
            int indiceSeleccionado = -1;

            // Determinamos qué botón fue presionado basándonos en su nombre
            if (botonPresionado.Name == "btnOpcion1") indiceSeleccionado = 0;
            if (botonPresionado.Name == "btnOpcion2") indiceSeleccionado = 1;
            if (botonPresionado.Name == "btnOpcion3") indiceSeleccionado = 2;
            if (botonPresionado.Name == "btnOpcion4") indiceSeleccionado = 3;

            VerificarRespuesta(indiceSeleccionado);
        }

        // Método para verificar si la respuesta elegida es la correcta
        private void VerificarRespuesta(int indiceSeleccionado)
        {
            Pregunta preguntaActual = preguntasNivel[indicePreguntaActual];
            
            if (indiceSeleccionado == preguntaActual.RespuestaCorrecta)
            {
                // Respuesta Correcta: suma 10 puntos
                puntuacionTotal += 10;
                puntuacionNivel += 10;
                correctasEnNivel++;
                
                MessageBox.Show(
                    "✓ ¡Correcto!\n\n" + preguntaActual.Explicacion, 
                    "Resultado", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information
                );
            }
            else
            {
                // Respuesta Incorrecta: 0 puntos
                string opcionCorrectaTexto = preguntaActual.Opciones[preguntaActual.RespuestaCorrecta];
                
                MessageBox.Show(
                    "✗ Incorrecto.\n\nLa respuesta era: " + opcionCorrectaTexto + "\n\n" + preguntaActual.Explicacion, 
                    "Resultado", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning
                );
            }

            AvanzarSiguientePregunta();
        }

        // Método para pasar a la siguiente pregunta o terminar el nivel
        private void AvanzarSiguientePregunta()
        {
            indicePreguntaActual++;

            if (indicePreguntaActual < preguntasNivel.Count)
            {
                // Si aún hay preguntas, mostramos la siguiente
                MostrarPreguntaActual();
            }
            else
            {
                // Si ya no hay preguntas, terminamos el nivel
                TerminarNivel();
            }
        }

        // Método que se ejecuta al terminar todas las preguntas del nivel
        private void TerminarNivel()
        {
            MessageBox.Show(
                $"¡Nivel {nivelActual} Completado!\n\n" +
                $"Respuestas correctas: {correctasEnNivel}/{preguntasNivel.Count}\n" +
                $"Puntos ganados en este nivel: {puntuacionNivel}\n" +
                $"Puntuación total acumulada: {puntuacionTotal}",
                "Fin del Nivel",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Verificamos si hay un siguiente nivel
            if (nivelActual < 5)
            {
                // Abrimos el siguiente nivel
                FormNivel siguienteNivel = new FormNivel(nivelActual + 1, puntuacionTotal);
                this.Hide();
                siguienteNivel.ShowDialog();
                this.Close(); // Cerramos este formulario para liberar memoria
            }
            else
            {
                // Si era el nivel 5, abrimos la pantalla de resultados finales
                FormResultado resultados = new FormResultado(puntuacionTotal);
                this.Hide();
                resultados.ShowDialog();
                this.Close(); // Cerramos y regresaremos al Menú Principal
            }
        }
    }
}
