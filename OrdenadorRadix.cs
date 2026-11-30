using System;
using System.Collections.Generic;

namespace Programa7_RadixSort
{
    public class OrdenadorRadix
    {
        // Método principal que ejecuta Radix Sort
        public void Ordenar(int[] arreglo)
        {
            if (arreglo == null || arreglo.Length <= 1)
                return;

            //  Encontrar el número máximo para saber cuántos dígitos tiene el número más largo.
            // Esto determina cuántas pasadas hará el algoritmo (unidades, decenas, centenas, etc.).
            int maximo = ObtenerMaximo(arreglo);

            //  El variable 'exp' representa el valor posicional actual:
            
            for (int exp = 1; maximo / exp > 0; exp *= 10)
            {
                DistribuirYRecolectar(arreglo, exp);
            }
        }

        // Realiza una pasada de distribución y recolección según el dígito indicado por 'exp'
        private void DistribuirYRecolectar(int[] arreglo, int exp)
        {
           
            Queue<int>[] cubetas = new Queue<int>[10];
            for (int i = 0; i < 10; i++)
            {
                cubetas[i] = new Queue<int>();
            }

            
            for (int i = 0; i < arreglo.Length; i++)
            {
                int digito = (arreglo[i] / exp) % 10;
                cubetas[digito].Enqueue(arreglo[i]);
            }

            int indice = 0;
            for (int d = 0; d < 10; d++)
            {
                while (cubetas[d].Count > 0)
                {
                    arreglo[indice] = cubetas[d].Dequeue();
                    indice++;
                }
            }
        }

        // Busca el elemento mayor dentro del arreglo
        private int ObtenerMaximo(int[] arreglo)
        {
            int max = arreglo[0];
            for (int i = 1; i < arreglo.Length; i++)
            {
                if (arreglo[i] > max)
                {
                    max = arreglo[i];
                }
            }
            return max;
        }
    }
}
