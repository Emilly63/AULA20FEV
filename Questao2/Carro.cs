using System;

public class Carro
{
    // Campos privados
    private string marca;
    private string modelo;
    private int ano;

    // Propriedades públicas
    public string Marca { get => marca; set => marca = value; }
    public string Modelo { get => modelo; set => modelo = value; }
    public int Ano { get => ano; set => ano = value; }
}

class Program
{
    static void Main()
    {
        Carro meuCarro = new Carro();
        meuCarro.Marca = "Fiat";
        meuCarro.Modelo = "Pulse";
        meuCarro.Ano = 2023;

        Console.WriteLine($"Carro: {meuCarro.Marca} {meuCarro.Modelo} ({meuCarro.Ano})");
    }
}