using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            while (true)
            {
                {
                    switch (Menu())
                    {
                        case 1:
                            acciones.AgregarPrenda();
                            break;
                        case 2:
                            acciones.Mostrar();
                            break;
                        case 3:
                            acciones.Modificar();
                            break;
                        case 4:
                            acciones.Eliminar();
                            break;
                        case 5:
                            acciones.Exportar();
                            break;
                            case 6:
                            acciones.Salir();
                            break;

                        default:
                            break;
                    }
                }
            }
        }

        private static int Menu()
        {

            Console.WriteLine("-------------------------");
            Console.WriteLine("1(AgregarPrenda");
            Console.WriteLine("2(Mostrar");
            Console.WriteLine("3(Modificar");
            Console.WriteLine("4(Eliminar");
            Console.WriteLine("5(Exportar");
            Console.WriteLine("-------------------------");
            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}