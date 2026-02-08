using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Models
{
    public class MarketItem
    {
        public enum ItemStatus
        {
            InStock,
            Sold
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public int Price { get; set; }
        public ItemStatus Status { get; set; } = ItemStatus.InStock;
        public int StockQuantity { get; set; } = 0;
        public DateTime Date { get; set; }
    }
}
