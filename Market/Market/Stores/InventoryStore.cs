using Market.Data;
using Market.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Market.Services
{

    public class InventoryStore
    {
        private readonly MarketDbContext _context;
        public ObservableCollection<MarketItem> AllItems { get; set; }

        public InventoryStore(MarketDbContext context)
        {
            _context = context;
            AllItems = new ObservableCollection<MarketItem>();
            LoadData();
        }
        public void LoadData()
        {
            var query = _context.MarketItems.ToList();

            AllItems.Clear();
            foreach (var item in query)
            {
                AllItems.Add(item);
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
