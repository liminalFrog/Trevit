using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Linq;
using Autodesk.Revit.DB;

namespace Trevit
{
    public partial class ChecklistWindow : Window
    {
        private ObservableCollection<ChecklistItem> _items;
        private Document _document;

        public ChecklistWindow(ObservableCollection<ChecklistItem> items, Document document)
        {
            InitializeComponent();
            _items = items;
            _document = document;

            ChecklistGrid.DataContext = _items;
            UpdateItemCount();

            // Subscribe to collection changes
            _items.CollectionChanged += (s, e) => UpdateItemCount();
        }

        public void RefreshItems(ObservableCollection<ChecklistItem> newItems)
        {
            _items.Clear();
            foreach (var item in newItems.OrderBy(x => x.Order))
            {
                _items.Add(item);
            }
            UpdateItemCount();
        }

        private void UpdateItemCount()
        {
            var total = _items.Count;
            var completed = _items.Count(x => x.IsChecked);
            ItemCountText.Text = $"{completed}/{total} items completed";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var newItem = new ChecklistItem
            {
                Description = "New Item",
                Order = _items.Count > 0 ? _items.Max(x => x.Order) + 1 : 1
            };
            _items.Add(newItem);
            ChecklistGrid.SelectedItem = newItem;
            StatusText.Text = "New item added";
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ChecklistGrid.SelectedItem is ChecklistItem selectedItem)
            {
                _items.Remove(selectedItem);
                ReorderItems();
                StatusText.Text = "Item deleted";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ChecklistManager.Instance.SaveChecklistToProject(_document, _items);
            StatusText.Text = "Checklist saved to project";
        }

        private void MoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext as ChecklistItem;
            if (item != null)
            {
                MoveItemUp(item);
            }
        }

        private void MoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext as ChecklistItem;
            if (item != null)
            {
                MoveItemDown(item);
            }
        }

        private void MoveItemUp(ChecklistItem item)
        {
            var currentIndex = _items.IndexOf(item);
            if (currentIndex > 0)
            {
                _items.Move(currentIndex, currentIndex - 1);
                ReorderItems();
                StatusText.Text = "Item moved up";
            }
        }

        private void MoveItemDown(ChecklistItem item)
        {
            var currentIndex = _items.IndexOf(item);
            if (currentIndex < _items.Count - 1)
            {
                _items.Move(currentIndex, currentIndex + 1);
                ReorderItems();
                StatusText.Text = "Item moved down";
            }
        }

        private void ReorderItems()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].Order = i + 1;
            }
        }

        private void ChecklistGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ChecklistGrid.SelectedItem is ChecklistItem selectedItem)
            {
                // Enable editing mode for the description column
                var cellInfo = ChecklistGrid.CurrentCell;
                if (cellInfo.Column.Header.ToString() == "Description")
                {
                    ChecklistGrid.BeginEdit();
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            // Auto-save when closing
            ChecklistManager.Instance.SaveChecklistToProject(_document, _items);
            base.OnClosed(e);
        }
    }
}
