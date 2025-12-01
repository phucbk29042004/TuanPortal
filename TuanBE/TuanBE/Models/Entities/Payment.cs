namespace TuanBE.Models.Entities;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string Provider { get; set; } = default!;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Initiated";
    public DateTime? PaidAt { get; set; }
    public string? MetaJson { get; set; }

    public Order Order { get; set; } = default!;
}

