// Archivo: BancoPreguntasNivel5.cs
// Propósito: Preguntas para el Nivel 5 (Estados Financieros).
// Fecha: 15/05/2026

using System.Collections.Generic;
using QuizContabilidad.Modelos;

namespace QuizContabilidad.Datos
{
    public static class BancoPreguntasNivel5
    {
        public static List<Pregunta> ObtenerPreguntas()
        {
            List<Pregunta> preguntas = new List<Pregunta>();

            preguntas.Add(new Pregunta(
                "Si los ingresos son $50,000 y los gastos $30,000, la utilidad neta es:",
                new string[] { "$80,000", "$20,000", "$50,000", "$30,000" },
                1,
                "Utilidad = Ingresos - Gastos. $50,000 - $30,000 = $20,000."
            ));

            preguntas.Add(new Pregunta(
                "¿Qué refleja el Estado de Resultados?",
                new string[] { 
                    "Los bienes y deudas de la empresa", 
                    "El dinero en el banco", 
                    "Los ingresos, costos, gastos y la utilidad/pérdida", 
                    "Solo las deudas con proveedores" 
                },
                2,
                "El Estado de Resultados muestra el desempeño financiero en un periodo (ingresos menos gastos)."
            ));

            preguntas.Add(new Pregunta(
                "El Balance General (o Estado de Situación Financiera) se basa en la fórmula:",
                new string[] { 
                    "Activo = Pasivo + Capital", 
                    "Ingresos - Gastos = Utilidad", 
                    "Cargos = Abonos", 
                    "Activo = Pasivo - Capital" 
                },
                0,
                "La ecuación contable fundamental es Activo = Pasivo + Capital."
            ));

            preguntas.Add(new Pregunta(
                "¿Para qué sirve la Balanza de Comprobación?",
                new string[] { 
                    "Para saber cuánto venderemos mañana", 
                    "Para comprobar que la suma de cargos es igual a la suma de abonos", 
                    "Para calcular los impuestos", 
                    "Para registrar a los empleados" 
                },
                1,
                "Su objetivo es verificar que se haya cumplido la partida doble (cargos = abonos)."
            ));

            preguntas.Add(new Pregunta(
                "Si una empresa tiene Activos por $100,000 y Pasivos por $40,000, ¿Cuál es su Capital?",
                new string[] { "$140,000", "$40,000", "$60,000", "$100,000" },
                2,
                "Si Activo = Pasivo + Capital, entonces Capital = Activo - Pasivo. $100,000 - $40,000 = $60,000."
            ));

            return preguntas;
        }
    }
}
