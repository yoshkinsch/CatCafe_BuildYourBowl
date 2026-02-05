using System.ComponentModel;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// A class to handle the values of specific ingredients
    /// Includes Name, Calories, UnitCost, etc.
    /// </summary>
    public class IngredientItems : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// The ingredient that is being handled by this class
        /// </summary>
        public Ingredient IngredientType { get; }

        /// <summary>
        /// Name of the ingredient being handled
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Calories of the ingredient being handled
        /// </summary>
        public uint Calories { get; }

        /// <summary>
        /// The unit cost of the ingredient being handled
        /// </summary>
        public decimal UnitCost { get; }

        /// <summary>
        /// Private backing field for the Included property
        /// </summary>
        private bool _included = false; 

        /// <summary>
        /// Whether this ingredient is currently included in a containing menu item
        /// </summary>
        public bool Included
        {
            get
            {
                return _included;
            }
            set
            {
                _included = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Included)));
            }
        }

        /// <summary>
        /// Whether this ingredient is included in its containing menu item by default
        /// </summary>
        public bool Default { get; set; } = false;

        /// <summary>
        /// Public constructor for the IngredientItem class
        /// </summary>
        /// <param name="ingredient">The ingredient being handled</param>
        public IngredientItems(Ingredient ingredient)
        {
            IngredientType = ingredient;

            switch (ingredient)
            {
                case Ingredient.BlackBeans:
                    Name = "Black Beans";
                    Calories = 130;
                    UnitCost = 1;
                    break;

                case Ingredient.PintoBeans:
                    Name = "Pinto Beans";
                    Calories = 130;
                    UnitCost = 1;
                    break;

                case Ingredient.Queso:
                    Name = "Queso";
                    Calories = 110;
                    UnitCost = 1;
                    break;

                case Ingredient.Veggies:
                    Name = "Veggies";
                    Calories = 20;
                    UnitCost = 0;
                    break;

                case Ingredient.SourCream:
                    Name = "Sour Cream";
                    Calories = 100;
                    UnitCost = 0;
                    break;

                case Ingredient.Guacamole:
                    Name = "Guacamole";
                    Calories = 150;
                    UnitCost = 1;
                    break;

                case Ingredient.Chicken:
                    Name = "Chicken";
                    Calories = 150;
                    UnitCost = 2;
                    break;

                case Ingredient.Steak:
                    Name = "Steak";
                    Calories = 180;
                    UnitCost = 2;
                    break;

                case Ingredient.Carnitas:
                    Name = "Carnitas";
                    Calories = 210;
                    UnitCost = 2;
                    break;

                case Ingredient.Rice:
                    Name = "Rice";
                    Calories = 210;
                    UnitCost = 0;
                    break;

                case Ingredient.Chips:
                    Name = "Chips";
                    Calories = 250;
                    UnitCost = 0;
                    break;

                default:
                    Name = "//// Ingredient does not exist /////"; // This default case is made to make sure that if a ingredient passed in exists
                    break;
            }
        }
    }
}
