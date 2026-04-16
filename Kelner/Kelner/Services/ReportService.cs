using Kelner.Models;
using System.Text;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Kelner.Services
{
    public class ReportService
    {
        private readonly DataService _dataService;

        public ReportService(DataService dataService)
        {
            _dataService = dataService;
        }

        public string GenerateReceipt(Order order)
        {
            var sb = new StringBuilder();
            sb.AppendLine("???????????????????????????????????");
            sb.AppendLine("           RACHUNEK PRZYJÊCIA");
            sb.AppendLine("???????????????????????????????????");
            sb.AppendLine($"Data: {order.CompletedAt:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Numer stolika: {order.TableNumber}");
            sb.AppendLine($"ID zamówienia: {order.Id}");
            sb.AppendLine("???????????????????????????????????");

            foreach (var item in order.Items)
            {
                sb.AppendLine($"{item.MenuItemName}");
                sb.AppendLine($"  {item.Quantity}x {item.UnitPrice:F2} z³ = {item.SubTotal:F2} z³");

                if (item.SelectedModifiers.Any())
                {
                    foreach (var modifier in item.SelectedModifiers)
                    {
                        sb.AppendLine($"  + {modifier.Name}: {modifier.PriceAdjustment:F2} z³");
                    }
                }
            }

            sb.AppendLine("???????????????????????????????????");
            sb.AppendLine($"Razem netto:        {order.NetTotal:F2} z³");
            sb.AppendLine($"VAT (8%):           {order.VatAmount:F2} z³");
            sb.AppendLine($"Razem brutto:       {order.GrossTotal:F2} z³");
            sb.AppendLine("???????????????????????????????????");
            sb.AppendLine($"Metoda p³atnoœci: {order.PaymentMethod}");
            sb.AppendLine("???????????????????????????????????");
            sb.AppendLine("       Dziêkujemy za wizytê!");
            sb.AppendLine("???????????????????????????????????");

            return sb.ToString();
        }

        public void SaveReceipt(Order order)
        {
            var receiptDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kelner", "Receipts");
            if (!Directory.Exists(receiptDirectory))
            {
                Directory.CreateDirectory(receiptDirectory);
            }

            var fileName = $"Receipt_{order.Id}_{order.CompletedAt:yyyyMMdd_HHmmss}.txt";
            var filePath = Path.Combine(receiptDirectory, fileName);
            var content = GenerateReceipt(order);
            File.WriteAllText(filePath, content);
        }

        public string GenerateDailyReportCsv(DateTime date)
        {
            var orders = _dataService.GetOrdersByDate(date)
                .Where(o => o.Status == OrderStatus.Paid)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine("Numer zamówienia,Numer stolika,Liczba pozycji,Wartoœæ netto,VAT,Wartoœæ brutto,Metoda p³atnoœci,Data/Czas");

            foreach (var order in orders)
            {
                sb.AppendLine($"\"{order.Id}\",{order.TableNumber},{order.Items.Count},{order.NetTotal:F2},{order.VatAmount:F2},{order.GrossTotal:F2},{order.PaymentMethod},{order.CompletedAt:yyyy-MM-dd HH:mm:ss}");
            }

            sb.AppendLine();
            sb.AppendLine($"PODSUMOWANIE ZA DZIEÑ: {date:yyyy-MM-dd}");
            sb.AppendLine($"Liczba zamówieñ,{orders.Count}");
            sb.AppendLine($"Razem netto,{orders.Sum(o => o.NetTotal):F2}");
            sb.AppendLine($"Razem VAT,{orders.Sum(o => o.VatAmount):F2}");
            sb.AppendLine($"Razem brutto,{orders.Sum(o => o.GrossTotal):F2}");

            return sb.ToString();
        }

        public void ExportDailyReportCsv(DateTime date)
        {
            var reportDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kelner", "Reports");
            if (!Directory.Exists(reportDirectory))
            {
                Directory.CreateDirectory(reportDirectory);
            }

            var fileName = $"Daily_Report_{date:yyyyMMdd}.csv";
            var filePath = Path.Combine(reportDirectory, fileName);
            var content = GenerateDailyReportCsv(date);
            File.WriteAllText(filePath, content, Encoding.UTF8);
        }
    }
}
