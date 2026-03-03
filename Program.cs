using System;
using System.Globalization;
using SistemaComprasApp.Services;

var service = new CompraService();

// (opcional) para aceitar vírgula ou ponto em decimal dependendo do Windows
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

while (true)
{
    Console.WriteLine("\n=== SISTEMA DE COMPRAS (Console) ===");
    Console.WriteLine("1 - Cadastrar produto");
    Console.WriteLine("2 - Listar produtos");
    Console.WriteLine("3 - Criar requisição");
    Console.WriteLine("4 - Adicionar item na requisição");
    Console.WriteLine("5 - Listar requisições");
    Console.WriteLine("6 - Aprovar requisição");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    var opcao = Console.ReadLine();

    try
    {
        switch (opcao)
        {
            case "1":
                Console.Write("Nome do produto: ");
                var nome = Console.ReadLine() ?? "";

                Console.Write("Preço (ex: 10.50): ");
                var precoStr = Console.ReadLine() ?? "0";
                var preco = decimal.Parse(precoStr, CultureInfo.InvariantCulture);

                var produto = service.CadastrarProduto(nome, preco);
                Console.WriteLine($"✅ Produto cadastrado: #{produto.Id} - {produto.Nome} (R$ {produto.Preco})");
                break;

            case "2":
                var produtos = service.ListarProdutos();
                if (produtos.Count == 0)
                {
                    Console.WriteLine("Nenhum produto cadastrado.");
                    break;
                }

                Console.WriteLine("\n--- Produtos ---");
                foreach (var p in produtos)
                    Console.WriteLine($"#{p.Id} - {p.Nome} | R$ {p.Preco}");
                break;

            case "3":
                var req = service.CriarRequisicao();
                Console.WriteLine($"✅ Requisição criada: #{req.Id}");
                break;

            case "4":
                Console.Write("ID da requisição: ");
                var reqId = int.Parse(Console.ReadLine() ?? "0");

                Console.Write("ID do produto: ");
                var prodId = int.Parse(Console.ReadLine() ?? "0");

                Console.Write("Quantidade: ");
                var qtd = int.Parse(Console.ReadLine() ?? "0");

                service.AdicionarItem(reqId, prodId, qtd);
                Console.WriteLine("✅ Item adicionado na requisição!");
                break;

            case "5":
                var reqs = service.ListarRequisicoes();
                if (reqs.Count == 0)
                {
                    Console.WriteLine("Nenhuma requisição criada.");
                    break;
                }

                Console.WriteLine("\n--- Requisições ---");
                foreach (var r in reqs)
                {
                    Console.WriteLine($"\nRequisição #{r.Id} | Aprovada: {r.Aprovada} | Total: R$ {r.CalcularTotal()}");

                    if (r.Itens.Count == 0)
                    {
                        Console.WriteLine("  (sem itens)");
                        continue;
                    }

                    foreach (var item in r.Itens)
                        Console.WriteLine($"  - {item.Produto.Nome} | Qtd: {item.Quantidade} | Unit: R$ {item.Produto.Preco} | Subtotal: R$ {item.Subtotal}");
                }
                break;

            case "6":
                Console.Write("ID da requisição: ");
                var aprovarId = int.Parse(Console.ReadLine() ?? "0");

                service.AprovarRequisicao(aprovarId);
                Console.WriteLine("✅ Requisição aprovada!");
                break;

            case "0":
                Console.WriteLine("Saindo...");
                return;

            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Erro: {ex.Message}");
    }
}
