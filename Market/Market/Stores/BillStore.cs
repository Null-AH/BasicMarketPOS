using Market.Data;
using Market.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Market.Stores
{
    public class BillStore
    {
        private MarketDbContext _context;
        public ObservableCollection<MarketBill> MarketBills { get; set; }
        public BillStore(MarketDbContext context)
        {
            _context = context;
            MarketBills = new ObservableCollection<MarketBill>();
        }

        public void LoadData()
        {
            var query = _context.MarketBills.OrderByDescending(x=>x.Date).Include(i => i.Items).ToList();
            MarketBills.Clear();
            
            foreach (var bill in query)
            {
                MarketBills.Add(bill);
            }
        }

        public void Add(MarketBill bill)
        {
            _context.MarketBills.Add(bill);
            MarketBills.Add(bill);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

    }
}
