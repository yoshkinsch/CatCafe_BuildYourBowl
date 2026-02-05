using BuildYourBowl.Data;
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

namespace BuildYourBowl.PointOfSale
{
    /// <summary>
    /// Interaction logic for MenuItemSelectionControl.xaml
    /// </summary>
    public partial class MenuItemSelectionControl : UserControl
    {
        public event EventHandler<CustomEventArgs>? MenuItemEvent;

        public MenuItemSelectionControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Click for a menu item on the GUI
        /// </summary>
        /// <param name="sender">Object sending</param>
        /// <param name="e">Event Args</param>
        private void MenuClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is Order order && sender is Button b)
            {
                if (b.Name == "CustomBowl")
                {
                    Bowl custom = new Bowl(); // Will need to change for custom bowls
                    order.Add(custom);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(custom));
                }
                else if (b.Name == "Carnitas")
                {
                    Bowl carnita = new CarnitasBowl();
                    order.Add(carnita);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(carnita));
                }
                else if (b.Name == "GreenChicken")
                {
                    Bowl green = new GreenChickenBowl();
                    order.Add(green);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(green));
                }
                else if (b.Name == "SpicySteak")
                {
                    Bowl spicy = new SpicySteakBowl();
                    order.Add(spicy);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(spicy));
                }
                else if (b.Name == "CustomNachos")
                {
                    Nachos custom = new Nachos(); // Will need to change for custom nachos
                    order.Add(custom);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(custom));
                }
                else if (b.Name == "ChickenFajita")
                {
                    Nachos chickenFajita = new ChickenFajitaNachos();
                    order.Add(chickenFajita);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(chickenFajita));
                }
                else if (b.Name == "Classic")
                {
                    Nachos classic = new ClassicNachos();
                    order.Add(classic);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(classic));
                }
                else if (b.Name == "Fries")
                {
                    Side fries = new Fries();
                    order.Add(fries);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(fries));
                }
                else if (b.Name == "StreetCorn")
                {
                    Side corn = new StreetCorn();
                    order.Add(corn);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(corn));
                }
                else if (b.Name == "RefriedBeans")
                {
                    Side beans = new RefriedBeans();
                    order.Add(beans);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(beans));
                }
                else if (b.Name == "AguaFresca")
                {
                    Drink agua = new AguaFresca();
                    order.Add(agua);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(agua));
                }
                else if (b.Name == "Horchata")
                {
                    Drink horchata = new Horchata();
                    order.Add(horchata);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(horchata));
                }
                else if (b.Name == "Milk")
                {
                    Drink milk = new Milk();
                    order.Add(milk);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(milk));
                }
                else if (b.Name == "ChickenNuggets")
                {
                    KidsMeal chickenNuggets = new ChickenNuggetsMeal();
                    order.Add(chickenNuggets);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(chickenNuggets));
                }
                else if (b.Name == "CornDogBites")
                {
                    KidsMeal corndog = new CornDogBitesMeal();
                    order.Add(corndog);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(corndog));
                }
                else if (b.Name == "Sliders")
                {
                    KidsMeal slider = new SlidersMeal();
                    order.Add(slider);
                    MenuItemEvent?.Invoke(this, new CustomEventArgs(slider));
                }

            }
        }
    }
}
