using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaDoble
    {
        public Nodo primero = null;
        public Nodo ultimo = null;

        public void Insertar(int d)
        {
            //1. CREAR EL NODO
            Nodo nuevo= new Nodo();
            nuevo.dato= d;

            //2. INSERTAR
            if (primero==null)
            {
                //vacia
                primero = nuevo;
                ultimo = nuevo;
            } else
            {
                //no esta vacia
                ultimo.sig = nuevo;
                nuevo.ant = ultimo;
                ultimo= nuevo;
            }
        }
        public void Navegar()
        {
            Nodo temp = primero;
            while (true)
            {
                char c;
                Console.WriteLine("Ingrese una (s) siguiente - (a) anterior: ");
                c = char.Parse(Console.ReadLine());

                if (c == 's')
                {
                    temp = temp.sig;
                }else if(c == 'a')
                {
                    temp = temp.ant;
                }else
                {
                    return;
                }
            }
        }
        public void Mostrar_PU()
        {
            Nodo temp = primero;

            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }
        public void Mostrar_UP()
        {
            Nodo temp = ultimo;

            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.ant;
            }
        }
        public void Buscar(int busqueda)
        {
            Nodo temp = primero;

            while (temp != null) 
            {
                if (temp.dato == busqueda)
                {
                    Console.WriteLine("Elemento encontrado");
                    return;
                }
                temp = temp.sig;
            }
            Console.WriteLine("Elemento no encontrado");
        }
        public void Eliminar(int busqueda)
        {
            Nodo temp = primero;

            while (temp != null)
            {
                if(temp.dato == busqueda)
                {
                    if (temp == primero)
                    {
                        primero = primero.sig;
                        primero.ant = null;
                    }
                    else if (temp ==ultimo)
                    {
                        ultimo = ultimo.ant;
                        ultimo.sig = null;
                    }else
                    {
                        temp.ant.sig = temp.sig; 
                        temp.sig.ant = temp.ant;
                    }
                    return;
                }
            }
            temp = temp.sig;
        }
    }
}