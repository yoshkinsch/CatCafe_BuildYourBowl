namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the SpicySteakBowl class
    /// </summary>
    public class SpicySteakBowl : Bowl
    {

        /// <summary>
        /// The name for the spicy steak bowl menu item
        /// </summary>
        public override string Name { get; }

        /// <summary>
        /// The description for the spicy steak bowl menu item
        /// </summary>
        public override string Description { get; }

        /// <summary>
        /// Private backing field for the Salsa property
        /// </summary>
        private Salsa _salsa = Salsa.Hot;

        /// <summary>
        /// SalsaChoice of this bowl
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
        /// Public constructor for a Spicy Steak Bowl
        /// </summary>
        public SpicySteakBowl(Salsa salsaChoice, List<IngredientItems> customizedIngredients) : base(customizedIngredients, Salsa.Hot)
        {
            Name = "Spicy Steak Bowl";
            Description = "Spicy rice bowl with steak and fajita toppings";
            _salsa = salsaChoice;
        }

        /// <summary>
        /// Public default constructor for a Spicy Steak Bowl
        /// </summary>
        public SpicySteakBowl() : base(InitializeDefaults(), Salsa.Hot)
        {
            Name = "Spicy Steak Bowl";
            Description = "Spicy rice bowl with steak and fajita toppings";
        }

        /// <summary>
        /// Initializes all of the ingredients of a default spicy steak bowl
        /// </summary>
        /// <returns>A collection of ingredients</returns>
        private static List<IngredientItems> InitializeDefaults()
        {
            return new List<IngredientItems>
            {
                new IngredientItems(Ingredient.Steak) { Included = true, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = false, Default = false },
                new IngredientItems(Ingredient.Queso) { Included = true, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = false, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = true, Default = true},
            };
        }

        /// <summary>
        /// The price of a carnita bowl
        /// </summary>
        /// <remarks>
        /// May change depending if there was added guacamole to this bowl
        /// </remarks>
        public override decimal Price
        {
            get
            {
                if (base.HasGuacamole)
                {
                    return (decimal)11.99;
                }

                return (decimal)10.99;
            }
        }
    }
}
