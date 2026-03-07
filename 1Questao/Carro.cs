using System;

namespace MeuPrimeiroProjeto
{
    // 1. Definição da Classe (O molde)
    public class Carro 
    {
        public string Marca;
        public string Modelo;
        public int Ano;

        // Construtor para inicializar os atributos
        public Carro(string marca, string modelo, int ano) 
        {
            Marca = marca;
            Modelo = modelo;
            Ano = ano;
        }
    }

    // 2. Classe que contém o motor do programa
    class Program
    {
        static void Main(string[] args)
        {
            // 3. Instanciando o objeto (Criando o carro real)
            Carro meuCarro = new Carro("Toyota", "Corolla", 2024);

            // 4. Exibindo os dados
            Console.WriteLine("--- Informações do Veículo ---");
            Console.WriteLine($"Marca: {meuCarro.Marca}");
            Console.WriteLine($"Modelo: {meuCarro.Modelo}");
            Console.WriteLine($"Ano: {meuCarro.Ano}");

            // Mantém o console aberto até você apertar uma tecla
            Console.ReadKey();
        }
    }
}