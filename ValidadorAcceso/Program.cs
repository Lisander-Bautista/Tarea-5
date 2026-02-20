using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\n--------------> Validador de Acceso <---------------");
        Console.WriteLine("\nIngrese su edad: ");
        int edad = Convert.ToInt32(Console.ReadLine());

        ValidarEdad(edad);
    }

    static void ValidarEdad(int edad)
    {
        if (edad < 18)
        {
            Console.WriteLine("\nAcceso denegado\n");
        }
        else
        {
            Console.WriteLine("\nBienvenido\n");
        }
    }
}