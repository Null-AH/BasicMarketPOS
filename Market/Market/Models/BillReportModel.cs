using System;
using System.Collections.Generic;

namespace Market.Models
{
    public class BillReportModel
    {
        public int BillId { get; set; }
        public DateTime Date { get; set; }
        public int TotalPrice { get; set; }

        public List<BillItemReportModel> Items { get; set; }
    }

    public class BillItemReportModel
    {
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
        public int LineTotal => Quantity * Price; 
    }
}