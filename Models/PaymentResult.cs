namespace ParkingGarage.Models;

public class PaymentResult
{
    public bool IsSuccessful { get; }
    public DateTime PaymentDate { get; set; } // moataz
    public Invoice Invoice { get; }
    public decimal OriginalParkingFee => Invoice.OriginalParkingFee;
    public decimal Discount => Invoice.Discount;
    public decimal ParkingFeeAfterDiscount => Invoice.ParkingFeeAfterDiscount;
    public decimal ElectricityFee => Invoice.ElectricityFee;
    public decimal LostTicketPenalty => Invoice.LostTicketPenalty;
    public decimal TotalAmount => Invoice.TotalAmount;

    public PaymentResult(Invoice invoice, bool isSuccessful, DateTime? paymentDate = null)
    {
        Invoice = invoice ?? throw new ArgumentNullException(nameof(invoice));
        IsSuccessful = isSuccessful;
        PaymentDate = paymentDate ?? invoice.ExitTime;
    }
}
