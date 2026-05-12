using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using AIS_PaymentAccounting.Web.Data;
using AIS_PaymentAccounting.Web.Models.Entities;

namespace AIS_PaymentAccounting.Web.Services
{
    public class ImportService
    {
        private readonly ApplicationDbContext _context;

        public ImportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(int successCount, List<string> errors)> ImportPaymentsFromCsvAsync(Stream fileStream)
        {
            var errors = new List<string>();
            int successCount = 0;

            using (var reader = new StreamReader(fileStream))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<dynamic>();
                foreach (var record in records)
                {
                    try
                    {
                        string contractNumber = record.ContractNumber;
                        decimal amount = decimal.Parse(record.Amount);
                        DateTime paymentDate = DateTime.Parse(record.PaymentDate);
                        string receiptNumber = record.ReceiptNumber;

                        var contract = await _context.Contracts
                            .FirstOrDefaultAsync(c => c.ContractNumber == contractNumber);
                        if (contract == null)
                        {
                            errors.Add($"Договор {contractNumber} не найден");
                            continue;
                        }

                        var payment = new Payment
                        {
                            ContractId = contract.Id,
                            Amount = amount,
                            PaymentDate = paymentDate,
                            ReceiptNumber = receiptNumber,
                            Status = PaymentStatus.Pending,
                            Method = PaymentMethod.BankTransfer
                        };
                        _context.Payments.Add(payment);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add(ex.Message);
                    }
                }
                await _context.SaveChangesAsync();
            }
            return (successCount, errors);
        }
    }
}