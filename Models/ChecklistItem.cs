using System;
using System.ComponentModel;

namespace Trevit.Models
{
    public class ChecklistItem : INotifyPropertyChanged
    {
        private string _name;
        private bool _isChecked;
        private int _order;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnPropertyChanged(nameof(IsChecked));
                }
            }
        }

        public int Order
        {
            get => _order;
            set
            {
                if (_order != value)
                {
                    _order = value;
                    OnPropertyChanged(nameof(Order));
                }
            }
        }

        public ChecklistItem()
        {
        }

        public ChecklistItem(string name, bool isChecked = false, int order = 0)
        {
            Name = name;
            IsChecked = isChecked;
            Order = order;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ChecklistItem Clone()
        {
            return new ChecklistItem(Name, IsChecked, Order);
        }
    }
}