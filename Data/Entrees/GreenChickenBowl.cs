namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition of the GreenChickenBowl class
    /// </summary>
    public class GreenChickenBowl : Bowl
    {
        /// <summary>
        /// The name for the green chicken bowl menu item
        /// </summary>
        public override string Name { get; }

        /// <summary>
        /// The description for the green chicken bowl menu item
        /// </summary>
        public override string Description { get; }

        /// <summary>
        /// Private backing field for the Salsa property
        /// </summary>
        private Salsa _salsa = Salsa.Green;

        /// <summary>
        /// Override of SalsaChoice because this bowl has Green Salsa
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
        /// Public constructor for a Green Chicken Bowl
        /// </summary>
        public GreenChickenBowl(Salsa salsaChoice, List<IngredientItems> customizedIngredients) : base(customizedIngredients, Salsa.Green)
        {
            Name = "Green Chicken Bowl";
            Description = "Rice bowl with chicken and green things";
            _salsa = salsaChoice;
        }

        /// <summary>
        /// Public default constructor for a Green Chicken Bowl
        /// </summary>
        public GreenChickenBowl() : base(InitializeDefaults(), Salsa.Green)
        {
            Name = "Green Chicken Bowl";
            Description = "Rice bowl with chicken and green things";
        }

        /// <summary>
        /// Initializes all of the ingredients of a default green chicken bowl
        /// </summary>
        /// <returns>A collection of ingredients</returns>
        private static List<IngredientItems> InitializeDefaults()
        {
            return new List<IngredientItems>
            {
                new IngredientItems(Ingredient.Chicken) { Included = true, Default = true },
                new IngredientItems(Ingredient.BlackBeans) { Included = true, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = true, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = true, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = true, Default = true },
                new IngredientItems(Ingredient.SourCream) {Included = true, Default = true},
            };
        }

        /// <summary>
        /// The price of this bowl
        /// </summary>
        public override decimal Price => 9.99m;
    }
}