using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Ropa
    {
        public Ropa(string nombre, string talla, string color, string marca)
        {
            Nombre = nombre;
            Talla = talla;
            Color = color;
            Marca = marca;
        }

        public Ropa(string nombre, string talla, string color, string marca, int precio)
        {
            Nombre = nombre;
            Talla = talla;
            Color = color;
            Marca = marca;
            Precio = precio;
          
        }

        public string Nombre { get; }
        public string Talla { get; }
        public string Color { get; }
        public string Marca { get; }
        public int Precio { get; }
    }
}
