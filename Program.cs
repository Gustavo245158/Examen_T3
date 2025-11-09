using System;


namespace examen_T3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int OPCION;
            string nose;
            Libreria L = new Libreria();

            do
            {
                Console.WriteLine("Bienvenidos al sistema de registro de libros\n");
                Console.WriteLine("-------------Menú de opciones ------------");
                Console.WriteLine("[1] Registrar");
                Console.WriteLine("[2] Mostrar ");
                Console.WriteLine("[3] Eliminar");
                Console.WriteLine("[0] Salir\n");

                while (true)
                {
                    Console.WriteLine("Ingrese una opción!!");
                    if (int.TryParse(Console.ReadLine(), out OPCION) && OPCION >= 0 && OPCION <= 3)
                        break;
                    else Console.WriteLine("Ingrese una opción valida!!!!!!\n");

                }
                switch (OPCION)
                {
                    case 0: return;
                    case 1: L.registrar(); break;
                    case 2: L.mostrar(); break;
                    case 3: L.eliminar(); break;
                }
                while (true)
                {
                    Console.WriteLine("\n ¿Deseas ingresar otra opción ?(S/N)");
                    nose = Console.ReadLine();Console.Clear();
                    if (nose == "s" || nose == "n")
                        break;
                    else Console.WriteLine("Ingrese las opciones S o N \n");
                    
                }
            } while (nose == "s");
        }
    }
}
