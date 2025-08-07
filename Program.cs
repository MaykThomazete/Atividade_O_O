using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using Atividade_O_O;
using Atividade_O_O;
using static Atividade_O_O.Galinha;

internal class Program
{
    private static void Main(string[] args)
    {
        Livro livro1 = new Livro()
        {
            Titulo = "Livro1",
            Autor = "Autor1",
            Editora = "Editora1",
            AnoLancamento = 1954,
        };

        Console.WriteLine($"{livro1.Titulo} | {livro1.Autor} | {livro1.Editora} | {livro1.AnoLancamento}");

        Console.WriteLine("--------------------------------------------------");

        var aluno1 = new Aluno()
        {
            Nome = "mayk",
            RM = 123456,
            Nascimento = new DateTime(2008, 11, 28),
            Email = "maykCrist@gmail.com"
        };






        var aluno2 = new Aluno()
        {
            Nome = "erick",
            RM = 123456,
            Nascimento = new DateTime(2008, 9, 1),
            Email = "erickmers@gmail.com"
        };



        var aluno3 = new Aluno()
        {
            Nome = "gabi",
            RM = 123456,
            Nascimento = new DateTime(2008, 4, 13),
            Email = "gabi@gmail.com"
        };


        Console.WriteLine($"\nR: {aluno1.RM}");
        Console.WriteLine($"Nome: {aluno1.Nome}");
        Console.WriteLine($"Nascimento: {aluno1.Nascimento: dd/MM/yyyy}");
        Console.WriteLine($"Email: {aluno1.Email}");



        Console.WriteLine($"\nR: {aluno2.RM}");
        Console.WriteLine($"Nome: {aluno2.Nome}");
        Console.WriteLine($"Nascimento: {aluno2.Nascimento: dd/MM/yyyy}");
        Console.WriteLine($"Email: {aluno2.Email}");






        Console.WriteLine($"\nR: {aluno3.RM}");
        Console.WriteLine($"Nome: {aluno3.Nome}");
        Console.WriteLine($"Nascimento: {aluno3.Nascimento: dd/MM/yyyy}");
        Console.WriteLine($"Email: {aluno3.Email}");


        Console.WriteLine("--------------------------------------------------");




        var produto1 = new Produto()
        {
            Codigo = 1,
            Nome = "Caneta",
            Preco = 2.20m,
            Estoque = 2
        };
        var produto2 = new Produto()
        {
            Codigo = 2,
            Nome = "Papel",
            Preco = 10.50m,
            Estoque = 9
        };

        var produto3 = new Produto()
        {
            Codigo = 3,
            Nome = "Tesoura",
            Preco = 9.99m,
            Estoque = 7
        };
        Console.WriteLine($"\nCodigo: {produto1.Codigo}");
        Console.WriteLine($"Nome: {produto1.Nome}");
        Console.WriteLine($"Preco: {produto1.Preco}");
        Console.WriteLine($"Estoque: {produto1.Estoque}");
        Console.WriteLine($"Total em estoque : R$ {produto1.ValorEstoque():0.00}");

        Console.WriteLine($"\nCodigo: {produto2.Codigo}");
        Console.WriteLine($"Nome: {produto2.Nome}");
        Console.WriteLine($"Preco: {produto2.Preco}");
        Console.WriteLine($"Estoque: {produto2.Estoque}");
        Console.WriteLine($"Total em estoque : R$ {produto2.ValorEstoque():0.00}");


        Console.WriteLine($"\nCodigo: {produto3.Codigo}");
        Console.WriteLine($"Nome: {produto3.Nome}");
        Console.WriteLine($"Preco: {produto3.Preco}");
        Console.WriteLine($"Estoque: {produto3.Estoque}");
        Console.WriteLine($"Total em estoque : R$ {produto3.ValorEstoque():0.00}");
        Console.WriteLine("\nExercício 04");

        Carro carro1 = new Carro("Jeep", "Renegade", 70);
        Console.WriteLine($"1. Velocidade Atual: {carro1.Velocidade}");
        carro1.Acelerar();
        Console.WriteLine($"1. Velocidade Atual: {carro1.Velocidade}");
        carro1.Desacelerar();
        carro1.Desacelerar();
        carro1.Desacelerar();
        Console.WriteLine($"1. Velocidade Atual: {carro1.Velocidade}");

        Carro carro2 = new Carro("Fiat", "Uno", 50);
        Console.WriteLine($"\n2. Velocidade Atual: {carro2.Velocidade}");
        carro2.Acelerar();
        carro2.Acelerar();
        carro2.Acelerar();
        Console.WriteLine($"2. Velocidade Atual: {carro2.Velocidade}");
        carro2.Desacelerar();
        Console.WriteLine($"2. Velocidade Atual: {carro2.Velocidade}");

        Carro carro3 = new Carro("Volkswagen", "Gol", 60);
        Console.WriteLine($"\n3. Velocidade Atual: {carro3.Velocidade}");
        carro3.Acelerar();
        carro3.Acelerar();
        Console.WriteLine($"3. Velocidade Atual: {carro3.Velocidade}");
        carro3.Desacelerar();
        carro3.Desacelerar();
        Console.WriteLine($"3. Velocidade Atual: {carro3.Velocidade}");



        Console.WriteLine("--------------------------------------------------");


        var f1 = new Funcionario("ana", 25, "analista");
        var f2 = new Funcionario("Bruno", 30, "Desenvolvedor");
        var f3 = new Funcionario("Carla", 40, "Gerente");




        f1.Envelhecer(2);
        f2.Envelhecer(5);
        f3.Envelhecer(1);
        Console.WriteLine("------------------------------------------------------");

        Console.WriteLine("\nExercício 06");

        Gato gato = new Gato("Gato", "Mingau");
        gato.EmitirSom();

        Galinha galinha = new Galinha("Galinha", "Clara");
        galinha.EmitirSom();

        Porco porco = new Porco("Porco", "Porky");
        porco.EmitirSom();


        Console.WriteLine("------------------------------------------------------");


        Console.WriteLine("Exercício 07");
        var conta1 = new ContaGenerica
        {
            Banco = "Banco Do Brasil",
            Agencia = 900,
            Conta = 1200,
            Saldo = 1500
        };

        Console.WriteLine($"\nBanco: {conta1.Banco}");
        Console.WriteLine($"Agência: {conta1.Agencia}");
        Console.WriteLine($"Conta: {conta1.Conta}");
        Console.WriteLine($"Saldo atual: R${conta1.Saldo}");
        Console.WriteLine($"Após depósito: R${conta1.Depositar(10)}");
        Console.WriteLine($"Após saque: R${conta1.Sacar(100)}");




    }
}











