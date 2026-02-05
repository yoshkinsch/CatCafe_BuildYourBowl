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
    /// Interaction logic for EntreeControl.xaml
    /// </summary>
    public partial class EntreeControl : UserControl
    {
        public EntreeControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Loads the choices for an entree
        /// </summary>
        public void LoadChoices()
        {
            //Create and add CheckBoxes for all SodaChoices
            restDock.Children.Clear();
            if (DataContext is Entree entree)
            {
                StackPanel stack = new StackPanel();

                foreach (IngredientItems ingredientItem in entree.ExtraIngredients)
                {
                    CheckBox box = new CheckBox();
                    box.DataContext = ingredientItem;

                    Binding binding = new Binding();
                    binding.Path = new PropertyPath(nameof(ingredientItem.Included));
                    binding.Mode = BindingMode.TwoWay;

                    BindingOperations.SetBinding(box, CheckBox.IsCheckedProperty, binding);

                    TextBlock block = new TextBlock();

                    block.Text = ingredientItem.Name.ToString();
                    box.Content = block;
                    box.FontSize = 15;
                    stack.Children.Add(box);
                    box.Margin = new Thickness(0, 0, 0, 5);
                }

                //Add stack to the DockPanel
                restDock.Children.Add(stack);

            }
        }
    }
}
