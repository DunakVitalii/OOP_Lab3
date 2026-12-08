namespace ElectronicsStore.Models;

public class Product
{
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int WarrantyMonths { get; set; } = 12;
}