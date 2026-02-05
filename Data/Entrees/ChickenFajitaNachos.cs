using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// The defintion for the ChickenFajitaNachos class
    /// </summary>
    public class ChickenFajitaNachos : Nachos
    {
        /// <summary>
        /// The name for the chicken fajita nachos menu item
        /// </summary>
        public override string Name { get; }

        /// <summary>
        /// The description for the chicken fajita nachos menu item
        /// </summary>
        public override string Description { get; }

        /// <summary>
        /// Private backing field for the Salsa property
        /// </summary>
        private Salsa _salsa = Salsa.Medium;

        /// <summary>
        /// SalsaChoice of these nachos
        /// </summary>
        public override Salsa SalsaChoice
        {
            get { return _salsa; }
            set
            {
                _salsa = value;
                OnPropertyChanged(nameof(SalsaChoice));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Public constructor for Classic Nachos
        /// </summary>
        public ChickenFajitaNachos(Salsa salsaChoice, List<IngredientItems> customizedIngredients) : base(customizedIngredients, Salsa.Medium)
        {
            Name = "Chicken Fajita Nachos";
            Description = "Chicken fajitas but with chips";
            _salsa = salsaChoice;
        }

        /// <summary>
        /// Public constructor for Chicken Fajita Nachos
        /// </summary>
        public ChickenFajitaNachos() : base(InitializeDefaults(), Salsa.Medium)
        {
            Name = "Chicken Fajita Nachos";
            Description = "Chicken fajitas but with chips";
        }

        /// <summary>
        /// Initializes all of the ingredients of a default chicken fajita nachos meal
        /// </summary>
        /// <returns>A collection of ingredients</returns>
        private static List<IngredientItems> InitializeDefaults()
        {
            return new List<IngredientItems>
            {
                new IngredientItems(Ingredient.Chicken) { Included = true, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = true, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = true, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = false, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = true, Default = true},
            };
        }

        /// <summary>
        /// The price of classic nachos
        /// </summary>
        /// <remarks>
        /// May change depending if there was added guacamole to the nachos
        /// </remarks>
        public override decimal Price
        {
            get
            {
                if (base.HasGuacamole)
                {
                    return (decimal)(10.99 + 1);
                }
                else
                {
                    return (decimal)(10.99);
                }
            }
        }
    }
}
