using System;

class Produto
{

    private string nome;
    private double valorProduto;
    private int quantidade;
    private double desconto;

    public Produto(string nome, double valorProduto, int quantidade, double desconto)
    {
        this.nome = nome;
        this.valorProduto = valorProduto;
        this.quantidade = quantidade;
        this.desconto = desconto;
    }

    public double CalcularCustoTotal()
    {
        return valorProduto * quantidade;
    }

    public double CalcularCustoFinal()
    {
        double custoTotal = CalcularCustoTotal();

        if (custoTotal > 5000)
        {
            return custoTotal - (custoTotal * (desconto / 100));
        }

        return custoTotal;
    }

    public void ExibirDetalhes()
    {
        double custoTotal = CalcularCustoTotal();
        double custoFinal = CalcularCustoFinal();

        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"custo: R${valorProduto}");
        Console.WriteLine($"quantidade: {quantidade}");

        if (custoTotal > 5000)
        {
            Console.WriteLine($"preço total: R${custoTotal}");
            Console.WriteLine($"desconto Aplicado: {desconto}%");
            Console.WriteLine($"valor pós desconto: R${custoFinal}");
        }
        else
        {
            Console.WriteLine($"preço total: R${custoFinal}");
        }
    }

    public double ObterCustoFinal()
    {
        return CalcularCustoFinal();
    }

    public string ObterNome()
    {
        return nome;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("===Cadastro de produtos===\n");


        Console.WriteLine("\n--- Cadastre o produto 1 ---");
        Console.Write("Nome: ");
        string nome1 = Console.ReadLine();

        Console.Write("Preço Unitário: ");
        double preco1 = double.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        int quantidade1 = int.Parse(Console.ReadLine());

        Console.Write("Desconto (%): ");
        double desconto1 = double.Parse(Console.ReadLine());

        Produto produto1 = new Produto(nome1, preco1, quantidade1, desconto1);

        // Entrada do segundo produto
        Console.WriteLine("\n--- Cadastre o produto 2 ---");
        Console.Write("Nome: ");
        string nome2 = Console.ReadLine();

        Console.Write("Preço Unitário: ");
        double preco2 = double.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        int quantidade2 = int.Parse(Console.ReadLine());

        Console.Write("Desconto (%): ");
        double desconto2 = double.Parse(Console.ReadLine());

        Produto produto2 = new Produto(nome2, preco2, quantidade2, desconto2);

        // Exibir detalhes de ambos os produtos
        Console.WriteLine("\nprodutos:");
        produto1.ExibirDetalhes();
        produto2.ExibirDetalhes();

        // Determinar qual produto tem o maior custo final
        Console.WriteLine("\ncomparação");
        double custoFinal1 = produto1.ObterCustoFinal();
        double custoFinal2 = produto2.ObterCustoFinal();

        if (custoFinal1 > custoFinal2)
        {
            Console.WriteLine($"O produto com o maior valor final: {produto1.ObterNome()} (R$ {custoFinal1})");
        }
        else if (custoFinal2 > custoFinal1)
        {
            Console.WriteLine($"O produto com maior valor final: {produto2.ObterNome()} (R$ {custoFinal2})");
        }
        else
        {
            Console.WriteLine("Ambos tem o mesmo preço");
        }
    }
}
