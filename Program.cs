using System;

namespace Programa8_RadixSortVentas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GeneradorVentas generador = new GeneradorVentas();
            OrdenadorRadixVentas ordenador = new OrdenadorRadixVentas();

            Console.WriteLine("====================================================================");
            Console.WriteLine("    ORDENAMIENTO DE REGISTROS DE VENTAS POR FOLIO        ");
            Console.WriteLine("====================================================================");

            int cantidad = LeerCantidadRegistros("\n¿Cuántos registros de venta deseas generar?: ");

            //  Generar folios numéricos asociados a descripción y monto
            RegistroVenta[] listaVentas = generador.GenerarRegistros(cantidad);

            //  Mostrar los registros desordenados (estado inicial)
            generador.MostrarRegistros("REGISTROS DE VENTA ANTES DE ORDENAR", listaVentas);

            //  Ordenar los registros por Folio usando Radix Sort
            ordenador.OrdenarPorFolio(listaVentas);

            //  Mostrar los registros ordenados verificando que cada folio conservó sus datos
            generador.MostrarRegistros("REGISTROS DE VENTA ORDENADOS POR FOLIO (RADIX SORT)", listaVentas);

            Console.WriteLine("\nPresiona cualquier tecla para finalizar...");
            Console.ReadKey();
        }

        static int LeerCantidadRegistros(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor > 0)
                {
                    return valor;
                }
                Console.WriteLine("Error: Ingresa una cantidad entera mayor a 0.");
            }
        }
    }
}