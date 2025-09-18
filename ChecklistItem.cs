using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Trevit
{
    public class ChecklistItem : INotifyPropertyChanged
    {
        private bool _isChecked;
        private string _description;
        private int _order;

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }

        public ChecklistItem()
        {
            Description = "New Item";
            IsChecked = false;
            Order = 0;
        }

        public ChecklistItem(string description, bool isChecked = false, int order = 0)
        {
            Description = description;
            IsChecked = isChecked;
            Order = order;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
