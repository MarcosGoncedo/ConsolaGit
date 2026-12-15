using ConsolaGit;
using System.Net;

internal class Program
{
    private static void Main(string[] args)
    {
        int num1 = 5;

        int num2 = 6;

        Operaciones operacion = new Operaciones();

        Console.WriteLine($"El valor de la operación Sumar entre num1 {num1} y num2 {num2} = {operacion.Sumar(num1, num2)}");

        // Console.WriteLine($"El valor de la operación Restar entre num1 {num1} y num2 {num2} = {operacion.Restar(num1, num2)}");

        // Console.WriteLine($"El valor de la operación Multiplicar entre num1 {num1} y num2 {num2} = {operacion.Multiplicar(num1, num2)}");
    }

}