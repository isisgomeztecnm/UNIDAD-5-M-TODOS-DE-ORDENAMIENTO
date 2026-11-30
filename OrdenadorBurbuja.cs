using System;

namespace GestionCalificaciones
{
    public class ResultadoOrdenamiento
    {
        public Estudiante[] ListaOrdenada { get; set; }
        public int Comparaciones { get; set; }
        public int Intercambios { get; set; }
    }

    public class OrdenadorBurbuja
    {
       
        /// Ordena un arreglo de estudiantes mediante el algoritmo Burbuja.
      
        
        public ResultadoOrdenamiento Ordenar(Estudiante[] original, bool ascendente)
        {
            int n = original.Length;
            // Se crea una copia para conservar intacta la lista original
            Estudiante[] copia = new Estudiante[n];
            for (int i = 0; i < n; i++)
            {
                copia[i] = new Estudiante(original[i].Nombre, original[i].Calificacion);
            }

            int comparaciones = 0;
            int intercambios = 0;

            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                for (int j = 0; j < n - 1 - i; j++)
                {
                    comparaciones++;

                    bool condicion = ascendente
                        ? copia[j].Calificacion > copia[j + 1].Calificacion
                        : copia[j].Calificacion < copia[j + 1].Calificacion;

                    if (condicion)
                    {
                        // Intercambio manual (Swap)
                        Estudiante temp = copia[j];
                        copia[j] = copia[j + 1];
                        copia[j + 1] = temp;

                        intercambios++;
                        huboIntercambio = true;
                    }
                }

                // si no hubo intercambios en la pasada, ya está ordenado
                if (!huboIntercambio)
                {
                    break;
                }
            }

            return new ResultadoOrdenamiento
            {
                ListaOrdenada = copia,
                Comparaciones = comparaciones,
                Intercambios = intercambios
            };
        }

        
        /// Calcula el promedio, la calificación máxima y la mínima manualmente.
       
        public void MostrarEstadisticas(Estudiante[] estudiantes)
        {
            if (estudiantes == null || estudiantes.Length == 0) return;

            double suma = 0;
            double max = estudiantes[0].Calificacion;
            double min = estudiantes[0].Calificacion;
            string nombreMax = estudiantes[0].Nombre;
            string nombreMin = estudiantes[0].Nombre;

            for (int i = 0; i < estudiantes.Length; i++)
            {
                double cal = estudiantes[i].Calificacion;
                suma += cal;

                if (cal > max)
                {
                    max = cal;
                    nombreMax = estudiantes[i].Nombre;
                }

                if (cal < min)
                {
                    min = cal;
                    nombreMin = estudiantes[i].Nombre;
                }
            }

            double promedio = suma / estudiantes.Length;

            Console.WriteLine("\n--- ESTADÍSTICAS DEL GRUPO ---");
            Console.WriteLine($"Total de estudiantes : {estudiantes.Length}");
            Console.WriteLine($"Promedio general     : {promedio:F2}");
            Console.WriteLine($"Calificación más alta: {max:F2} ({nombreMax})");
            Console.WriteLine($"Calificación más baja: {min:F2} ({nombreMin})");
        }
    }
}
