using Market.Commands;
using Market.Data;
using Market.Models;
using Market.Services;
using Market.Stores;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Market.ViewModels
{
    public class MarketViewModel : BaseViewModel
    {
        private readonly InventoryStore _inventoryStore;
        private readonly BillStore _billStore;
        private readonly PrintService _printService;

        private MarketItem _selectedMarketItem;
        private MarketItem _selectedCartItem;
        
        private string _searchText;
        private int _quantityToAdd = 1;
        
        private int _totalPrice;
        public ICommand AddToCartCommand { get; set; }
        public ICommand CheckoutCommand { get; set; }

        public ObservableCollection<MarketItem> MarketItems { get; set; }
        public ObservableCollection<MarketItem> CartItems { get; set; }

        public MarketItem SelectedMarketItem { get { return _selectedMarketItem; }
            set
            {
                _selectedMarketItem = value;
                OnPropertyChanged(nameof(SelectedMarketItem));
                QuantityToAdd = 1;
            }
        }

        public MarketItem SelectedCartItem{ get { return _selectedCartItem; }
            set
            {
                _selectedCartItem = value;
                OnPropertyChanged(nameof(SelectedCartItem));
            }
        }

        public string SearchText { get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                FilterData();
            }
        }

        public int TotalPrice
        {
            get => _totalPrice;
            set
            {
                _totalPrice = value;
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public MarketViewModel()
        {
            
        }
        public MarketViewModel(InventoryStore inventory,BillStore bill,PrintService printService)
        {
            _billStore = bill;
            _inventoryStore = inventory;  
            _printService = printService;

            MarketItems = new ObservableCollection<MarketItem>();
            CartItems = new ObservableCollection<MarketItem>();

            AddToCartCommand = new RelayCommand(AddToCart, CanAddToCart);
            CheckoutCommand = new RelayCommand(Checkout, CanCheckout);
        }

        private void LoadData()
        {
            _inventoryStore.LoadData();
            FilterData();
        }

        private void FilterData()
        {
            if (_inventoryStore.AllItems == null) return;

            MarketItems.Clear();
            var query = _inventoryStore.AllItems.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string term = SearchText.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(term))
                             .OrderByDescending(x => x.Name.ToLower().StartsWith(term))
                             .ThenBy(x => x.Name);
            }
            else
                return;

            foreach (var item in query)
            {
                MarketItems.Add(item);
            }
        }
        public bool CanCheckout(object parameter)
        {
            return CartItems.Any();
        }

        public void Checkout(object parameter)
        {
            var bill = new MarketBill
            {
                Date = DateTime.Now,
                TotalPrice = TotalPrice
            };
            foreach (var cartItem in CartItems)
            {
                var item = _inventoryStore.AllItems.FirstOrDefault(x => x.Id == cartItem.Id);

                if (item != null)
                {
                    if(item.StockQuantity <= 0)
                    {
                        item.Status = MarketItem.ItemStatus.Sold;
                    }
                    item.Date = DateTime.Now;

                    bill.Items.Add(new BillItem
                    {
                        ItemName = item.Name,
                        SerialNumber = item.SerialNumber,
                        Price = item.Price,
                        Quantity = cartItem.StockQuantity
                    });
                }
            }

            _billStore.Add(bill);

            _inventoryStore.SaveChanges();
            _billStore.SaveChanges();

            TotalPrice = 0;
            CartItems.Clear();
            _printService.PrintBill(bill);
            LoadData();
        }
        public int QuantityToAdd
        {
            get => _quantityToAdd;
            set
            {
                _quantityToAdd = value;
                OnPropertyChanged(nameof(QuantityToAdd));
            }
        }

        bool CanAddToCart(object parameter)
        {
            return SelectedMarketItem != null &&
                   QuantityToAdd > 0 &&
                   QuantityToAdd <= SelectedMarketItem.StockQuantity;
        }

        void AddToCart(object parameter)
        {
            if (SelectedMarketItem == null) return;

            var existingCartItem = CartItems.FirstOrDefault(x => x.Id == SelectedMarketItem.Id);

            if (existingCartItem != null)
                existingCartItem.StockQuantity += QuantityToAdd;
            
            else
            {
                CartItems.Add(new MarketItem
                {
                    Id = SelectedMarketItem.Id,
                    Name = SelectedMarketItem.Name,
                    SerialNumber = SelectedMarketItem.SerialNumber,
                    Price = SelectedMarketItem.Price,
                    Status = SelectedMarketItem.Status,
                    Date = SelectedMarketItem.Date,
                    StockQuantity = QuantityToAdd
                });
            }

            SelectedMarketItem.StockQuantity -= QuantityToAdd;
            TotalPrice += SelectedMarketItem.Price*QuantityToAdd ;

            if (SelectedMarketItem.StockQuantity <= 0)
            {
                MarketItems.Remove(SelectedMarketItem);
            }
            QuantityToAdd = 1;
        }


    }
}