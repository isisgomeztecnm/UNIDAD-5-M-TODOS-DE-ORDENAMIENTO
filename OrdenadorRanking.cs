using System.Collections.Generic;

namespace RankingDeportivo
{
    public class OrdenadorRanking
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }

      
        // Inicializa  métricas y ordena la lista de participantes de mayor a menor puntaje.
        
        public void OrdenarDescendente(List<Participante> participantes)
        {
            Comparaciones = 0;
            Intercambios = 0;

            if (participantes == null || participantes.Count <= 1)
                return;

            QuicksortRecursivo(participantes, 0, participantes.Count - 1);
        }

        private void QuicksortRecursivo(List<Participante> lista, int inicio, int fin)
        {
            if (inicio < fin)
            {
                int indicePivote = Particionar(lista, inicio, fin);

                QuicksortRecursivo(lista, inicio, indicePivote - 1);
                QuicksortRecursivo(lista, indicePivote + 1, fin);
            }
        }

       
        // Particiona colocando los puntajes MAYORES O IGUALES al pivote a la izquierda
        // y los menores a la derecha.
       
        private int Particionar(List<Participante> lista, int inicio, int fin)
        {
            int puntajePivote = lista[fin].Puntaje;
            int i = inicio - 1;

            for (int j = inicio; j < fin; j++)
            {
                Comparaciones++;
                // Condición invertida (>=) para lograr el orden de mayor a menor
                if (lista[j].Puntaje >= puntajePivote)
                {
                    i++;
                    Intercambiar(lista, i, j);
                }
            }

            Intercambiar(lista, i + 1, fin);
            return i + 1;
        }

        private void Intercambiar(List<Participante> lista, int indiceA, int indiceB)
        {
            // Evita contar o ejecutar un movimiento si el elemento ya está en su lugar
            if (indiceA == indiceB)
                return;

            Participante temporal = lista[indiceA];
            lista[indiceA] = lista[indiceB];
            lista[indiceB] = temporal;
            Intercambios++;
        }
    }
}
