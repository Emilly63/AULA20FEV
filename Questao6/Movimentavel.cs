using System;

public interface IMovimentavel
{
    void Mover();
}

public abstract class Veiculo
{
    public abstract void Acelerar();
}

public class Carro : Veiculo, IMovimentavel
{
    public override void Acelerar() => Console.WriteLine("Carro acelerando no motor...");
    public void Mover() => Console.WriteLine("O carro está se movendo na estrada.");
}

public class Bicicleta : Veiculo, IMovimentavel
{
    public override void Acelerar() => Console.WriteLine("Bicicleta acelerando no pedal...");
    public void Mover() => Console.WriteLine("A bicicleta está se movendo na ciclovia.");
}

class Program
{
    static void Main()
    {
        Carro c = new Carro();
        Bicicleta b = new Bicicleta();
        c.Acelerar();
        b.Mover();
    }
}