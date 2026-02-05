namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the ClassicNachos class
    /// </summary>
    public class ClassicNachos : Nachos
    {
        /// <summary>
        /// The name for the classic nachos menu item
        /// </summary>
        public override string Name { get; }

        /// <summary>
        /// The description for the classic nachos menu item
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
        public ClassicNachos(Salsa salsaChoice, List<IngredientItems> customizedIngredients) : base(customizedIngredients, Salsa.Medium)
        {
            Name = "Classic Nachos";
            Description = "Standard nachos with steak, chicken, and cheese";
            _salsa = salsaChoice;
        }

        /// <summary>
        /// Public default constructor for Classic Nachos
        /// </summary>
        public ClassicNachos() : base(InitializeDefaults(), Salsa.Medium)
        {
            Name = "Classic Nachos";
            Description = "Standard nachos with steak, chicken, and cheese";
        }

        /// <summary>
        /// Initializes all of the ingredients of a default classic nachos meal
        /// </summary>
        /// <returns>A collection of ingredients</returns>
        private static List<IngredientItems> InitializeDefaults()
        {
            return new List<IngredientItems>
            {
                new IngredientItems(Ingredient.Steak) { Included = true, Default = true },
                new IngredientItems(Ingredient.Chicken) { Included = true, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = true, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = false, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = false, Default = false},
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
                    return (decimal)(12.99 + 1);
                }
                else
                {
                    return (decimal)(12.99);
                }
            }
        }
    }
}
