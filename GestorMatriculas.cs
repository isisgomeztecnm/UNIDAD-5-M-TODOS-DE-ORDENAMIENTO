using System;

namespace OrganizacionMatriculas
{
    public class GestorMatriculas
    {
        private readonly Random _random = new Random();

        // Captura al menos 15 matrículas numéricas enteras desde consola
        public int[] CapturarMatriculas(int cantidad)
        {
            int[] matriculas = new int[cantidad];
            Console.WriteLine($"\nIngrese las {cantidad} matrículas numéricas (números enteros positivos):");

            for (int i = 0; i < cantidad; i++)
            {
                while (true)
                {
                    Console.Write($"  Matrícula #{i + 1:D2}: ");
                    if (int.TryParse(Console.ReadLine(), out int matricula) && matricula > 0)
                    {
                        matriculas[i] = matricula;
                        break;
                    }
                    Console.WriteLine("  [Error] Ingrese un número de matrícula entero y positivo válido.");
                }
            }

            return matriculas;
        }

        // Opción auxiliar para generar matrículas de prueba de 6 a 8 dígitos
        public int[] GenerarMatriculasPrueba(int cantidad)
        {
            int[] matriculas = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                matriculas[i] = _random.Next(100000, 9999999);
            }
            return matriculas;
        }

        public void MostrarMatriculas(string titulo, int[] matriculas)
        {
            Console.WriteLine($"\n{titulo}");
            Console.WriteLine("------------------------------------------------------------");
            for (int i = 0; i < matriculas.Length; i++)
            {
                Console.Write($"{matriculas[i],10}");
                // Salto de línea cada 5 elementos para una lectura limpia
                if ((i + 1) % 5 == 0 || i == matriculas.Length - 1)
                    Console.WriteLine();
            }
            Console.WriteLine("------------------------------------------------------------");
        }
    }
}
