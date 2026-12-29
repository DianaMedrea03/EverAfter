namespace EverAfter.Mobile.Models;

public class Wedding
{
    public int ID { get; set; }

    public string BrideName { get; set; } = string.Empty;

    public string GroomName { get; set; } = string.Empty;

    public DateTime WeddingDate { get; set; }

    public decimal Budget { get; set; }

    public int? LocationID { get; set; }

    public string CoupleName => $"{BrideName} & {GroomName}";

    public int DaysRemaining =>
        (WeddingDate.Date - DateTime.Today).Days;
}