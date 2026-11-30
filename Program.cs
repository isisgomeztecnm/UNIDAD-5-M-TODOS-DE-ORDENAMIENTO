using System;

namespace OrganizacionMatriculas
{
    class Program
    {
        private const int MinimoMatriculas = 15;

        static void Main(string[] args)
        {
            Console.Title = "Programa 6 - Organización de números de matrícula (ShellSort)";
            GestorMatriculas gestor = new GestorMatriculas();
            OrdenadorShellEnteros ordenador = new OrdenadorShellEnteros();

            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== PROGRAMA 6: ORGANIZACIÓN DE NÚMEROS DE MATRÍCULA ===\n");

                int cantidad = LeerCantidadMatriculas(
                    $"¿Cuántas matrículas desea ingresar? (Mínimo {MinimoMatriculas}): ",
                    MinimoMatriculas);

                Console.WriteLine("\nSeleccione el modo de ingreso:");
                Console.WriteLine("  1. Capturar matrículas manualmente");
                Console.WriteLine("  2. Generar secuencia aleatoria de prueba");
                int opcion = LeerOpcion("Opción (1 o 2): ", 1, 2);

                int[] matriculasOriginales = (opcion == 1)
                    ? gestor.CapturarMatriculas(cantidad)
                    : gestor.GenerarMatriculasPrueba(cantidad);

                // Ordenamiento ascendente mediante ShellSort
                int[] matriculasOrdenadas = ordenador.OrdenarAscendente(matriculasOriginales);

                // Presentación de resultados
                gestor.MostrarMatriculas("Secuencia Original de Matrículas:", matriculasOriginales);
                gestor.MostrarMatriculas("Matrículas Ordenadas Ascendentemente (ShellSort):", matriculasOrdenadas);

                // Preguntar si desea repetir el proceso con otra secuencia
                continuar = PreguntarRepetir("\n¿Desea repetir el proceso con otra secuencia de matrículas? (S/N): ");
            }

            Console.WriteLine("\nPrograma finalizado. Presione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static int LeerCantidadMatriculas(string mensaje, int minimo)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int valor) && valor >= minimo)
                    return valor;

                Console.WriteLine($"  [Error] Debe ingresar un número entero mayor o igual a {minimo}.");
            }
        }

        static int LeerOpcion(string mensaje, int min, int max)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int opcion) && opcion >= min && opcion <= max)
                    return opcion;

                Console.WriteLine($"  [Error] Seleccione una opción entre {min} y {max}.");
            }
        }

        static bool PreguntarRepetir(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string respuesta = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();

                if (respuesta == "S" || respuesta == "SI" || respuesta == "SÍ")
                    return true;
                if (respuesta == "N" || respuesta == "NO")
                    return false;

                Console.WriteLine("  [Error] Responda únicamente con 'S' (Sí) o 'N' (No).");
            }
        }
    }
}
