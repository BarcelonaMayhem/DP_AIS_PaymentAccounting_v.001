using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;
using AIS_PaymentAccounting.Web.Services.Interfaces;

namespace AIS_PaymentAccounting.Web.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;

        public PaymentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> CalculateCurrentDebtAsync(int contractId)
        {
            var contract = await _context.Contracts
                .Include(c => c.Tariff)
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null) return 0;

            var totalPaid = await _context.Payments
                .Where(p => p.ContractId == contractId && p.Status == PaymentStatus.Confirmed)
                .SumAsync(p => p.Amount);

            var debt = contract.Tariff.SemesterPrice - totalPaid;
            return debt > 0 ? debt : 0;
        }

        public async Task<decimal> CalculatePenaltyAsync(int contractId)
        {
            var contract = await _context.Contracts
                .Include(c => c.Tariff)
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null) return 0;

            var debt = await CalculateCurrentDebtAsync(contractId);
            if (debt <= 0) return 0;

            // Срок оплаты — условно через 3 месяца от начала семестра
            var dueDate = contract.StartDate.AddMonths(3);
            if (DateTime.Today <= dueDate) return 0;

            var daysOverdue = (DateTime.Today - dueDate).Days;
            var penalty = debt * (contract.Tariff.PenaltyPercent / 100) * daysOverdue;
            return penalty;
        }

        public async Task<PaymentResult> ProcessPaymentAsync(Payment payment)
        {
            try
            {
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();
                return new PaymentResult { Success = true, Message = "Платеж зарегистрирован" };
            }
            catch (Exception ex)
            {
                return new PaymentResult { Success = false, Message = ex.Message };
            }
        }

        public async Task<List<Payment>> GetUnconfirmedPaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.Contract)
                .ThenInclude(c => c.Student)
                .Where(p => p.Status == PaymentStatus.Pending)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<bool> ConfirmPaymentAsync(int paymentId, string confirmedBy)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null || payment.Status != PaymentStatus.Pending)
                return false;

            payment.Status = PaymentStatus.Confirmed;
            payment.ConfirmationDate = DateTime.Today;
            payment.ConfirmedBy = confirmedBy;

            // Обновить дату последнего платежа в договоре
            var contract = await _context.Contracts.FindAsync(payment.ContractId);
            if (contract != null)
                contract.LastPaymentDate = payment.PaymentDate;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}