using Market.Data;
using Market.Models;
using Market.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Data;

namespace Market.ViewModels
{
    public class InventoryViewModel : BaseViewModel
    {
        private readonly InventoryStore _inventoryStore;
        private string _searchedText;
        public InventoryViewModel(InventoryStore inventoryStore)
        {
            _inventoryStore = inventoryStore;

            if(_inventoryStore.AllItems.Count == 0)
            {
                _inventoryStore.LoadData();
            }
        }
        public ObservableCollection<MarketItem> AllItems => _inventoryStore.AllItems;

        public string Search
        {
            get => _searchedText;
            set
            {
                _searchedText = value;
                OnPropertyChanged(nameof(Search));
                Filter();
            }
        }
        private void Filter()
        {
            if(AllItems.Count == 0) return;
            AllItems.Clear();

            var query = AllItems.AsEnumerable();
            if (!string.IsNullOrEmpty(Search))
            {
                var term = Search.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(term))
                             .OrderByDescending(x => x.Name.ToLower().StartsWith(term))
                             .ThenBy(x => x.Name);
            }
            else
                return;
            foreach (var item in query)
            {
                AllItems.Add(item);
            }


        }

        public InventoryViewModel()
        {
            
        }



    }
}
