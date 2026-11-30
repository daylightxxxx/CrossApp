using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

bool useFile = args.Contains("--file");
string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "orders.json");

IOrderStore store = useFile
    ? new FileOrderStore(dataPath)
    : new InMemoryOrderStore(SampleData.Orders());

var service = new OrderService(store);

Console.WriteLine($"Сховище: {store.GetType().Name}");
if (useFile)
    Console.WriteLine($"Файл: {dataPath}");
Console.WriteLine($"Замовлень на старті: {service.All().Count}");
Console.WriteLine();

Console.WriteLine("=== Сценарій 1: успіх ===");
var created = service.CreateOrder("C-100");
service.AddLine(created.Id, "P-001", "Ноутбук Lenovo IdeaPad", 24999.99m, 1);
service.AddLine(created.Id, "P-002", "Миша бездротова Logitech", 499.50m, 2);
service.Confirm(created.Id);

Console.WriteLine("Усі замовлення:");
foreach (var o in service.All())
    Console.WriteLine($"  {o}");

var found = service.Find(created.Id);
Console.WriteLine();
Console.WriteLine($"Пошук за id={created.Id}: {(found is null ? "не знайдено" : found.ToString())}");
if (found is not null)
    foreach (var line in found.Lines)
        Console.WriteLine($"    {line.Name}: {line.Quantity} x {line.Price:F2} = {line.Total:F2}");
Console.WriteLine();

Console.WriteLine("=== Сценарій 2: відмови ===");
TryDo("дубль id у сховищі", () => store.Add(created));
TryDo("замовлення з неіснуючим id", () => service.Confirm("немає-такого"));
TryDo("рядок до підтвердженого замовлення", () => service.AddLine(created.Id, "P-003", "Клавіатура", 1899m, 1));

static void TryDo(string title, Action action)
{
    try
    {
        action();
        Console.WriteLine($"  {title}: виняток НЕ спрацював!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  {title}: {ex.GetType().Name} — {ex.Message}");
    }
}