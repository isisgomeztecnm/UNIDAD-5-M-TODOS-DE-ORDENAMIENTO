using System;

namespace InventarioBurbuja
{
    class Program
    {
        static void Main(string[] args)
        {
            GestorInventario gestor = new GestorInventario();
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=================================================");
                Console.WriteLine("      ORDENAMIENTO DE INVENTARIO POR PRECIO      ");
                Console.WriteLine("=================================================");
                Console.WriteLine("1. Cargar inventario simulado (12 productos)");
                Console.WriteLine("2. Capturar productos manualmente (mínimo 10)");
                Console.WriteLine("3. Ordenar inventario por precio (Menor a Mayor)");
                Console.WriteLine("4. Consultar producto más barato y más caro");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        gestor.CargarProductos(GenerarInventarioSimulado());
                        gestor.MostrarInventario("INVENTARIO INICIAL (DESORDENADO)");
                        Pausar();
                        break;

                    case "2":
                        gestor.CargarProductos(CapturarInventarioManual());
                        gestor.MostrarInventario("INVENTARIO CAPTURADO (DESORDENADO)");
                        Pausar();
                        break;

                    case "3":
                        if (!gestor.TieneDatos)
                        {
                            Console.WriteLine("\nPrimero debe cargar o capturar el inventario (Opción 1 o 2).");
                        }
                        else
                        {
                            gestor.OrdenarPorPrecioAscendente();
                            gestor.MostrarInventario("INVENTARIO ORDENADO ASCENDENTEMENTE");
                        }
                        Pausar();
                        break;

                    case "4":
                        MostrarExtremos(gestor);
                        Pausar();
                        break;

                    case "5":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida.");
                        Pausar();
                        break;
                }
            }
        }

        static Producto[] GenerarInventarioSimulado()
        {
            return new Producto[]
            {
                new Producto("Monitor 24\" Full HD", 3450.00m),
                new Producto("Cable HDMI 2m", 145.50m),
                new Producto("Teclado Mecánico RGB", 1280.00m),
                new Producto("Mouse Inalámbrico", 320.00m),
                new Producto("Laptop Empresarial 15\"", 18500.00m),
                new Producto("Memoria USB 64GB", 189.00m),
                new Producto("Disco Duro Externo 1TB", 1150.00m),
                new Producto("Audífonos Diadema", 640.00m),
                new Producto("Alfombrilla XL", 210.00m),
                new Producto("Webcam 1080p", 890.00m),
                new Producto("Hub USB-C 7 en 1", 530.00m),
                new Producto("Silla Ergonómica", 4200.00m)
            };
        }

        static Producto[] CapturarInventarioManual()
        {
            int cantidad = LeerCantidadMinima("\n¿Cuántos productos registrará? (Mínimo 10): ", 10);
            Producto[] lista = new Producto[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nProducto #{i + 1}");
                string nombre;
                do
                {
                    Console.Write("Nombre: ");
                    nombre = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(nombre));

                decimal precio = LeerPrecio("Precio: $");
                lista[i] = new Producto(nombre.Trim(), precio);
            }

            return lista;
        }

        static void MostrarExtremos(GestorInventario gestor)
        {
            if (!gestor.TieneDatos)
            {
                Console.WriteLine("\nPrimero debe cargar o capturar el inventario (Opción 1 o 2).");
                return;
            }

            if (!gestor.EstaOrdenado)
            {
                Console.WriteLine("\nEl inventario aún no está ordenado. Ejecute primero la Opción 3.");
                return;
            }

            Producto barato = gestor.ObtenerMasBarato();
            Producto caro = gestor.ObtenerMasCaro();

            Console.WriteLine("\n--- EXTREMOS DEL INVENTARIO ---");
            Console.WriteLine($"Producto más barato : {barato.Nombre} (${barato.Precio:N2})");
            Console.WriteLine($"Producto más caro   : {caro.Nombre} (${caro.Precio:N2})");
        }

        static int LeerCantidadMinima(string mensaje, int minimo)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= minimo)
                    return valor;

                Console.WriteLine($"Error: Debe registrar al menos {minimo} productos.");
            }
        }

        static decimal LeerPrecio(string mensaje)
        {
            decimal precio;
            while (true)
            {
                Console.Write(mensaje);
                if (decimal.TryParse(Console.ReadLine(), out precio) && precio > 0)
                    return precio;

                Console.WriteLine("Error: Ingrese un precio válido mayor a 0.");
            }
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}