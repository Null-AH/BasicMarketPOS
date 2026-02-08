using Microsoft.EntityFrameworkCore;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace Market.Data
{
    public class MarketDbContext : DbContext
    {
        public MarketDbContext(DbContextOptions<MarketDbContext> options)
    : base(options)
        {

        }
        public MarketDbContext()
        {
            
        }

        public DbSet<Market.Models.MarketItem> MarketItems { get; set; }
        public DbSet<Market.Models.MarketBill> MarketBills { get; set; }
        public DbSet<Market.Models.BillItem> BillItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\mssqllocaldb;Initial Catalog=MarketDB;Integrated Security=True;TrustServerCertificate=True;");
            }

            base.OnConfiguring(optionsBuilder);
        }
    }
}

