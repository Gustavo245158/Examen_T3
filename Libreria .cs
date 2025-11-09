
using System;


namespace examen_T3
{
    internal class Libreria
    {
        string[] libros = new string[0];
        string libro;
        double[] precio = new double[0];
        double prc = 0;
        string libroeliminado;
        
        public int libroduplicado(string libro)
        {
            return Array.IndexOf(libros, libro);
        }
        public void registrar()
        {
            while (true)
            {
                {
                    Console.WriteLine("Ingrese su libro:  ");
                    libro = Console.ReadLine().Trim();
                    if (string.IsNullOrEmpty(libro))
                    {
                        Console.WriteLine("El libro no puede ser nulo o vacio!!");
                        continue;
                    }
                    string duplicado = libro;
                    if (libroduplicado(libro) != -1)
                    {
                        Console.WriteLine("Los libros no se pueden repetir !!!!!!! ");continue;
                    }

                }
                 break;
            }
            do
            {
                Console.WriteLine("Ingrese el precio del libro (Máximo 1000): ");
                string p = (Console.ReadLine());

                if (double.TryParse(p, out prc))
                {
                    if (prc < 0)
                    {
                        Console.WriteLine("Ingrese un precio positivo !!");continue;
                    }
                    else if (prc > 1000)
                    {
                        Console.WriteLine("Ingrese un precio menor a 1000.\n");continue;
                    }
                    else
                    {
                        Console.WriteLine("Precio dentro del rango");
                    }break;


                }
                else
                {
                    Console.WriteLine(" Ingrese un número valido !!!!!!!");
                }return;

            } while (prc <= 1000 || prc > 0);

            int k = libros.Length + 1; 

            Array.Resize(ref libros, k);
            Array.Resize(ref precio, k);

            libros[libros.Length - 1] = libro;
            precio[precio.Length - 1] = prc;

            Console.WriteLine($" \n Libro {libro} con precio {prc} registrados correctamente..");
        }
    
        public void mostrar()
        {
            Console.WriteLine("--------Listado de libros---------");
            Console.WriteLine("posición  \t \t libro \t \t precio \n");
            for (int i = 0; i < libros.Length; i++)
            {
                Console.WriteLine( i  + " \t" + libros[i] + "\t" + precio[i]);
            } 
                                               
        }
        public void eliminar() 
        {
            Console.WriteLine(" \n Ingrese el libro a eliminar: ");
            libroeliminado= Console.ReadLine();

            int indice = -1;
            for (int i = 0; i < libros.Length; i++)
            {
                if (libros[i] == libroeliminado)
                    indice = i;
            }
            if (indice != -1)
            {
                for (int j = indice; j < libros.Length - 1; j++) 
                {   
                    libros[j] = libros[j + 1];
                    precio[j] = precio[j + 1]; 
                }
                Array.Resize(ref libros, libros.Length - 1);
                Array.Resize(ref libros, precio.Length - 1);
            }
            else Console.WriteLine("\n No se puede eliminar porque no existe,");
            Console.ReadKey();
        }

    }   
} 