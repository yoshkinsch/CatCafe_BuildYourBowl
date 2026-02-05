using System;
using System.Collections.Generic;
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
    /// Interaction logic for KidsMealControl.xaml
    /// </summary>
    public partial class KidsMealControl : UserControl
    {
        public KidsMealControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// A dictionary to hold whether or not the last kids meal has 
        /// </summary>
        private Dictionary<KidsMeal, bool> _initializedSides = new();

        /// <summary>
        /// A dictionary to hold whether or not the last kids meal has 
        /// </summary>
        private Dictionary<KidsMeal, bool> _initializedDrinks = new();

        /// <summary>
        /// The Radio Button's Checked side
        /// </summary>
        /// <param name="sender">RadioButton</param>
        /// <param name="e">EventArgs</param>
        private void SideChecked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radioButton && radioButton != null && radioButton.IsChecked == true && DataContext is KidsMeal kidsMeal)
            {
                if (!_initializedSides.ContainsKey(kidsMeal))
                {
                    _initializedSides.Add(kidsMeal, false);
                }

                if (radioButton.Content.ToString() != kidsMeal.SideChoice.Name)
                {
                    switch (radioButton.Content.ToString())
                    {
                        case "Fries":
                            kidsMeal.SideChoice = new Fries() { Size = Data.Size.Kids };
                            FriesDisplay.DataContext = kidsMeal.SideChoice;
                            FriesDisplay.Visibility = Visibility.Visible;
                            BeansDisplay.Visibility = Visibility.Hidden;
                            CornDisplay.Visibility = Visibility.Hidden;
                            break;
                        case "Refried Beans":
                            kidsMeal.SideChoice = new RefriedBeans() { Size = Data.Size.Kids };
                            BeansDisplay.DataContext = kidsMeal.SideChoice;
                            BeansDisplay.Visibility = Visibility.Visible;
                            FriesDisplay.Visibility = Visibility.Hidden;
                            CornDisplay.Visibility = Visibility.Hidden;
                            break;
                        case "Street Corn":
                            kidsMeal.SideChoice = new StreetCorn() { Size = Data.Size.Kids };
                            CornDisplay.DataContext = kidsMeal.SideChoice;
                            CornDisplay.Visibility = Visibility.Visible;
                            FriesDisplay.Visibility = Visibility.Hidden;
                            BeansDisplay.Visibility = Visibility.Hidden;
                            break;
                    }
                }
                else
                {
                    if (_initializedSides.ContainsKey(kidsMeal) && !_initializedSides[kidsMeal])
                    {
                        _initializedSides[kidsMeal] = true;
                        kidsMeal.SideChoice = new Fries() { Size = Data.Size.Kids };
                        FriesDisplay.DataContext = kidsMeal.SideChoice;
                        FriesDisplay.Visibility = Visibility.Visible;
                        BeansDisplay.Visibility = Visibility.Hidden;
                        CornDisplay.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        switch (kidsMeal.SideChoice)
                        {
                            case Fries fries:
                                FriesDisplay.DataContext = fries;
                                FriesDisplay.Visibility = Visibility.Visible;
                                BeansDisplay.Visibility = Visibility.Hidden;
                                CornDisplay.Visibility = Visibility.Hidden;
                                break;
                            case RefriedBeans beans:
                                BeansDisplay.DataContext = beans;
                                BeansDisplay.Visibility = Visibility.Visible;
                                FriesDisplay.Visibility = Visibility.Hidden;
                                CornDisplay.Visibility = Visibility.Hidden;
                                break;
                            case StreetCorn corn:
                                CornDisplay.DataContext = corn;
                                CornDisplay.Visibility = Visibility.Visible;
                                BeansDisplay.Visibility = Visibility.Hidden;
                                FriesDisplay.Visibility = Visibility.Hidden;
                                break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// The Radio Button's Checked Drink
        /// </summary>
        /// <param name="sender">RadioButton</param>
        /// <param name="e">EventArgs</param>
        private void DrinkChecked(object sender, RoutedEventArgs e)
        {
            {
                if (sender is RadioButton radioButton && radioButton != null && radioButton.IsChecked == true && DataContext is KidsMeal kidsMeal)
                {
                    if (!_initializedDrinks.ContainsKey(kidsMeal))
                    {
                        _initializedDrinks.Add(kidsMeal, false);
                    }

                    if (radioButton.Content.ToString() != kidsMeal.DrinkChoice.Name)
                    {
                        switch (radioButton.Content.ToString())
                        {
                            case "Milk":
                                kidsMeal.DrinkChoice = new Milk();
                                MilkDisplay.DataContext = kidsMeal.DrinkChoice;
                                MilkDisplay.Visibility = Visibility.Visible;
                                HorchataDisplay.Visibility = Visibility.Hidden;
                                AguaFrescaDisplay.Visibility = Visibility.Hidden;
                                break;
                            case "Horchata":
                                kidsMeal.DrinkChoice = new Horchata() { DrinkSize = Data.Size.Kids };
                                HorchataDisplay.DataContext = kidsMeal.DrinkChoice;
                                HorchataDisplay.Visibility = Visibility.Visible;
                                MilkDisplay.Visibility = Visibility.Hidden;
                                AguaFrescaDisplay.Visibility = Visibility.Hidden;
                                break;
                            case "Agua Fresca":
                                kidsMeal.DrinkChoice = new AguaFresca() { DrinkSize = Data.Size.Kids };
                                AguaFrescaDisplay.DataContext = kidsMeal.DrinkChoice;
                                AguaFrescaDisplay.Visibility = Visibility.Visible;
                                MilkDisplay.Visibility = Visibility.Hidden;
                                HorchataDisplay.Visibility = Visibility.Hidden;
                                break;
                        }
                    }
                    else
                    {
                        if (_initializedDrinks.ContainsKey(kidsMeal) && !_initializedDrinks[kidsMeal])
                        {
                            _initializedDrinks[kidsMeal] = true;
                            kidsMeal.DrinkChoice = new Milk();
                            MilkDisplay.DataContext = kidsMeal.DrinkChoice;
                            MilkDisplay.Visibility = Visibility.Visible;
                            HorchataDisplay.Visibility = Visibility.Hidden;
                            AguaFrescaDisplay.Visibility = Visibility.Hidden;
                        }
                        else
                        {
                            switch (kidsMeal.DrinkChoice)
                            {
                                case Milk milk:
                                    MilkDisplay.DataContext = milk;
                                    MilkDisplay.Visibility = Visibility.Visible;
                                    HorchataDisplay.Visibility = Visibility.Hidden;
                                    AguaFrescaDisplay.Visibility = Visibility.Hidden;
                                    break;
                                case Horchata horchata:
                                    HorchataDisplay.DataContext = horchata;
                                    HorchataDisplay.Visibility = Visibility.Visible;
                                    MilkDisplay.Visibility = Visibility.Hidden;
                                    AguaFrescaDisplay.Visibility = Visibility.Hidden;
                                    break;
                                case AguaFresca agua:
                                    AguaFrescaDisplay.DataContext = agua;
                                    AguaFrescaDisplay.Visibility = Visibility.Visible;
                                    MilkDisplay.Visibility = Visibility.Hidden;
                                    HorchataDisplay.Visibility = Visibility.Hidden;
                                    break;
                            }
                        }
                    }
                }
            }
        }
    }
}
