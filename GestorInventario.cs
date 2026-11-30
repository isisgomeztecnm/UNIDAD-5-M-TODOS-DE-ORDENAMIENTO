using System;

namespace InventarioBurbuja
{
    public class GestorInventario
    {
        private Producto[] _productos;
        private bool _estaOrdenado;

        public bool TieneDatos => _productos != null && _productos.Length > 0;
        public bool EstaOrdenado => _estaOrdenado;

        public void CargarProductos(Producto[] productos)
        {
            _productos = productos;
            _estaOrdenado = false;
        }

      
        /// Ordena los productos ascendentemente por precio usando Bubble Sort.
        /// Intercambia el objeto Producto completo para conservar la relación nombre-precio.
        
        public void OrdenarPorPrecioAscendente()
        {
            if (!TieneDatos) return;

            int n = _productos.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (_productos[j].Precio > _productos[j + 1].Precio)
                    {
                        // Intercambio conjunto del registro completo (Nombre + Precio)
                        Producto temp = _productos[j];
                        _productos[j] = _productos[j + 1];
                        _productos[j + 1] = temp;

                        huboIntercambio = true;
                    }
                }

                if (!huboIntercambio)
                {
                    break;
                }
            }

            _estaOrdenado = true;
        }

        public void MostrarInventario(string titulo)
        {
            if (!TieneDatos)
            {
                Console.WriteLine("\nEl inventario está vacío.");
                return;
            }

            Console.WriteLine($"\n--- {titulo} ---");
            Console.WriteLine($"{"#",-3} {"PRODUCTO",-28} | {"PRECIO",11}");
            Console.WriteLine(new string('-', 47));

            for (int i = 0; i < _productos.Length; i++)
            {
                Console.WriteLine($"{i + 1,-3} {_productos[i]}");
            }
        }

    
        /// Devuelve el producto más barato 
       
        public Producto ObtenerMasBarato()
        {
            if (!TieneDatos || !_estaOrdenado) return null;
            return _productos[0];
        }

        
        /// Devuelve el producto más caro 
      
        public Producto ObtenerMasCaro()
        {
            if (!TieneDatos || !_estaOrdenado) return null;
            return _productos[_productos.Length - 1];
        }
    }
}