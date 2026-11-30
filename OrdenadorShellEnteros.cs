using System;

namespace OrganizacionMatriculas
{
    public class OrdenadorShellEnteros
    {
        // Ordena de forma ascendente un arreglo de enteros usando ShellSort
        public int[] OrdenarAscendente(int[] arregloOriginal)
        {
            int[] arr = (int[])arregloOriginal.Clone();
            int n = arr.Length;

            // Secuencia de intervalos (gap) decreciente: n/2, n/4, ..., 1
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j = i;

                    // Desplaza elementos mayores hacia la derecha para orden ascendente
                    while (j >= gap && arr[j - gap] > temp)
                    {
                        arr[j] = arr[j - gap];
                        j -= gap;
                    }

                    arr[j] = temp;
                }
            }

            return arr;
        }
    }
}
