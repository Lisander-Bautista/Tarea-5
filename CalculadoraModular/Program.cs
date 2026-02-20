using System;
using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\n--------------> Calculadora Modular <---------------");

        Console.WriteLine("\nIngrese el primer numero: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nIngrese el segundo numero:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nLos resultados de las operaciones, son los siguientes:\n");

        Console.WriteLine($"-) Suma: {Sumar(num1, num2)}");
        Console.WriteLine($"-) Resta: {Resta(num1, num2)}");
        Console.WriteLine($"-) Multiplicacion: {Multiplicacion(num1, num2)}");
        Console.WriteLine($"-) Division: {Division(num1, num2)}\n");
    }

    static double Sumar(double a, double b)
    {
        return a + b;
    }

    static double Resta(double a, double b)
    {
        return a - b;
    }

    static double Multiplicacion(double a, double b)
    {
        return a * b;
    }

    static double Division(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("No se puede dividir entre 0.");
            return 0;
        }

        return a / b;
    }

}