using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Models
{
    public class MarketBill
    {
        public int Id { get; set; }
        public int TotalPrice { get; set; }
        public DateTime Date { get; set; }
        public virtual List<BillItem> Items { get; set; } = new List<BillItem>();
    }
}
