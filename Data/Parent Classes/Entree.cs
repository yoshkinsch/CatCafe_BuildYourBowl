using System.ComponentModel;
using System.Diagnostics;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// Abstract class for the entree menu items
    /// </summary>
    public abstract class Entree : IMenuItem
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Protected method that handles a property change in this class
        /// </summary>
        /// <param name="propertyName">Name of the property being changed</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Protected method that handles a property change from an ingredient in this class
        /// </summary>
        /// <param name="sender">Sending Object</param>
        /// <param name="e">PropertyChangedEventArgs</param>
        protected void OnIngredientChanged(object? sender, PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasGuacamole)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Price)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Calories)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PreparationInformation)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ExtraIngredients)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(e.PropertyName)));
        }

        /// <summary>
        /// Name of the Entree
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Description of the Entree
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// The base ingredient for the Entree
        /// </summary>
        public abstract IngredientItems BaseIngredient { get; }

        /// <summary>
        /// The kind of salsa for the Entree
        /// </summary>
        public abstract Salsa SalsaChoice { get; set; }

        /// <summary>
        /// Default salsa for a bowl
        /// </summary>
        public abstract Salsa DefaultSalsa { get; }

        /// <summary>
        /// List of extra ingredient in an Entree
        /// </summary>
        public abstract List<IngredientItems> ExtraIngredients { get; }

        /// <summary>
        /// Add the OnPropertyChange to each ingredients in ExtraIngredients
        /// </summary>
        private protected void FillPropertyChanges()
        {
            foreach (IngredientItems ingredientItem in ExtraIngredients)
            {
                ingredientItem.PropertyChanged += OnIngredientChanged;
            }

        }

        /// <summary>
        /// Whether or not this entree contains guacamole
        /// </summary>
        public virtual bool HasGuacamole
        {
            get
            {
                foreach (IngredientItems ingredient in ExtraIngredients)
                {
                    if (ingredient.IngredientType == Ingredient.Guacamole && ingredient.Included)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// Price of the Entree
        /// </summary>
        public virtual decimal Price
        {
            get
            {
                decimal price = 7.99m;
                price += BaseIngredient.UnitCost;
                foreach (IngredientItems ingredient in ExtraIngredients)
                {
                    if (ingredient.Included && !ingredient.Default)
                    {
                        price += ingredient.UnitCost;
                    }
                }
                return price;
            }
        }

        /// <summary>
        /// Calories of the Entree
        /// </summary>
        public virtual uint Calories
        {
            get
            {
                uint cals = BaseIngredient.Calories + 20;
                if (SalsaChoice is Salsa.None) { cals -= 20; }

                foreach (IngredientItems ingredient in ExtraIngredients)
                {
                    if (ingredient.Included)
                    {
                        cals += ingredient.Calories;
                    }
                }
                return cals;
            }
        }

        /// <summary>
        /// Preparation Information of the Entree
        /// </summary>
        public virtual IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                foreach (IngredientItems ingredient in ExtraIngredients)
                {
                    if (ingredient.Included && !ingredient.Default)
                    {
                        instructions.Add($"Add {ingredient.Name}");
                    }
                    if (!ingredient.Included && ingredient.Default)
                    {
                        instructions.Add($"Hold {ingredient.Name}");
                    }
                }

                if (SalsaChoice != DefaultSalsa)
                {
                    switch (SalsaChoice)
                    {
                        case Salsa.Mild:
                            instructions.Add("Swap Mild Salsa");
                            break;
                        case Salsa.Medium:
                            instructions.Add("Swap Medium Salsa");
                            break;
                        case Salsa.Hot:
                            instructions.Add("Swap Hot Salsa");
                            break;
                        case Salsa.Green:
                            instructions.Add("Swap Green Salsa");
                            break;
                        case Salsa.None:
                            instructions.Add("Hold Salsa");
                            break;
                    }
                }

                return instructions;
            }
        }

        /// <summary>
        /// Overridden ToString Method
        /// </summary>
        /// <returns>A string describing this Entree</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
