using System;
using System.Collections.Generic;

namespace ClasificacionQuicksort
{
    public class OrdenadorQuicksort
    {
        // Propiedades de solo lectura externa para consultar las métricas
        public int Comparaciones { get; private set; }
        public int LlamadasRecursivas { get; private set; }

       
        /// Método público que inicializa los contadores y arranca el algoritmo.
        
        public void Ordenar(List<int> lista)
        {
            Comparaciones = 0;
            LlamadasRecursivas = 0;

            if (lista == null || lista.Count <= 1)
                return;

            QuicksortRecursivo(lista, 0, lista.Count - 1);
        }

        
        /// Aplica la estrategia Divide y Vencerás mediante llamadas recursivas.
        
        private void QuicksortRecursivo(List<int> lista, int inicio, int fin)
        {
            LlamadasRecursivas++;

            if (inicio < fin)
            {
                //  encontrar la posición final del pivote
                int indicePivote = Particionar(lista, inicio, fin);

                // ordenar recursivamente las sublistas izquierda y derecha
                QuicksortRecursivo(lista, inicio, indicePivote - 1);
                QuicksortRecursivo(lista, indicePivote + 1, fin);
            }
        }

        /// Reorganiza los elementos dejando los menores al pivote a la izquierda
        /// y los mayores a la derecha.
       
        private int Particionar(List<int> lista, int inicio, int fin)
        {
            // Se toma el último elemento como pivote
            int pivote = lista[fin];
            int i = inicio - 1;

            for (int j = inicio; j < fin; j++)
            {
                Comparaciones++;
                if (lista[j] <= pivote)
                {
                    i++;
                    Intercambiar(lista, i, j);
                }
            }

            // Colocar el pivote en su posición ordenada definitiva
            Intercambiar(lista, i + 1, fin);
            return i + 1;
        }

        private void Intercambiar(List<int> lista, int indiceA, int indiceB)
        {
            int temporal = lista[indiceA];
            lista[indiceA] = lista[indiceB];
            lista[indiceB] = temporal;
        }
    }
}