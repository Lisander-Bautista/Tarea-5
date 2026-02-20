using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\n--------------> Formulario Flexible <---------------");

        Console.WriteLine("\nIngrese su nombre:");
        string nombre = Console.ReadLine()!;

        Console.WriteLine("\nIngrese su hobby(Presionar ENTER para valor predeterminado):");
        string hobby = Console.ReadLine()!;

        if (string.IsNullOrWhiteSpace(hobby))
        {
            hobby = "Dormir";
        }

        CrearPerfil(nombre, hobby);
    }

    static void CrearPerfil(string nombre, string hobby = "Dormir")
    {
        Console.WriteLine("\n============ Resumen de informacion ============");
        Console.WriteLine($"-)Nombre: {nombre}");
        Console.WriteLine($"-)Hobby: {hobby} \n");
    }
}