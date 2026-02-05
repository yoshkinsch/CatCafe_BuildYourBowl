using BuildYourBowl.Data;
using System.Collections.ObjectModel;
using System.Text;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new Order() { TaxRate = (decimal)0.0915 };
            _displays = new UIElement[] { MenuDisplay, BeansDisplay, FriesDisplay, CornDisplay, EntreeDisplay, AguaFrescaDisplay, HorchataDisplay, MilkDisplay, KidsMenuDisplay, PaymentDisplay };

            MenuDisplay.MenuItemEvent += HandleMenuClick;

            orderSummary.EditMenuChange += HandleEditItemClick;
            orderSummary.RemoveMenuChange += HandleRemoveItemClick;
        }

        /// <summary>
        /// A private field that holds every display in the main window
        /// (Mainly used below so code is not so messy)
        /// </summary>
        private static UIElement[]? _displays;

        /// <summary>
        /// Handles the display for a certain menu item in the order summary
        /// </summary>
        /// <param name="sender">Object sending</param>
        /// <param name="e">IMenuItem being edited</param>
        private void HandleRemoveItemClick(object? sender, CustomEventArgs e)
        {
            DisplayOnlyMenu();
        }

        /// <summary>
        /// Handles the display for a certain menu item in the order summary
        /// </summary>
        /// <param name="sender">Object sending</param>
        /// <param name="e">IMenuItem being edited</param>
        private void HandleEditItemClick(object? sender, CustomEventArgs e)
        {
            switch (e.MenuItem)
            {
                case Fries fries:
                    FriesDisplay.DataContext = fries;
                    DisplayOnlyMenuItem(FriesDisplay);
                    break;
                case RefriedBeans beans:
                    BeansDisplay.DataContext = beans;
                    DisplayOnlyMenuItem(BeansDisplay);
                    break;
                case StreetCorn corn:
                    CornDisplay.DataContext = corn;
                    DisplayOnlyMenuItem(CornDisplay);
                    break;
                case Entree entree:
                    EntreeDisplay.DataContext = entree;
                    EntreeDisplay.LoadChoices();

                    DisplayOnlyMenuItem(EntreeDisplay);
                    break;
                case AguaFresca agua:
                    AguaFrescaDisplay.DataContext = agua;
                    DisplayOnlyMenuItem(AguaFrescaDisplay);
                    break;
                case Horchata horchata:
                    HorchataDisplay.DataContext = horchata;
                    DisplayOnlyMenuItem(HorchataDisplay);
                    break;
                case Milk milk:
                    MilkDisplay.DataContext = milk;
                    DisplayOnlyMenuItem(MilkDisplay);
                    break;
                case KidsMeal kidsMeal:
                    KidsMenuDisplay.DataContext = kidsMeal;

                    foreach (RadioButton radioButton in KidsMenuDisplay.SideOptions.Children)
                    {
                        if (radioButton.Content.ToString() == kidsMeal.SideChoice.Name)
                        {
                            radioButton.IsChecked = false;
                            radioButton.IsChecked = true;
                        }
                    }

                    foreach (RadioButton radioButton in KidsMenuDisplay.DrinkOptions.Children)
                    {
                        if (radioButton.Content.ToString() == kidsMeal.DrinkChoice.Name)
                        {
                            radioButton.IsChecked = false;
                            radioButton.IsChecked = true;
                        }
                    }

                    if (kidsMeal is SlidersMeal)
                    {
                        KidsMenuDisplay.AmericanCheeseDisplay.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        KidsMenuDisplay.AmericanCheeseDisplay.Visibility = Visibility.Hidden;
                    }

                    DisplayOnlyMenuItem(KidsMenuDisplay);
                    break;
            }
        }

        /// <summary>
        /// A method to only display the menu item that needs to be displayed and hide any others
        /// </summary>
        /// <param name="itemToDisplay">The menu item options to display</param>
        private void DisplayOnlyMenuItem(UIElement itemToDisplay)
        {
            itemToDisplay.Visibility = Visibility.Visible;
            foreach(UIElement display in _displays!) //_displays should not be null here no matter what
            {
                if (display != itemToDisplay)
                {
                    display.Visibility = Visibility.Hidden;
                }
            }
        }

        /// <summary>
        /// Cancels the current order (erases all items in the order and the prices - also increases the number count)
        /// </summary>
        /// <param name="sender">Cancel Order Button</param>
        /// <param name="e">Event Args</param>
        private void CancelOrder(object sender, RoutedEventArgs e)
        {
            DataContext = new Order() { TaxRate = (decimal)0.0915 };

            DisplayOnlyMenu();
        }

        /// <summary>
        /// Back to menu button - takes a user back to the main menu
        /// </summary>
        /// <param name="sender">Back to menu button</param>
        /// <param name="e">Event Args</param>
        private void BacktoMenu(object sender, RoutedEventArgs e)
        {
            DisplayOnlyMenu();
        }

        /// <summary>
        /// Displays the PaymentViewContorl
        /// </summary>
        /// <param name="sender">Button sending</param>
        /// <param name="e">Event Args</param>
        private void CompleteOrder(object sender, RoutedEventArgs e)
        {
            if( DataContext is Order order)
            {
                PaymentDisplay.DataContext = new PaymentViewModel(order);
            }
            DisplayOnlyMenuItem(PaymentDisplay);
        }

        /// <summary>
        /// Resets an order from any class (mainly the PaymentControl class)
        /// </summary>
        public void ResetOrder()
        {
            DataContext = new Order() { TaxRate = (decimal)0.0915 };
            DisplayOnlyMenu();
        }

        /// <summary>
        /// Handles a Menu click on the main window
        /// </summary>
        /// <param name="sender">The sender object that we can take its datacontext from</param>
        /// <param name="e">Which user control is being used</param>
        private void HandleMenuClick(object? sender, CustomEventArgs e)
        {
            switch (e.MenuItem)
            {
                case Fries:
                    FriesDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    FriesDisplay.DataContext = e.MenuItem;
                    break;
                case RefriedBeans:
                    BeansDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    BeansDisplay.DataContext = e.MenuItem;
                    break;
                case StreetCorn:
                    CornDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    CornDisplay.DataContext = e.MenuItem;
                    break;
                case Entree:
                    EntreeDisplay.DataContext = e.MenuItem;
                    EntreeDisplay.LoadChoices();

                    EntreeDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    break;
                case AguaFresca:
                    AguaFrescaDisplay.DataContext = e.MenuItem;
                    AguaFrescaDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    break;
                case Horchata:
                    HorchataDisplay.DataContext = e.MenuItem;
                    HorchataDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    break;
                case Milk:
                    MilkDisplay.DataContext = e.MenuItem;
                    MilkDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    break;
                case KidsMeal kidsMeal:
                    KidsMenuDisplay.DataContext = kidsMeal;

                    foreach (RadioButton radioButton in KidsMenuDisplay.SideOptions.Children)
                    {
                        if (radioButton.Content.ToString() == kidsMeal.SideChoice.Name)
                        {
                            radioButton.IsChecked = false;
                            radioButton.IsChecked = true;
                        }
                    }

                    foreach (RadioButton radioButton in KidsMenuDisplay.DrinkOptions.Children)
                    {
                        if (radioButton.Content.ToString() == kidsMeal.DrinkChoice.Name)
                        {
                            radioButton.IsChecked = false;
                            radioButton.IsChecked = true;
                        }
                    }

                    if (kidsMeal is SlidersMeal)
                    {
                        KidsMenuDisplay.AmericanCheeseDisplay.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        KidsMenuDisplay.AmericanCheeseDisplay.Visibility = Visibility.Hidden;
                    }

                    KidsMenuDisplay.Visibility = Visibility.Visible;
                    MenuDisplay.Visibility = Visibility.Hidden;
                    break;
            }
        }

        /// <summary>
        /// A method to display only the menu
        /// </summary>
        private void DisplayOnlyMenu()
        {
            //Need to add all other displays 
            MenuDisplay.Visibility = Visibility.Visible;
            FriesDisplay.Visibility = Visibility.Hidden;
            BeansDisplay.Visibility = Visibility.Hidden;
            CornDisplay.Visibility = Visibility.Hidden;
            EntreeDisplay.Visibility = Visibility.Hidden;
            AguaFrescaDisplay.Visibility = Visibility.Hidden;
            HorchataDisplay.Visibility = Visibility.Hidden;
            MilkDisplay.Visibility = Visibility.Hidden;
            KidsMenuDisplay.Visibility = Visibility.Hidden;
            PaymentDisplay.Visibility = Visibility.Hidden;
        }
    }
}