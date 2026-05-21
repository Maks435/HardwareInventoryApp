namespace HardwareInventoryApp.Models;

public class ComputerInfo
{
    public int Id { get; set; }

    public string InventoryNumber { get; set; } = string.Empty;

    public string ComputerName { get; set; } = Environment.MachineName;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? LastScanAt { get; set; }
}