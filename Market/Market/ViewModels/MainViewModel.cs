using Market.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Market.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private object _currentView;
        private MarketViewModel _marketVM;
        private InventoryViewModel _inventoryVM;
        private MarketBillsViewModel _billVM;

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        // 3. The Command the RadioButtons "talk" to
        public ICommand NavigateCommand { get; }

        public MainViewModel(MarketViewModel marketVm,InventoryViewModel inventoryVm,MarketBillsViewModel billsVm)
        {
            _marketVM = marketVm;
            _inventoryVM = inventoryVm;
            _billVM = billsVm;

            CurrentView = _marketVM;

            NavigateCommand = new RelayCommand(o =>
            {
                string destination = o as string;

                if (destination == "Market") CurrentView = _marketVM;
                else if (destination == "Inventory") CurrentView = _inventoryVM;
                else if (destination == "Bills") CurrentView = _billVM;
            });
        }
    }
}
