// Archivo: BancoPreguntasNivel1.cs
// Propósito: Proveer las preguntas para el Nivel 1 (Tipos de Cuentas).
// Fecha: 15/05/2026

using System.Collections.Generic;
using QuizContabilidad.Modelos;

namespace QuizContabilidad.Datos
{
    public static class BancoPreguntasNivel1
    {
        // Método que devuelve la lista de preguntas para este nivel
        public static List<Pregunta> ObtenerPreguntas()
        {
            List<Pregunta> preguntas = new List<Pregunta>();

            preguntas.Add(new Pregunta(
                "¿A qué tipo de cuenta pertenece 'Caja'?",
                new string[] { "Pasivo", "Activo", "Capital", "Gasto" },
                1, // Índice 1 es "Activo"
                "Caja es un Activo porque representa dinero en efectivo que posee la empresa."
            ));

            preguntas.Add(new Pregunta(
                "¿Qué tipo de cuenta es 'Proveedores'?",
                new string[] { "Activo", "Gasto", "Pasivo", "Ingreso" },
                2, // Pasivo
                "Proveedores es un Pasivo porque representa una deuda u obligación de la empresa por compra de mercancías."
            ));

            preguntas.Add(new Pregunta(
                "El 'Capital Social' pertenece a las cuentas de:",
                new string[] { "Activo", "Pasivo", "Capital", "Resultados" },
                2, // Capital
                "El Capital Social es parte del Capital Contable, representa las aportaciones de los socios."
            ));

            preguntas.Add(new Pregunta(
                "Las 'Ventas' se clasifican como una cuenta de:",
                new string[] { "Ingreso", "Gasto", "Activo", "Pasivo" },
                0, // Ingreso
                "Las Ventas son el principal Ingreso de una empresa comercial por su actividad."
            ));

            preguntas.Add(new Pregunta(
                "¿A qué grupo pertenece la cuenta 'Sueldos y Salarios'?",
                new string[] { "Pasivo", "Capital", "Ingreso", "Gasto" },
                3, // Gasto
                "Los sueldos son un Gasto (o egreso) porque representan un consumo necesario para operar el negocio."
            ));

            return preguntas;
        }
    }
}
