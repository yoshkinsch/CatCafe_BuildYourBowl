using BuildYourBowl.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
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

namespace BuildYourBowl.PointOfSale
{
    /// <summary>
    /// Interaction logic for CountBox.xaml
    /// </summary>
    public partial class CountBox : UserControl
    {
        public CountBox()
        {
            InitializeComponent();
            DataContextChanged += CountBox_DataContextChanged;
        }

        /// <summary>
        /// An event handler that is added onto the DataContextChanged Event
        /// Mainly used to display Nuggets, Bites, or Sliders depending on the Kids Meal
        /// </summary>
        /// <param name="sender">Sending Objects</param>
        /// <param name="e">EventArgs</param>
        private void CountBox_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            ChangeItemsNames();
        }

        /// <summary>
        /// Changes the TypeItems text to certain names depending on the Kids Meal
        /// </summary>
        private void ChangeItemsNames()
        {
            if (DataContext != null)
            {
                if (DataContext is ChickenNuggetsMeal)
                {
                    TypeItems.Text = "Nuggets";
                }
                else if (DataContext is CornDogBitesMeal)
                {
                    TypeItems.Text = "Bites";
                }
                else if (DataContext is SlidersMeal)
                {
                    TypeItems.Text = "Sliders";
                }
            }
        }

        /// <summary>
        /// Dependency Property for a Kids Meal's Count Property
        /// </summary>
        public static readonly DependencyProperty CountProperty = DependencyProperty.Register(nameof(Count), typeof(uint), typeof(CountBox), new PropertyMetadata(1u));

        /// <summary>
        /// Property for the Count of a KidsMeal
        /// </summary>
        public uint Count
        {
            get
            {
                return (uint)GetValue(CountProperty);
            }
            set
            {
                SetValue(CountProperty, value);
            }
        }

        /// <summary>
        /// The increment button's click when a increment in the count is supposed to occurr
        /// </summary>
        /// <param name="sender">Object sent</param>
        /// <param name="e">RoutedEventArgs</param>
        private void HandleIncrement(object sender, RoutedEventArgs e)
        {
            if (Count < uint.MaxValue)
            {
                Count++;
            }
        }

        /// <summary>
        /// The decrement button's click when a decrement in the count is supposed to occurr
        /// </summary>
        /// <param name="sender">Object sent</param>
        /// <param name="e">RoutedEventArgs</param>
        private void HandleDecrement(object sender, RoutedEventArgs e)
        {
            if (Count > 0)
            {
                Count--;
            }
        }
    }
}
