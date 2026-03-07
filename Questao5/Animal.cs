using System;

public class Animal
{
    public virtual void FazerSom() => Console.WriteLine("O animal faz um som");
}

public class Cachorro : Animal
{
    public override void FazerSom() => Console.WriteLine("O cachorro faz: Au Au!");
}

public class Gato : Animal
{
    public override void FazerSom() => Console.WriteLine("O gato faz: Miau!");
}

class Program
{
    static void Main()
    {
        Animal meuAnimal1 = new Cachorro();
        Animal meuAnimal2 = new Gato();

        meuAnimal1.FazerSom();
        meuAnimal2.FazerSom();
    }
}