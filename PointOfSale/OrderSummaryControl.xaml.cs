using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BuildYourBowl.Data;

namespace BuildYourBowl.PointOfSale
{
    /// <summary>
    /// Interaction logic for OrderSummaryControl.xaml
    /// </summary>
    public partial class OrderSummaryControl : UserControl
    {
        public event EventHandler<CustomEventArgs>? EditMenuChange;
        public event EventHandler<CustomEventArgs>? RemoveMenuChange;

        public OrderSummaryControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Removes a specific MenuItem on the order
        /// </summary>
        /// <param name="sender">Button that is sending the IMenuItem object</param>
        /// <param name="e">Event args</param>
        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is Order order)
            {
                if (sender is Button b && b.DataContext is IMenuItem itemToRemove)
                {
                    ((ICollection<IMenuItem>)order).Remove(itemToRemove);
                    RemoveMenuChange?.Invoke(this, new CustomEventArgs(itemToRemove));
                }
            }
        }

        /// <summary>
        /// Removes a specific MenuItem on the order
        /// </summary>
        /// <param name="sender">Button that is sending the IMenuItem object</param>
        /// <param name="e">Event args</param>
        private void EditItem_Click(object sender, RoutedEventArgs e)
        {

            if (DataContext is Order order)
            {
                if (sender is Button b && b.DataContext is IMenuItem itemToEdit)
                {
                    EditMenuChange?.Invoke(this, new CustomEventArgs(itemToEdit));
                }
            }
        }
    }
}
