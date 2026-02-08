using DevExpress.Xpf.Grid.Printing;
using DevExpress.XtraCharts;
using DevExpress.XtraReports.Native.Data;
using Market.Models;
using Market.Reports;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Services
{
    public class PrintService
    {
        public PrintService()
        {
        }

        public void PrintBill(MarketBill marketBill)
        {
            BillReportModel reportData = new BillReportModel
            {
                BillId = marketBill.Id,
                TotalPrice = marketBill.TotalPrice,
                Date = marketBill.Date,
                Items = marketBill.Items.Select(item => new BillItemReportModel
                {
                    ItemName = item.ItemName,
                    Quantity = item.Quantity,
                    Price = item.Price
                }).ToList()
            };
            BillReport report = new BillReport();

            report.DataSource = new List<BillReportModel> { reportData };

            var window = new DevExpress.Xpf.Printing.DocumentPreviewWindow();

            window.PreviewControl.DocumentSource = report;

            report.CreateDocument();

            window.ShowDialog();
        }
    }
}
