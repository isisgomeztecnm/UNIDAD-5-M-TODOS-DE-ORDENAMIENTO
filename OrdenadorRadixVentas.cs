using System;
using System.Collections.Generic;

namespace Programa8_RadixSortVentas
{
    public class OrdenadorRadixVentas
    {
        // Ordena un arreglo de objetos RegistroVenta basándose en su propiedad Folio
        public void OrdenarPorFolio(RegistroVenta[] registros)
        {
            if (registros == null || registros.Length <= 1)
                return;

            
            int folioMaximo = ObtenerFolioMaximo(registros);

           
            for (int exp = 1; folioMaximo / exp > 0; exp *= 10)
            {
                DistribuirYRecolectar(registros, exp);
            }
        }

        private void DistribuirYRecolectar(RegistroVenta[] registros, int exp)
        {
            
            Queue<RegistroVenta>[] cubetas = new Queue<RegistroVenta>[10];
            for (int i = 0; i < 10; i++)
            {
                cubetas[i] = new Queue<RegistroVenta>();
            }

            
            // Se extrae el dígito actual del Folio y se coloca todo el registro en su cubeta correspondiente
            for (int i = 0; i < registros.Length; i++)
            {
                int digito = (registros[i].Folio / exp) % 10;
                cubetas[digito].Enqueue(registros[i]);
            }

            
            int indice = 0;
            for (int d = 0; d < 10; d++)
            {
                while (cubetas[d].Count > 0)
                {
                    registros[indice] = cubetas[d].Dequeue();
                    indice++;
                }
            }
        }

        private int ObtenerFolioMaximo(RegistroVenta[] registros)
        {
            int max = registros[0].Folio;
            for (int i = 1; i < registros.Length; i++)
            {
                if (registros[i].Folio > max)
                {
                    max = registros[i].Folio;
                }
            }
            return max;
        }
    }
}