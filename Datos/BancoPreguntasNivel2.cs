// Archivo: BancoPreguntasNivel2.cs
// Propósito: Preguntas para el Nivel 2 (Clasificación de Cuentas).
// Fecha: 15/05/2026

using System.Collections.Generic;
using QuizContabilidad.Modelos;

namespace QuizContabilidad.Datos
{
    public static class BancoPreguntasNivel2
    {
        public static List<Pregunta> ObtenerPreguntas()
        {
            List<Pregunta> preguntas = new List<Pregunta>();

            preguntas.Add(new Pregunta(
                "¿El mobiliario es un activo fijo? (Verdadero o Falso)",
                new string[] { "Verdadero", "Falso" },
                0,
                "Verdadero. El mobiliario es un activo fijo (no circulante) porque se compra para usarse, no para venderse."
            ));

            preguntas.Add(new Pregunta(
                "¿Cómo se clasifica la cuenta 'Bancos'?",
                new string[] { "Activo Circulante", "Activo Fijo", "Pasivo a Corto Plazo", "Capital Contable" },
                0,
                "Bancos es Activo Circulante por su alta disponibilidad (liquidez inmediata)."
            ));

            preguntas.Add(new Pregunta(
                "Un préstamo bancario a pagar en 3 años se clasifica como:",
                new string[] { "Pasivo a Corto Plazo", "Pasivo a Largo Plazo", "Activo Fijo", "Capital" },
                1,
                "Al ser a más de 1 año, es Pasivo a Largo Plazo (no circulante)."
            ));

            preguntas.Add(new Pregunta(
                "¿La cuenta 'Mercancías' o 'Inventario' es un activo circulante? (Verdadero o Falso)",
                new string[] { "Verdadero", "Falso" },
                0,
                "Verdadero. El inventario está en constante rotación y se espera convertir en efectivo en menos de un año."
            ));

            preguntas.Add(new Pregunta(
                "¿Qué clasificación tiene 'Acreedores Diversos'?",
                new string[] { "Pasivo a Largo Plazo", "Activo Circulante", "Pasivo a Corto Plazo", "Gasto" },
                2,
                "Es Pasivo a Corto Plazo. Son deudas menores a 1 año por conceptos distintos a mercancías."
            ));

            return preguntas;
        }
    }
}
