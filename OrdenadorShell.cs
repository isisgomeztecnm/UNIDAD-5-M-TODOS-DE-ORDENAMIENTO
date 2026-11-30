using System;

namespace OrdenamientoTiempos
{
    public class OrdenadorShell
    {
        public ResultadoOrdenamiento Ordenar(double[] arregloOriginal)
        {
            // Se clona el arreglo para conservar intacta la lista original
            double[] arr = (double[])arregloOriginal.Clone();
            int n = arr.Length;
            int comparaciones = 0;
            int movimientos = 0;

            // Secuencia de intervalos (gap) decreciente: n/2, n/4, ..., 1
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    double temp = arr[i];
                    movimientos++; // Se extrae el elemento hacia la variable temporal

                    int j = i;
                    while (j >= gap)
                    {
                        comparaciones++; // Se evalúa si el elemento anterior es mayor
                        if (arr[j - gap] > temp)
                        {
                            arr[j] = arr[j - gap];
                            movimientos++; // Desplazamiento dentro del arreglo
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    arr[j] = temp;
                    movimientos++; // Inserción final en su posición correspondiente
                }
            }

            return new ResultadoOrdenamiento(arr, comparaciones, movimientos);
        }
    }
}
