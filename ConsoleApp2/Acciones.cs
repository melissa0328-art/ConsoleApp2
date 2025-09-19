using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Acciones
    {
        private Ropa[] arregloRopa;

        // Método para agregar prendas
        public void AgregarPrenda()
        {
            Console.WriteLine("¿Cuántas prendas vas a agregar?");
            int numropa = Convert.ToInt32(Console.ReadLine());
            arregloRopa = new Ropa[numropa];

            for (int i = 0; i < arregloRopa.Length; i++)
            {
                Console.WriteLine("Nombre:");
                string nombre = Console.ReadLine();

                Console.WriteLine("Talla:");
                string talla = Console.ReadLine();

                Console.WriteLine("Color:");
                string color = Console.ReadLine();

                Console.WriteLine("Marca:");
                string marca = Console.ReadLine();

                Console.WriteLine("Precio:");
                double precio = Convert.ToDouble(Console.ReadLine());

                arregloRopa[i] = new Ropa(nombre, talla, color, marca, precio);
            }
        }

        // Método para mostrar las prendas
        public void Mostrar()
        {
            if (arregloRopa == null || arregloRopa.Length == 0)
            {
                Console.WriteLine("No hay prendas registradas.");
                return;
            }

            Console.WriteLine("----- Lista de prendas -----");
            for (int i = 0; i < arregloRopa.Length; i++)
            {
                var prenda = arregloRopa[i];
                Console.WriteLine($"ID: {i}");
                Console.WriteLine($"Nombre: {prenda.Nombre}");
                Console.WriteLine($"Talla: {prenda.Talla}");
                Console.WriteLine($"Color: {prenda.Color}");
                Console.WriteLine($"Marca: {prenda.Marca}");
                Console.WriteLine($"Precio: {prenda.Precio}");
                Console.WriteLine("----------------------------");
            }
        }

        // Método para modificar una prenda por ID
        public void Modificar()
        {
            Console.WriteLine("Ingresa el ID de la prenda que deseas modificar:");
            int id = Convert.ToInt32(Console.ReadLine());

            if (arregloRopa == null || id < 0 || id >= arregloRopa.Length)
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            Console.WriteLine("Nuevo nombre:");
            string nombre = Console.ReadLine();

            Console.WriteLine("Nueva talla:");
            string talla = Console.ReadLine();

            Console.WriteLine("Nuevo color:");
            string color = Console.ReadLine();

            Console.WriteLine("Nueva marca:");
            string marca = Console.ReadLine();

            Console.WriteLine("Nuevo precio:");
            double precio = Convert.ToDouble(Console.ReadLine());

            arregloRopa[id] = new Ropa(nombre, talla, color, marca);
            Console.WriteLine("Prenda modificada correctamente.");
        }

        // Método para eliminar una prenda por ID
        public void Eliminar()
        {
            Console.WriteLine("Ingresa el ID de la prenda que deseas eliminar:");
            int id = Convert.ToInt32(Console.ReadLine());

            if (arregloRopa == null || id < 0 || id >= arregloRopa.Length)
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            // Crear un nuevo arreglo con una prenda menos
            Ropa[] nuevoArreglo = new Ropa[arregloRopa.Length - 1];
            int j = 0;
            for (int i = 0; i < arregloRopa.Length; i++)
            {
                if (i != id)
                {
                    nuevoArreglo[j] = arregloRopa[i];
                    j++;
                }
            }
            arregloRopa = nuevoArreglo;

            Console.WriteLine("Prenda eliminada correctamente.");
        }

        // Método para exportar (ejemplo simple: mostrar en consola, se puede mejorar a archivo Excel o txt)
        public void Exportar()
        {
            Console.WriteLine("Exportando prendas...");
            Mostrar();
            Console.WriteLine("Exportación simulada (puedes implementar guardado en archivo).");
        }

        public void Salir()
        {
            Console.WriteLine("Saliendo del programa...");
            Environment.Exit(0);
        }
    }
}




