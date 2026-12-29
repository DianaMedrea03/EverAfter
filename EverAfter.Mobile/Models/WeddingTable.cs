namespace EverAfter.Mobile.Models;

public class WeddingTable
{
    public int ID { get; set; }

    public int TableNumber { get; set; }

    public int Capacity { get; set; }

    public int? WeddingID { get; set; }

    public int OccupiedSeats { get; set; }

    public int AvailableSeats { get; set; }

    public string TableName => $"Masa {TableNumber}";

    public string SeatsInfo =>
        $"{OccupiedSeats} din {Capacity} locuri ocupate";

    public string AvailableSeatsInfo =>
        AvailableSeats == 0
            ? "Masă completă"
            : AvailableSeats == 1
                ? "1 loc disponibil"
                : $"{AvailableSeats} locuri disponibile";

    public double OccupancyProgress =>
        Capacity > 0
            ? Math.Clamp((double)OccupiedSeats / Capacity, 0, 1)
            : 0;
}