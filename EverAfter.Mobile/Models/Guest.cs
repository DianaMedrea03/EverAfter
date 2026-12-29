using System.Text.Json.Serialization;

namespace EverAfter.Mobile.Models;

public class Guest
{
    public int ID { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string ConfirmationStatus { get; set; } = "Neconfirmat";

    public string MenuType { get; set; } = "Normal";

    public int? WeddingID { get; set; }

    public int? WeddingTableID { get; set; }

    [JsonIgnore]
    public string TableDisplay { get; set; } = "Fără masă";
}