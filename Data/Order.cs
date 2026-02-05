using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// A class that allows an order to be created that handles multiple different menu items
    /// </summary>
    public class Order : ICollection<IMenuItem>, INotifyCollectionChanged, INotifyPropertyChanged
    {
        /// <summary>
        /// Readonly private field that keeps track of what is in a order
        /// </summary>
        private List<IMenuItem> _order;

        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        public event PropertyChangedEventHandler? PropertyChanged;
        
        /// <summary>
        /// For the tests to work we need to set the static variable of _lastNumUsed
        /// This is only used in the test cases so that there is no overlap
        /// </summary>
        public static void ResetLastNumUsed()
        {
            _lastNumUsed = 0;
        }

        /// <summary>
        /// Static variable to keep track of which order is currently being viewed/edited
        /// </summary>
        public static int _lastNumUsed = 0;

        /// <summary>
        /// private readonly variable to store the date/time while using the program
        /// </summary>
        private readonly DateTime _placedAt;

        /// <summary>
        /// The current order number
        /// </summary>
        public int Number { get; } = ++_lastNumUsed;

        /// <summary>
        /// Public property to get the date/time of the current order
        /// </summary>
        public DateTime PlacedAt
        {
            get => _placedAt;
            init
            {
                _placedAt = value;
            }
        }

        /// <summary>
        /// The sub-total of the order
        /// </summary>
        public decimal SubTotal
        {
            get
            {
                decimal total = 0;
                foreach(IMenuItem item in _order)
                {
                    total += item.Price;
                }
                return Math.Round(total, 2);
            }
        }

        /// <summary>
        /// Private variable for TaxRate property
        /// </summary>
        private decimal _taxRate;

        /// <summary>
        /// The current tax rate
        /// </summary>
        public decimal TaxRate
        {
            get => _taxRate;
            set
            {
                if (_taxRate != value)
                {
                    _taxRate = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubTotal)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tax)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TaxRate)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Total)));
                }
            }
        }

        /// <summary>
        /// The tax for the order
        /// </summary>
        public decimal Tax => Math.Round(TaxRate * SubTotal, 2);

        /// <summary>
        /// The total charged for the order
        /// </summary>
        public decimal Total => Math.Round(SubTotal + Tax, 2);

        /// <summary>
        /// Public constructor for an order
        /// </summary>
        public Order()
        {
            _order = new List<IMenuItem>();
            TaxRate = 0.0915m;
            PlacedAt = DateTime.Now;
        }

        /// <summary>
        /// The number of menu items in the order
        /// </summary>
        public int Count => _order.Count;

        /// <summary>
        /// Whether or not the order is readonly
        /// </summary>
        public bool IsReadOnly => false;

        /// <summary>
        /// Adds a menu item to the order
        /// </summary>
        /// <param name="item">Menu item to add</param>
        public void Add(IMenuItem item)
        {
            _order.Add(item);

            if (item is INotifyPropertyChanged notifyItem)
            {
                notifyItem.PropertyChanged += ItemPropertyChanged;
            }

            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubTotal)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tax)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TaxRate)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Total)));
        }

        /// <summary>
        /// Can notify that this menu item is changing
        /// </summary>
        /// <param name="sender">Sending Object</param>
        /// <param name="e">Property name</param>
        private void ItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IMenuItem.Price))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubTotal)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tax)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TaxRate)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Total)));
            }
        }

        /// <summary>
        /// Clears the order
        /// </summary>
        public void Clear()
        {
            _order.Clear();

            foreach (IMenuItem item in _order)
            {
                item.PropertyChanged -= ItemPropertyChanged;
            }

            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubTotal)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tax)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TaxRate)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Total)));

        }

        /// <summary>
        /// Whether or not the order contains the menu item
        /// </summary>
        /// <param name="item">Item to check</param>
        /// <returns>True if the item was found, false otherwise</returns>
        public bool Contains(IMenuItem item)
        {
            return _order.Contains(item);
        }

        /// <summary>
        /// Copies the menu items to the current order
        /// </summary>
        /// <param name="menuItems">The menu items to copy</param>
        /// <param name="arrayIndex">The index to where the menu items should be copied to</param>
        public void CopyTo(IMenuItem[] menuItems, int arrayIndex)
        {
            _order.CopyTo(menuItems, arrayIndex);
        }
        
        /// <summary>
        /// Removes a certain item from the order
        /// </summary>
        /// <param name="item">Item to remove</param>
        /// <returns>Whether or not the item was removed</returns>
        bool ICollection<IMenuItem>.Remove(IMenuItem item)
        {
            bool removed = false;
            int index = -1;

            for(int i = 0; i < _order.Count; i++)
            {
                if (_order[i].Equals(item))
                {
                    index = i;
                    removed = ((ICollection<IMenuItem>)_order).Remove(item);
                    item.PropertyChanged -= ItemPropertyChanged;
                }
            }

            if (removed)
            {
                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, index));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubTotal)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tax)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TaxRate)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Total)));
            }

            return removed;
        }

        /// <summary>
        /// Enumerator method for the order
        /// </summary>
        /// <returns>A list of items in the order</returns>
        public IEnumerator<IMenuItem> GetEnumerator()
        {
            return _order.GetEnumerator();
        }

        /// <summary>
        /// Interface necessity for the order
        /// </summary>
        /// <returns>The GetEnumerator for this order</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _order.GetEnumerator();
        }
    }
}
