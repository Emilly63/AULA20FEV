using System;

public static class Calculadora
{
    public static double Soma(double a, double b) => a + b;
    public static double CalcularIMC(double peso, double altura) => peso / (altura * altura);
}

class Program
{
    static void Main()
    {
        Console.WriteLine($"Soma Estática: {Calculadora.Soma(10, 20)}");
        Console.WriteLine($"IMC Estático: {Calculadora.CalcularIMC(70, 1.75):F2}");
    }
}