using System;

public class Funcionario
{
    public string Nome;
    public double Salario;

    public virtual void ExibirInformacoes()
    {
        Console.WriteLine($"Funcionário: {Nome}, Salário: {Salario:C}");
    }
}

public class Gerente : Funcionario
{
    public override void ExibirInformacoes()
    {
        Console.WriteLine($"GERENTE: {Nome}, Salário: {Salario:C} (Acesso total ao sistema)");
    }
}

class Program
{
    static void Main()
    {
        Gerente g = new Gerente { Nome = "Marcos", Salario = 8500.00 };
        g.ExibirInformacoes();
    }
}