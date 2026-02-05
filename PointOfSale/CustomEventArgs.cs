using BuildYourBowl.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BuildYourBowl.PointOfSale
{
    /// <summary>
    /// Custom EventArgs for the PointOfSale project
    /// </summary>
    public class CustomEventArgs : RoutedEventArgs
    {
        /// <summary>
        /// The menu item that is being shown/handled currently
        /// </summary>
        public IMenuItem MenuItem { get; private set; }

        public CustomEventArgs(IMenuItem menuItem)
        {
            MenuItem = menuItem;
        }
    }
}
