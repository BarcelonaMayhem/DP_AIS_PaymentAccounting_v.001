using AIS_PaymentAccounting.Web.Models.Entities;

namespace AIS_PaymentAccounting.Web.Services.Interfaces
{
    public interface IReportService
    {
        Task<byte[]> GeneratePaymentReportExcelAsync(int? groupId, DateTime? startDate, DateTime? endDate);
        Task<byte[]> GenerateStudentDebtReportPdfAsync(int studentId);
        Task<byte[]> GenerateSummaryReportExcelAsync(string reportType);
    }
}