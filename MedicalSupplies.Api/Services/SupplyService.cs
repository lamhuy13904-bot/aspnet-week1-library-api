using MedicalSupplies.Api.Models;

namespace MedicalSupplies.Api.Services;

public class SupplyService
{
    private readonly List<Supply> _supplies =
    [
        new Supply { Id = 1, Name = "Khẩu trang y tế N95", Category = "Bảo hộ", Quantity = 1500, ExpiryYear = 2028 },
        new Supply { Id = 2, Name = "Cồn sát khuẩn 90 độ", Category = "Hóa chất", Quantity = 2, ExpiryYear = 2027 },
        new Supply { Id = 3, Name = "Găng tay cao su", Category = "Bảo hộ", Quantity = 0, ExpiryYear = 2026 },
        new Supply { Id = 4, Name = "Máy đo huyết áp", Category = "Thiết bị", Quantity = 15, ExpiryYear = 2030 }
    ];

    public List<Supply> GetAll() => _supplies;

    public object GetStats()
    {
        var totalTypes = _supplies.Count;
        var totalQuantity = _supplies.Sum(x => x.Quantity);
        var inStockItems = _supplies.Count(x => x.Quantity > 0);

        return new
        {
            TotalSupplyTypes = totalTypes,
            TotalQuantity = totalQuantity,
            InStockItems = inStockItems
        };
    }

    public string GetStockStatus(int quantity)
    {
        if (quantity <= 0) return "Out of stock";
        if (quantity <= 5) return "Low stock";
        return "Available";
    }
}