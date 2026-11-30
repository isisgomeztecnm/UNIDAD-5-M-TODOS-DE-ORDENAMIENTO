using System;

namespace GestionCalificaciones
{
    class Program
    {
        static void Main(string[] args)
        {
            Estudiante[] estudiantes = null;
            OrdenadorBurbuja ordenador = new OrdenadorBurbuja();
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=================================================");
                Console.WriteLine("  ORDENAMIENTO Y ESTADÍSTICAS DE CALIFICACIONES  ");
                Console.WriteLine("=================================================");
                Console.WriteLine("1. Capturar estudiantes y calificaciones manualmente");
                Console.WriteLine("2. Generar conjunto de calificaciones aleatorias");
                Console.WriteLine("3. Ordenar de menor a mayor (Ascendente)");
                Console.WriteLine("4. Ordenar de mayor a menor (Descendente)");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        estudiantes = CapturarManualmente();
                        Pausar();
                        break;

                    case "2":
                        estudiantes = GenerarAleatorios();
                        Pausar();
                        break;

                    case "3":
                        EjecutarOrdenamiento(estudiantes, ordenador, ascendente: true);
                        Pausar();
                        break;

                    case "4":
                        EjecutarOrdenamiento(estudiantes, ordenador, ascendente: false);
                        Pausar();
                        break;

                    case "5":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                        Pausar();
                        break;
                }
            }
        }

        static Estudiante[] CapturarManualmente()
        {
            int cantidad = LeerEnteroPositivo("\n¿Cuántos estudiantes desea registrar?: ");
            Estudiante[] lista = new Estudiante[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nEstudiante #{i + 1}");
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    nombre = $"Estudiante {i + 1}";
                }

                double calificacion = LeerCalificacion("Calificación (0 - 100): ");
                lista[i] = new Estudiante(nombre, calificacion);
            }

            Console.WriteLine("\nDatos capturados correctamente.");
            return lista;
        }

        static Estudiante[] GenerarAleatorios()
        {
            int cantidad = LeerEnteroPositivo("\n¿Cuántos estudiantes desea generar?: ");
            Estudiante[] lista = new Estudiante[cantidad];
            Random rnd = new Random();

            string[] nombresBase = {
                "Ana", "Luis", "Carlos", "Sofía", "Miguel",
                "Elena", "Jorge", "Lucía", "Pedro", "Valeria",
                "Diego", "Camila", "Mateo", "Paula", "Andrés"
            };

            for (int i = 0; i < cantidad; i++)
            {
                string nombre = $"{nombresBase[i % nombresBase.Length]} #{i + 1}";
                // Genera calificación aleatoria entre 50.0 y 100.0 con un decimal
                double calificacion = Math.Round(50 + (rnd.NextDouble() * 50), 1);
                lista[i] = new Estudiante(nombre, calificacion);
            }

            Console.WriteLine($"\nSe generaron {cantidad} registros aleatorios.");
            MostrarLista("LISTA GENERADA", lista);
            return lista;
        }

        static void EjecutarOrdenamiento(Estudiante[] estudiantes, OrdenadorBurbuja ordenador, bool ascendente)
        {
            if (estudiantes == null || estudiantes.Length == 0)
            {
                Console.WriteLine("\nPrimero debe capturar o generar los datos (Opción 1 o 2).");
                return;
            }

            string direccion = ascendente ? "MENOR A MAYOR (ASCENDENTE)" : "MAYOR A MENOR (DESCENDENTE)";
            Console.WriteLine($"\nEjecutando Bubble Sort: {direccion}...");

            MostrarLista("LISTA ORIGINAL", estudiantes);

            ResultadoOrdenamiento resultado = ordenador.Ordenar(estudiantes, ascendente);

            MostrarLista($"LISTA ORDENADA ({direccion})", resultado.ListaOrdenada);

            Console.WriteLine("\n--- MÉTRICAS DEL ALGORITMO BURBUJA ---");
            Console.WriteLine($"Comparaciones realizadas: {resultado.Comparaciones}");
            Console.WriteLine($"Intercambios realizados : {resultado.Intercambios}");

            ordenador.MostrarEstadisticas(resultado.ListaOrdenada);
        }

        static void MostrarLista(string titulo, Estudiante[] lista)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            for (int i = 0; i < lista.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}. {lista[i]}");
            }
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor > 0)
                    return valor;

                Console.WriteLine("Error: Ingrese un número entero mayor a 0.");
            }
        }

        static double LeerCalificacion(string mensaje)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                if (double.TryParse(Console.ReadLine(), out valor) && valor >= 0 && valor <= 100)
                    return valor;

                Console.WriteLine("Error: Ingrese una calificación válida entre 0 y 100.");
            }
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
