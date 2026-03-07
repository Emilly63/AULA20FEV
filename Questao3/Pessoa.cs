using System;

public class Pessoa
{
    public string Nome;
    public int Idade;
    public char Sexo;

    // Construtor padrão
    public Pessoa()
    {
        Nome = "Desconhecido";
        Idade = 0;
        Sexo = 'M';
    }

    // Construtor com parâmetros
    public Pessoa(string nome, int idade, char sexo)
    {
        Nome = nome;
        Idade = idade;
        Sexo = sexo;
    }
}

class Program
{
    static void Main()
    {
        Pessoa p1 = new Pessoa(); // Usa o padrão
        Pessoa p2 = new Pessoa("Emilly", 20, 'F'); // Usa o completo
        
        Console.WriteLine($"Pessoa 1: {p1.Nome}");
        Console.WriteLine($"Pessoa 2: {p2.Nome}, Idade: {p2.Idade}");
    }
}