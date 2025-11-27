using System;
using System.Collections.Generic;
using System.IO;
using DesafioTarget.Application;
using DesafioTarget.Domain;
using DesafioTarget.Infrastructure;

namespace DesafioTarget.Presentation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            PrintHeader();
            PrintSectionHeader("Módulo 1: Comissões");
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string salesPath = Path.Combine(baseDir, "src", "Infrastructure", "sales.json");
                
                var salesData = JsonDataLoader.LoadData<SalesData>(salesPath);
                var commissionService = new CommissionService();
                var commissions = commissionService.CalculateCommissions(salesData.Sales);

                foreach (var entry in commissions)
                {
                    Console.WriteLine($"  Vendedor: {entry.Key,-20} Comissão: {entry.Value:C}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Erro ao calcular comissões: {ex.Message}");
            }
            Console.WriteLine();

            PrintSectionHeader("Módulo 2: Gestão de Estoque");
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string productsPath = Path.Combine(baseDir, "src", "Infrastructure", "stock.json");
                
                var productsData = JsonDataLoader.LoadData<ProductsData>(productsPath);
                var movements = new List<StockMovement>();

                Console.WriteLine("  Lançar movimentações de estoque (digite 'sair' para finalizar)\n");
                
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("  ─────────────────────────────────────────");
                    Console.ResetColor();
                    
                    Console.WriteLine("  Estoque Atual:");
                    foreach (var product in productsData.Products)
                    {
                        int displayStock = product.StockQuantity;
                        var displayMovements = movements.Where(m => m.ProductId == product.Id).ToList();
                        foreach (var m in displayMovements)
                        {
                            if (m.Type == MovementType.Entry) displayStock += m.Quantity;
                            else if (m.Type == MovementType.Exit) displayStock -= m.Quantity;
                        }
                        Console.WriteLine($"     [{product.Id}] {product.Description,-30} | Qtd: {displayStock}");
                    }
                    Console.WriteLine();
                    
                    Console.Write("  Código do Produto (101-105) ou 'sair': ");
                    string input = Console.ReadLine() ?? string.Empty;
                    if (input?.ToLower() == "sair") break;

                    if (!int.TryParse(input, out int productId))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  Código inválido.");
                        Console.ResetColor();
                        continue;
                    }

                    Console.Write("  Descrição: ");
                    string description = Console.ReadLine() ?? string.Empty;

                    Console.Write("  Tipo (0 = Entrada, 1 = Saída): ");
                    if (!int.TryParse(Console.ReadLine(), out int typeInt) || (typeInt != 0 && typeInt != 1))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  Tipo inválido. Use 0 para Entrada ou 1 para Saída.");
                        Console.ResetColor();
                        continue;
                    }

                    Console.Write("  Quantidade: ");
                    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  Quantidade inválida. Deve ser positiva.");
                        Console.ResetColor();
                        continue;
                    }

                    movements.Add(new StockMovement
                    {
                        Id = Guid.NewGuid(),
                        ProductId = productId,
                        Description = description,
                        Type = (MovementType)typeInt,
                        Quantity = quantity
                    });

                    var currentProductStock = productsData.Products.FirstOrDefault(p => p.Id == productId)?.StockQuantity ?? 0;
                    var productMovements = movements.Where(m => m.ProductId == productId).ToList();
                    
                    int currentStock = currentProductStock;
                    foreach (var m in productMovements)
                    {
                        if (m.Type == MovementType.Entry) currentStock += m.Quantity;
                        else if (m.Type == MovementType.Exit) currentStock -= m.Quantity;
                    }
                    
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  Movimentação registrada! Estoque atual do produto {productId}: {currentStock}\n");
                    Console.ResetColor();
                }

                if (movements.Count > 0)
                {
                    var stockService = new StockMovementService();
                    var finalStock = stockService.ProcessMovements(productsData.Products, movements);

                    Console.WriteLine("\n  Posição Final de Estoque (Todos os Produtos):");
                    Console.WriteLine("  ─────────────────────────────────────────");
                    foreach (var entry in finalStock)
                    {
                        var product = productsData.Products.Find(p => p.Id == entry.Key);
                        string productName = product?.Description ?? "Desconhecido";
                        Console.WriteLine($"  • {productName,-35} Qtd: {entry.Value}");
                    }
                }
                else
                {
                    Console.WriteLine("  Nenhuma movimentação registrada.");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Erro ao processar estoque: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine();

            // 3. Interest Module
            PrintSectionHeader("Módulo 3: Cálculo de Juros");
            try
            {
                var interestService = new InterestService();
                
                Console.Write("  Valor (ex: 1000,00): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  Valor inválido.");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write("  Data de Vencimento (DD/MM/AAAA): ");
                    string dateInput = Console.ReadLine() ?? string.Empty;
                    if (!DateTime.TryParseExact(dateInput, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dueDate))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  Data inválida. Use o formato DD/MM/AAAA");
                        Console.ResetColor();
                    }
                    else
                    {
                        decimal total = interestService.CalculateInterest(value, dueDate);
                        Console.WriteLine($"\n  Valor Original: {value:C}");
                        Console.WriteLine($"  Data de Vencimento: {dueDate:dd/MM/yyyy}");
                        Console.WriteLine($"  Valor Total com Juros (2,5%/dia): {total:C}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Erro ao calcular juros: {ex.Message}");
                Console.ResetColor();
            }
            
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine("  Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        static void PrintHeader()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine("  DESAFIO TÉCNICO TARGET - SISTEMA DE GESTÃO");
            Console.WriteLine(new string('═', 60) + "\n");
            Console.ResetColor();
        }

        static void PrintSectionHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"┌─ {title}");
            Console.WriteLine("└" + new string('─', 58));
            Console.ResetColor();
        }
    }
}
