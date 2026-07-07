namespace havells_portal.Models;

public class FeePaymentViewModel
{
    public decimal Amount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? CardNumber { get; set; }
    public string? CVV { get; set; }
    public string? PIN { get; set; }
    public string? UpiId { get; set; }
}
