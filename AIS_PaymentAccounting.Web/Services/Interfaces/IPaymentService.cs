using AIS_PaymentAccounting.Web.Models.Entities;

namespace AIS_PaymentAccounting.Web.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<decimal> CalculateCurrentDebtAsync(int contractId);
        Task<decimal> CalculatePenaltyAsync(int contractId);
        Task<PaymentResult> ProcessPaymentAsync(Payment payment);
        Task<List<Payment>> GetUnconfirmedPaymentsAsync();
        Task<bool> ConfirmPaymentAsync(int paymentId, string confirmedBy);
    }

    public class PaymentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal NewBalance { get; set; }
    }
}