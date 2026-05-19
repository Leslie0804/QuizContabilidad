// Archivo: BancoPreguntasNivel3.cs
// Propósito: Preguntas para el Nivel 3 (Cuentas T y Movimientos).
// Fecha: 15/05/2026

using System.Collections.Generic;
using QuizContabilidad.Modelos;

namespace QuizContabilidad.Datos
{
    public static class BancoPreguntasNivel3
    {
        public static List<Pregunta> ObtenerPreguntas()
        {
            List<Pregunta> preguntas = new List<Pregunta>();

            preguntas.Add(new Pregunta(
                "Al comprar mercancía en efectivo, la cuenta 'Caja' se:",
                new string[] { "Carga (Debe)", "Abona (Haber)" },
                1,
                "Se Abona (Haber). Como sale dinero de la empresa, el activo Caja disminuye por el Haber."
            ));

            preguntas.Add(new Pregunta(
                "Cuando un cliente nos paga su deuda, la cuenta 'Clientes' se:",
                new string[] { "Carga (Debe)", "Abona (Haber)" },
                1,
                "Se Abona (Haber). El derecho de cobro disminuye porque ya nos pagó."
            ));

            preguntas.Add(new Pregunta(
                "Si los socios aportan dinero al negocio, la cuenta 'Capital Social' se:",
                new string[] { "Carga (Debe)", "Abona (Haber)" },
                1,
                "Se Abona (Haber). Las cuentas de Capital aumentan mediante abonos."
            ));

            preguntas.Add(new Pregunta(
                "Al pagar los recibos de luz y agua, la cuenta de 'Gastos' se:",
                new string[] { "Carga (Debe)", "Abona (Haber)" },
                0,
                "Se Carga (Debe). Los gastos y costos siempre aumentan por el Debe (se cargan)."
            ));

            preguntas.Add(new Pregunta(
                "Para registrar un aumento en el dinero en el banco, la cuenta 'Bancos' se:",
                new string[] { "Carga (Debe)", "Abona (Haber)" },
                0,
                "Se Carga (Debe). Bancos es una cuenta de Activo, y los activos aumentan por el Debe."
            ));

            return preguntas;
        }
    }
}
