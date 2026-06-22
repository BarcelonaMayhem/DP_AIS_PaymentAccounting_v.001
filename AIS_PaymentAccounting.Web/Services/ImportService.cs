using System.Globalization;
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
            {
                // Читаем первую строку (заголовки)
                string headerLine = await reader.ReadLineAsync();
                if (string.IsNullOrEmpty(headerLine))
                {
                    errors.Add("Файл пуст");
                    return (0, errors);
                }

                var headers = headerLine.Split(',');

                // Находим индексы нужных колонок
                int contractIndex = -1;
                int amountIndex = -1;
                int dateIndex = -1;
                int receiptIndex = -1;

                for (int i = 0; i < headers.Length; i++)
                {
                    string header = headers[i].Trim().ToLower();
                    if (header == "contractnumber") contractIndex = i;
                    if (header == "amount") amountIndex = i;
                    if (header == "paymentdate") dateIndex = i;
                    if (header == "receiptnumber") receiptIndex = i;
                }

                if (contractIndex == -1 || amountIndex == -1 || dateIndex == -1)
                {
                    errors.Add("CSV файл должен содержать колонки: ContractNumber, Amount, PaymentDate");
                    return (0, errors);
                }

                // Читаем остальные строки
                string line;
                int rowNumber = 1;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    rowNumber++;
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var values = line.Split(',');

                    try
                    {
                        // Получаем значения по индексам
                        string contractNumber = contractIndex < values.Length ? values[contractIndex].Trim() : "";
                        string amountStr = amountIndex < values.Length ? values[amountIndex].Trim() : "";
                        string paymentDateStr = dateIndex < values.Length ? values[dateIndex].Trim() : "";
                        string receiptNumber = receiptIndex >= 0 && receiptIndex < values.Length ? values[receiptIndex].Trim() : "";

                        // Проверка обязательных полей
                        if (string.IsNullOrEmpty(contractNumber))
                        {
                            errors.Add($"Строка {rowNumber}: пропущен номер договора");
                            continue;
                        }

                        if (!decimal.TryParse(amountStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
                        {
                            errors.Add($"Строка {rowNumber}: неверный формат суммы '{amountStr}'");
                            continue;
                        }

                        if (!DateTime.TryParse(paymentDateStr, out DateTime paymentDate))
                        {
                            errors.Add($"Строка {rowNumber}: неверный формат даты '{paymentDateStr}'");
                            continue;
                        }

                        // Находим договор по номеру
                        var contract = await _context.Contracts
                            .FirstOrDefaultAsync(c => c.ContractNumber == contractNumber);

                        if (contract == null)
                        {
                            errors.Add($"Строка {rowNumber}: договор '{contractNumber}' не найден");
                            continue;
                        }

                        // Создаем платеж
                        var payment = new Payment
                        {
                            ContractId = contract.Id,
                            Amount = amount,
                            PaymentDate = paymentDate,
                            ReceiptNumber = receiptNumber,
                            Status = PaymentStatus.Pending,
                            Method = PaymentMethod.BankTransfer,
                            Comment = $"Импортировано из CSV {DateTime.Now:yyyy-MM-dd HH:mm}"
                        };

                        _context.Payments.Add(payment);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Строка {rowNumber}: {ex.Message}");
                    }
                }

                if (successCount > 0)
                    await _context.SaveChangesAsync();
            }

            return (successCount, errors);
        }
    }
}