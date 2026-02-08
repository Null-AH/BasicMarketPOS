using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Models
{
    public class BillItem
    {
        public int Id { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public string SerialNumber { get; set; }
        public int Price { get; set; }
        public int BillId { get; set; }
        public MarketBill Bill { get; set; }
    }
}
