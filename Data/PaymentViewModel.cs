using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// The ViewModel class for the PaymentControl XAML
    /// </summary>
    public class PaymentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// The order object of this order
        /// </summary>
        private Order _order;

        /// <summary>
        /// Private backing field for the IsPaid property
        /// </summary>
        private bool _isPaid = true;

        /// <summary>
        /// Boolean value to see if the Paid amount is in full
        /// </summary>
        public bool IsPaid
        {
            get
            {
                return _isPaid;
            }
            set
            {
                _isPaid = value;
                InsufficientFunds = !_isPaid;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPaid)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InsufficientFunds)));
            }
        }

        /// <summary>
        /// Private backing field for the InsufficientFunds property
        /// </summary>
        private bool _insufficientFunds = false;

        /// <summary>
        /// A way for the "Insufficient Funds" text to show up in the Order Summary
        /// whenever the user enters less than the amount to pay
        /// </summary>
        public bool InsufficientFunds
        {
            get
            {
                return _insufficientFunds;
            }
            set
            {
                _insufficientFunds = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InsufficientFunds)));
            }
        }

        /// <summary>
        /// The subtotal for the order
        /// </summary>
        public decimal SubTotal { get; }

        /// <summary>
        /// The subtotal for the order
        /// </summary>
        public decimal Tax { get; }

        /// <summary>
        /// The subtotal for the order
        /// </summary>
        public decimal Total { get; }

        /// <summary>
        /// Private backing field for the Paid property
        /// </summary>
        private decimal _paid;

        /// <summary>
        /// The Payment amount the user is supposed to pay
        /// </summary>
        public decimal Paid
        {
            get
            {
                return _paid;
            }
            set
            {
                if(value < Total)
                {
                    IsPaid = false;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Paid)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Change)));
                    throw new ArgumentException("Insufficient Funds");
                }

                _paid = value;
                _change = _paid - Total;
                IsPaid = true;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Paid)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Change)));
            }
        }

        /// <summary>
        /// The change for the order
        /// </summary>
        private decimal _change;

        /// <summary>
        /// Gets the change for the order
        /// </summary>
        public decimal Change
        {
            get => _change;
        }

        /// <summary>
        /// Returns a Receipt of the order
        /// </summary>
        public string Receipt
        {
            get
            {
                try
                {
                    StringBuilder receipt = new();
                    receipt.AppendLine($"Order Number: {_order.Number}");
                    receipt.AppendLine($"{_order.PlacedAt}");
                    receipt.AppendLine();

                    foreach(IMenuItem item in _order)
                    {
                        receipt.AppendLine($"{item.Name}    {item.Price:C}");
                        foreach (string prepItem in item.PreparationInformation)
                        {
                            receipt.AppendLine("    " +prepItem);
                        }

                        receipt.AppendLine();
                    }

                    receipt.AppendLine($"SubTotal: {SubTotal:C}");
                    receipt.AppendLine($"Tax: {Tax:C}");
                    receipt.AppendLine($"Total: {Total:C}");
                    receipt.AppendLine();
                    receipt.AppendLine($"Paid: {Paid:C}");
                    receipt.AppendLine($"Change: {Change:C}");
                    receipt.AppendLine("---------------------------------------------------");
                    receipt.AppendLine();

                    return receipt.ToString();
                }
                catch (Exception e)
                {
                    throw new ArgumentException($"An error occurred: {e}");
                }
            }
        }

        /// <summary>
        /// Constructor for a PaymentViewModel
        /// </summary>
        /// <param name="order">Order that is passed into the constructor</param>
        public PaymentViewModel(Order order)
        {
            SubTotal = order.SubTotal;
            Tax = order.Tax;
            Total = order.Total;
            _paid = Total;
            _order = order;
        }
    }
}
