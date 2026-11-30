using System;

namespace Programa8_RadixSortVentas
{
    public class GeneradorVentas
    {
        private readonly string[] _catalogoProductos =
        {
            "Laptop Empresarial",
            "Monitor 27 Pulgadas",
            "Teclado Mecánico",
            "Mouse Inalámbrico",
            "Silla Ergonómica",
            "Disco SSD 1TB",
            "Audífonos Bluetooth",
            "Impresora Láser",
            "Webcam Full HD",
            "Docking Station USB-C"
        };

        // Genera un arreglo de registros de venta con folios numéricos no negativos
        public RegistroVenta[] GenerarRegistros(int cantidad)
        {
            Random random = new Random();
            RegistroVenta[] ventas = new RegistroVenta[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                // Genera folios numéricos de hasta 5 dígitos (0 a 99999)
                int folioAleatorio = random.Next(100, 99999);

                // Asocia una descripción del catálogo y un monto aleatorio
                string descripcion = _catalogoProductos[random.Next(_catalogoProductos.Length)];
                decimal monto = Math.Round((decimal)(random.NextDouble() * 14500 + 250), 2);

                ventas[i] = new RegistroVenta(folioAleatorio, descripcion, monto);
            }

            return ventas;
        }

        // Muestra todos los registros en formato tabular para verificar la asociación
        public void MostrarRegistros(string titulo, RegistroVenta[] registros)
        {
            Console.WriteLine($"\n=== {titulo} ===");
            Console.WriteLine(new string('-', 68));
            foreach (RegistroVenta registro in registros)
            {
                Console.WriteLine(registro.ToString());
            }
            Console.WriteLine(new string('-', 68));
        }
    }
}
