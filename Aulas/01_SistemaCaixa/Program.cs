decimal subtotal = 0m;
int totalItens = 0;
List<string> cupom = [];

while (true)
{
    Console.WriteLine("Nome do produto (ou 'fim' para encerrar):");
    string? nome = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(nome))
    {
        Console.WriteLine("Nome inválido. Tente novamente.");
        continue;
    }

    if (nome.Trim().Equals("fim", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    decimal preco = LerDecimalPositivo("Digite o preço do produto:");
    int quantidade = LerInteiro("Digite a quantidade:");

    decimal totalItem = preco * quantidade;
    subtotal += totalItem;
    totalItens += quantidade;

    Console.WriteLine($"Adicionado! Subtotal parcial: {subtotal:C}\n");
    cupom.Add($"{quantidade}x {nome.Trim()} ({preco:C} un.) = {totalItem:C}");
}

if (totalItens == 0)
{
    Console.WriteLine("Nenhum produto foi adicionado!");
    return;
}

decimal valorComDesconto = CalcularValorComDesconto(subtotal);

int opcao = LerInteiro("Forma de pagamento (1 - Pix, 2 - Débito, 3 - Crédito):", 1, 3);

(string formaPagamento, decimal totalFinal) = opcao switch
{
    1 => ("Pix", valorComDesconto * 0.95m),
    2 => ("Débito", valorComDesconto),
    3 => ("Crédito", valorComDesconto * 1.05m),
    _ => ("Inválido", valorComDesconto)
};

ExibirCupom(cupom, totalItens, subtotal, formaPagamento, totalFinal);

// --- FUNÇÕES AUXILIARES ---

decimal LerDecimalPositivo(string mensagem)
{
    decimal valor;
    Console.WriteLine(mensagem);
    while (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
    {
        Console.WriteLine("Valor inválido! Digite novamente:");
    }
    return valor;
}

int LerInteiro(string mensagem, int minimo = 1, int maximo = int.MaxValue)
{
    int valor;
    Console.WriteLine(mensagem);
    while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
    {
        Console.WriteLine($"Valor inválido! Digite um número inteiro entre {minimo} e {maximo}:");
    }
    return valor;
}

decimal CalcularValorComDesconto(decimal subtotal)
{
    decimal desconto = 0m;
    if (subtotal >= 500m)
        desconto = 0.15m;
    else if (subtotal >= 200m)
        desconto = 0.10m;

    return subtotal * (1m - desconto);
}

void ExibirCupom(List<string> cupom, int totalItens, decimal subtotal, string formaPagamento, decimal totalFinal)
{
    Console.WriteLine("\n=== CUPOM FISCAL ===");
    foreach (string item in cupom)
    {
        Console.WriteLine(item);
    }
    Console.WriteLine("--------------------");
    Console.WriteLine($"Itens: {totalItens} | Subtotal: {subtotal:C} | Pagamento: {formaPagamento} | Total final: {totalFinal:C}");
}
