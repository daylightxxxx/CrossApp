using Core.Domain;
using Core.Dto;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<Order> Orders() =>
    [
        Make("O-001", "C-001", true,  L("P-001", "Ноутбук Lenovo IdeaPad", 24999.99m, 1), L("P-002", "Миша бездротова Logitech", 499.50m, 2)),
        Make("O-002", "C-001", true,  L("P-004", "Монітор 24\" Samsung", 6750m, 1), L("P-008", "Кабель USB-C 2м", 249m, 2)),
        Make("O-003", "C-002", true,  L("P-003", "Клавіатура механічна", 1899m, 1), L("P-002", "Миша бездротова Logitech", 499.50m, 1)),
        Make("O-004", "C-002", false, L("P-005", "Навушники JBL", 1299.90m, 1)),
        Make("O-005", "C-003", true,  L("P-006", "Вебкамера Logitech C920", 2199m, 1), L("P-007", "Зарядний пристрій 65W", 899m, 1), L("P-008", "Кабель USB-C 2м", 249m, 1)),
        Make("O-006", "C-003", false, L("P-010", "Powerbank Xiaomi 20000mAh", 1150m, 2)),
        Make("O-007", "C-004", true,  L("P-009", "Флешка SanDisk 64GB", 399m, 5)),
        Make("O-008", "C-004", true,  L("P-001", "Ноутбук Lenovo IdeaPad", 24999.99m, 1), L("P-004", "Монітор 24\" Samsung", 6750m, 2), L("P-003", "Клавіатура механічна", 1899m, 1)),
        Make("O-009", "C-005", false, L("P-007", "Зарядний пристрій 65W", 899m, 3), L("P-008", "Кабель USB-C 2м", 249m, 3)),
        Make("O-010", "C-005", true,  L("P-005", "Навушники JBL", 1299.90m, 2), L("P-010", "Powerbank Xiaomi 20000mAh", 1150m, 1)),
        Make("O-011", "C-001", false),
        Make("O-012", "C-002", true,  L("P-006", "Вебкамера Logitech C920", 2199m, 2)),
        Make("O-013", "C-003", true,  L("P-002", "Миша бездротова Logitech", 499.50m, 4), L("P-003", "Клавіатура механічна", 1899m, 2)),
        Make("O-014", "C-004", false, L("P-004", "Монітор 24\" Samsung", 6750m, 1), L("P-006", "Вебкамера Logitech C920", 2199m, 1)),
        Make("O-015", "C-005", true,  L("P-009", "Флешка SanDisk 64GB", 399m, 10), L("P-008", "Кабель USB-C 2м", 249m, 5)),
    ];

    private static OrderLineDto L(string productId, string name, decimal price, int quantity) =>
        new(productId, name, price, quantity);

    private static Order Make(string id, string customerId, bool confirmed, params OrderLineDto[] lines) =>
        Order.FromDto(new OrderDto(id, customerId, confirmed, lines));
}