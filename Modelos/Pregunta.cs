// Archivo: Pregunta.cs
// Propósito: Definir la estructura de datos para una pregunta del quiz.
// Fecha: 15/05/2026

namespace QuizContabilidad.Modelos
{
    /// <summary>
    /// Clase que representa una pregunta del quiz.
    /// Contiene el enunciado, las opciones, cuál es correcta y la explicación.
    /// </summary>
    public class Pregunta
    {
        // Enunciado de la pregunta que se mostrará al usuario
        public string Enunciado { get; set; }
        
        // Arreglo con las opciones de respuesta (hasta 4)
        public string[] Opciones { get; set; }
        
        // Índice de la respuesta correcta en el arreglo de opciones (0 a 3)
        public int RespuestaCorrecta { get; set; }
        
        // Explicación de por qué la respuesta es correcta o incorrecta
        public string Explicacion { get; set; }

        // Constructor para inicializar una nueva pregunta fácilmente
        public Pregunta(string enunciado, string[] opciones, int respuestaCorrecta, string explicacion)
        {
            Enunciado = enunciado;
            Opciones = opciones;
            RespuestaCorrecta = respuestaCorrecta;
            Explicacion = explicacion;
        }
    }
}
