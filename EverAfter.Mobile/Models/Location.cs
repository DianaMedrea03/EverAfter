namespace EverAfter.Mobile.Models;

public class Location
{
    public int ID { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public decimal Price { get; set; }

    public string DisplayName => $"{Name} - {City}";
}