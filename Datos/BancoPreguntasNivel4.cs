// Archivo: BancoPreguntasNivel4.cs
// Propósito: Preguntas para el Nivel 4 (Asientos de Diario).
// Fecha: 15/05/2026

using System.Collections.Generic;
using QuizContabilidad.Modelos;

namespace QuizContabilidad.Datos
{
    public static class BancoPreguntasNivel4
    {
        public static List<Pregunta> ObtenerPreguntas()
        {
            List<Pregunta> preguntas = new List<Pregunta>();

            preguntas.Add(new Pregunta(
                "La empresa paga la renta con cheque. ¿Cuál es el asiento correcto?",
                new string[] { 
                    "Cargo: Caja / Abono: Gastos", 
                    "Cargo: Gastos de renta / Abono: Bancos", 
                    "Cargo: Bancos / Abono: Capital",
                    "Cargo: Proveedores / Abono: Bancos"
                },
                1,
                "Se carga al Gasto (aumenta el gasto) y se abona a Bancos (disminuye el activo por el cheque)."
            ));

            preguntas.Add(new Pregunta(
                "Se compra mercancía a crédito. El asiento es:",
                new string[] { 
                    "Cargo: Mercancías / Abono: Proveedores", 
                    "Cargo: Proveedores / Abono: Mercancías", 
                    "Cargo: Mercancías / Abono: Bancos",
                    "Cargo: Clientes / Abono: Ventas"
                },
                0,
                "Entra la mercancía (Cargo a Activo) y se crea la deuda por compra a crédito (Abono a Proveedores)."
            ));

            preguntas.Add(new Pregunta(
                "Vendemos mercancía al contado riguroso en efectivo. El asiento es:",
                new string[] { 
                    "Cargo: Ventas / Abono: Caja", 
                    "Cargo: Clientes / Abono: Ventas", 
                    "Cargo: Caja / Abono: Ventas",
                    "Cargo: Bancos / Abono: Mercancías"
                },
                2,
                "Ingresa dinero a la empresa (Cargo a Caja) y se registra el ingreso (Abono a Ventas)."
            ));

            preguntas.Add(new Pregunta(
                "Pagamos a un proveedor en efectivo una deuda pendiente. El asiento es:",
                new string[] { 
                    "Cargo: Bancos / Abono: Proveedores", 
                    "Cargo: Proveedores / Abono: Caja", 
                    "Cargo: Caja / Abono: Proveedores",
                    "Cargo: Gastos / Abono: Caja"
                },
                1,
                "Disminuye la deuda (Cargo a Proveedores) y disminuye el dinero físico (Abono a Caja)."
            ));

            preguntas.Add(new Pregunta(
                "Se deposita efectivo de la caja en nuestra cuenta bancaria. El asiento es:",
                new string[] { 
                    "Cargo: Caja / Abono: Bancos", 
                    "Cargo: Bancos / Abono: Ventas", 
                    "Cargo: Gastos / Abono: Caja",
                    "Cargo: Bancos / Abono: Caja"
                },
                3,
                "Aumenta el dinero en el banco (Cargo a Bancos) y disminuye el dinero en efectivo (Abono a Caja)."
            ));

            return preguntas;
        }
    }
}
