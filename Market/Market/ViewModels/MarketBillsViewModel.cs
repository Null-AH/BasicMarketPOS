using Market.Commands;
using Market.Models;
using Market.Services;
using Market.Stores;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text;
using System.Windows.Input;

namespace Market.ViewModels
{
    public class MarketBillsViewModel : BaseViewModel
    {
        private readonly BillStore _billStore;
        private MarketBill _selectedBill;
        private string _searchText;
        private PrintService _printService;
        public ICommand PrintCommand { get; set; }
        public ObservableCollection<MarketBill> MarketBills { get; set;  }
        public MarketBill SelectedBill
        {
            get { return _selectedBill; }
            set
            {
                _selectedBill = value;
                OnPropertyChanged(nameof(SelectedBill));
            }
        }
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                FilterData();
            }
        }

        public MarketBillsViewModel()
        {
            
        }
        public MarketBillsViewModel(BillStore billStore, PrintService printService)
        {
            _billStore = billStore;
            _printService = printService;

            if (_billStore.MarketBills.Count == 0)
            {
                _billStore.LoadData();
            }
            MarketBills = new ObservableCollection<MarketBill>();

            FilterData();
            _billStore.MarketBills.CollectionChanged += Market_CollectionChanged;
            PrintCommand = new RelayCommand(PrintBill, CanPrintBill);
        }

        private bool CanPrintBill(object obj)
        {
            return SelectedBill != null;
        }

        private void PrintBill(object obj)
        {
            _printService.PrintBill(SelectedBill);
        }

        private void Market_CollectionChanged(object ?sender, NotifyCollectionChangedEventArgs e)
        {
            FilterData();
        }

        private void FilterData()
        {

            if (MarketBills == null)
                return;

            var query = _billStore.MarketBills.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(b => b.Id.ToString().Contains(SearchText)).ToList();
            }
            MarketBills.Clear();
            
            foreach (var bill in query)
            {
                MarketBills.Add(bill);
            }

        }

    }
}
