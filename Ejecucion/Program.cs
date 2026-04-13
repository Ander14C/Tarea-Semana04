using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 0;
            ListaDoble ld= new ListaDoble();

            do
            {
                Console.Clear();
                Console.WriteLine("1. Insertar elemento");
                Console.WriteLine("2. Mostrar Primero - Ultimo");
                Console.WriteLine("3. Mostrar Ultimo - Primero");
                Console.WriteLine("4. Buscar elemento");
                Console.WriteLine("5. Eliminar elemento ");
                Console.WriteLine("6. Navegar ");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opcion: ");
                op=int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Chau");
                        break;
                    case 1:
                        int n;
                        Console.Write("Ingrese un numero: ");
                        n=int.Parse(Console.ReadLine());

                        ld.Insertar(n);
                        break;
                    case 2:
                        ld.Mostrar_PU();
                        break;
                    case 3:
                        ld.Mostrar_UP();
                        break;
                    case 4:
                        int b;
                        Console.WriteLine("Ingresa numero a buscar");
                        b=int.Parse(Console.ReadLine());

                        ld.Buscar(b);
                        break;
                    case 5:
                        int c;
                        Console.WriteLine("Ingresa numero a eliminar");
                        c = int.Parse(Console.ReadLine());

                        ld.Eliminar(c);
                        break;
                    case 6:
                        ld.Navegar();
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }

                Console.ReadKey();
            } while (op!=0);
        }
    }
}
