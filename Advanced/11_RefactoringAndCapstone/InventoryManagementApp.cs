using System.Text.Json;

namespace Advanced._11_RefactoringAndCapstone
{
    public class InventoryManagementApp
    {
        public static void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }

        public static async Task RunAsync()
        {
            const string filePath = "inventory.json";
            var repository = new JsonRepository<Product>(filePath);
            var service = new InventoryService(repository);

            service.LowStockReached += (_, product) =>
                Console.WriteLine($"[ALERT] Low stock for '{product.Name}' (Qty: {product.Quantity})");

            using var cts = new CancellationTokenSource();
            await service.InitializeAsync(cts.Token);

            while (true)
            {
                Console.WriteLine("\n=== Inventory Management ===");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Update Stock");
                Console.WriteLine("3. View All Products");
                Console.WriteLine("4. Search Products");
                Console.WriteLine("5. Category Report");
                Console.WriteLine("6. Exit");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("SKU: ");
                            string sku = Console.ReadLine()?.Trim() ?? throw new ArgumentException("SKU is required.");

                            Console.Write("Name: ");
                            string name = Console.ReadLine()?.Trim() ?? throw new ArgumentException("Name is required.");

                            Console.Write("Category: ");
                            string category = Console.ReadLine()?.Trim() ?? "General";

                            Console.Write("Price: ");
                            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
                                throw new ArgumentException("Invalid price.");

                            Console.Write("Quantity: ");
                            if (!int.TryParse(Console.ReadLine(), out int qty) || qty < 0)
                                throw new ArgumentException("Invalid quantity.");

                            await service.AddProductAsync(new Product(sku, name, category, price, qty), cts.Token);
                            Console.WriteLine("Product saved.");
                            break;

                        case "2":
                            Console.Write("Enter SKU: ");
                            string targetSku = Console.ReadLine()?.Trim() ?? "";

                            Console.Write("Quantity change (e.g. 5 or -3): ");
                            if (!int.TryParse(Console.ReadLine(), out int delta))
                                throw new ArgumentException("Invalid quantity change.");

                            await service.AdjustStockAsync(targetSku, delta, cts.Token);
                            Console.WriteLine("Stock updated.");
                            break;

                        case "3":
                            var products = service.GetAllProducts();
                            if (products.Count == 0)
                            {
                                Console.WriteLine("Inventory is empty.");
                                break;
                            }

                            Console.WriteLine("\nSKU        | Name                 | Category     | Price      | Qty");
                            Console.WriteLine(new string('-', 70));
                            foreach (var p in products)
                            {
                                Console.WriteLine($"{p.Sku,-10} | {p.Name,-20} | {p.Category,-12} | {p.Price,10:N2} | {p.Quantity,3}");
                            }
                            break;

                        case "4":
                            Console.Write("Search keyword: ");
                            string term = Console.ReadLine()?.Trim() ?? "";
                            var matches = service.Search(p =>
                                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                p.Category.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                p.Sku.Contains(term, StringComparison.OrdinalIgnoreCase));

                            foreach (var p in matches)
                            {
                                Console.WriteLine($"[{p.Sku}] {p.Name} ({p.Category}) - {p.Price:N2} x {p.Quantity}");
                            }
                            break;

                        case "5":
                            var summary = service.GetCategorySummary();
                            foreach (var item in summary)
                            {
                                Console.WriteLine($"{item.Category,-15} | Items: {item.TotalUnits,4} | Value: {item.TotalValue,12:N2}");
                            }
                            break;

                        case "6":
                            return;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException or InvalidOperationException)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }

    public interface IEntity
    {
        string Sku { get; }
    }

    public record Product(
        string Sku,
        string Name,
        string Category,
        decimal Price,
        int Quantity) : IEntity;

    public record CategorySummary(string Category, int TotalUnits, decimal TotalValue);

    public interface IRepository<T> where T : class, IEntity
    {
        Task<List<T>> LoadAllAsync(CancellationToken ct = default);
        Task SaveAllAsync(IEnumerable<T> items, CancellationToken ct = default);
    }

    public class JsonRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly string _filePath;
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public JsonRepository(string filePath) => _filePath = filePath;

        public async Task<List<T>> LoadAllAsync(CancellationToken ct = default)
        {
            if (!File.Exists(_filePath))
                return new List<T>();

            await using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<T>>(stream, Options, ct) ?? new List<T>();
        }

        public async Task SaveAllAsync(IEnumerable<T> items, CancellationToken ct = default)
        {
            await using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, items, Options, ct);
        }
    }

    public class InventoryService
    {
        private readonly IRepository<Product> _repository;
        private readonly Dictionary<string, Product> _items = new(StringComparer.OrdinalIgnoreCase);
        private const int LowStockThreshold = 5;

        public event EventHandler<Product>? LowStockReached;

        public InventoryService(IRepository<Product> repository) => _repository = repository;

        public async Task InitializeAsync(CancellationToken ct = default)
        {
            var loaded = await _repository.LoadAllAsync(ct);
            _items.Clear();
            foreach (var item in loaded)
            {
                _items[item.Sku] = item;
            }
        }

        public async Task AddProductAsync(Product product, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(product.Sku))
                throw new ArgumentException("SKU cannot be empty.");

            if (_items.ContainsKey(product.Sku))
                throw new InvalidOperationException($"SKU '{product.Sku}' already exists.");

            _items[product.Sku] = product;
            await _repository.SaveAllAsync(_items.Values, ct);

            if (product.Quantity <= LowStockThreshold)
                LowStockReached?.Invoke(this, product);
        }

        public async Task AdjustStockAsync(string sku, int delta, CancellationToken ct = default)
        {
            if (!_items.TryGetValue(sku, out var existing))
                throw new KeyNotFoundException($"Product '{sku}' not found.");

            int updatedQty = existing.Quantity + delta;
            if (updatedQty < 0)
                throw new InvalidOperationException("Insufficient stock.");

            var updated = existing with { Quantity = updatedQty };
            _items[sku] = updated;
            await _repository.SaveAllAsync(_items.Values, ct);

            if (updated.Quantity <= LowStockThreshold)
                LowStockReached?.Invoke(this, updated);
        }

        public IReadOnlyList<Product> GetAllProducts()
            => _items.Values.OrderBy(p => p.Name).ToList();

        public IReadOnlyList<Product> Search(Func<Product, bool> predicate)
            => _items.Values.Where(predicate).OrderBy(p => p.Name).ToList();

        public IReadOnlyList<CategorySummary> GetCategorySummary()
            => _items.Values
                .GroupBy(p => p.Category, StringComparer.OrdinalIgnoreCase)
                .Select(g => new CategorySummary(
                    g.Key,
                    g.Sum(x => x.Quantity),
                    g.Sum(x => x.Price * x.Quantity)))
                .OrderByDescending(s => s.TotalValue)
                .ToList();
    }
}
