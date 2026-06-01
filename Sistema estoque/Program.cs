List<Produto> produtos = new List<Produto>();
int proximoId = 1;
bool continuar = true;

while (continuar)
{
    Console.WriteLine();
    Console.WriteLine("=== SISTEMA DE ESTOQUE ===");
    Console.WriteLine("1 - Cadastrar produto");
    Console.WriteLine("2 - Listar produtos");
    Console.WriteLine("3 - Buscar produto por ID");
    Console.WriteLine("4 - Atualizar quantidade");
    Console.WriteLine("5 - Remover produto");
    Console.WriteLine("6 - Ver valor total do estoque");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");

    int opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            CadastrarProduto();
            break;

        case 2:
            ListarProdutos();
            break;

        case 3:
            BuscarProduto();
            break;

        case 4:
            AtualizarQuantidade();
            break;

        case 5:
            RemoverProduto();
            break;

        case 6:
            MostrarValorTotalEstoque();
            break;

        case 0:
            continuar = false;
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}

void CadastrarProduto()
{
    Console.Write("Nome do produto: ");
    string nome = Console.ReadLine();

    Console.Write("Preço: ");
    double preco = double.Parse(Console.ReadLine());

    Console.Write("Quantidade: ");
    int quantidade = int.Parse(Console.ReadLine());

    Produto produto = new Produto(proximoId, nome, preco, quantidade);

    produtos.Add(produto);
    proximoId++;

    Console.WriteLine("Produto cadastrado com sucesso!");
}

void ListarProdutos()
{
    Console.WriteLine();
    Console.WriteLine("=== PRODUTOS CADASTRADOS ===");

    if (produtos.Count == 0)
    {
        Console.WriteLine("Nenhum produto cadastrado.");
        return;
    }

    foreach (Produto produto in produtos)
    {
        Console.WriteLine($"ID: {produto.Id} | Nome: {produto.Nome} | Preço: R$ {produto.Preco:F2} | Quantidade: {produto.Quantidade}");
    }
}

void BuscarProduto()
{
    Console.Write("Digite o ID do produto: ");
    int id = int.Parse(Console.ReadLine());

    Produto produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
    {
        Console.WriteLine("Produto não encontrado.");
        return;
    }

    Console.WriteLine($"ID: {produto.Id}");
    Console.WriteLine($"Nome: {produto.Nome}");
    Console.WriteLine($"Preço: R$ {produto.Preco:F2}");
    Console.WriteLine($"Quantidade: {produto.Quantidade}");
    Console.WriteLine($"Valor total: R$ {produto.CalcularValorTotal():F2}");
}

void AtualizarQuantidade()
{
    Console.Write("Digite o ID do produto: ");
    int id = int.Parse(Console.ReadLine());

    Produto produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
    {
        Console.WriteLine("Produto não encontrado.");
        return;
    }

    Console.Write("Nova quantidade: ");
    int novaQuantidade = int.Parse(Console.ReadLine());

    produto.Quantidade = novaQuantidade;

    Console.WriteLine("Quantidade atualizada com sucesso!");
}

void RemoverProduto()
{
    Console.Write("Digite o ID do produto: ");
    int id = int.Parse(Console.ReadLine());

    Produto produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
    {
        Console.WriteLine("Produto não encontrado.");
        return;
    }

    produtos.Remove(produto);

    Console.WriteLine("Produto removido com sucesso!");
}

void MostrarValorTotalEstoque()
{
    double total = 0;

    foreach (Produto produto in produtos)
    {
        total += produto.CalcularValorTotal();
    }

    Console.WriteLine($"Valor total do estoque: R$ {total:F2}");
}