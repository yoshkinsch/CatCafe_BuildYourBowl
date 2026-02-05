namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the CarnitasBowl class
    /// </summary>
    public class CarnitasBowl : Bowl
    {
        /// <summary>
        /// Name of the bowl
        /// </summary>
        public override string Name { get; }

        /// <summary>
        /// Description of the bowl
        /// </summary>
        public override string Description { get; }

        /// <summary>
        /// Private backing field for the Salsa property
        /// </summary>
        private Salsa _salsa = Salsa.Medium;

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
        /// Public constructor for a Carnita Bowl
        /// </summary>
        public CarnitasBowl(Salsa salsaChoice, List<IngredientItems> customizedIngredients) : base(customizedIngredients, Salsa.Medium)
        {
            Name = "Carnitas Bowl";
            Description = "Rice bowl with carnitas and extras";
            _salsa = salsaChoice;
        }

        /// <summary>
        /// Public default constructor for a Carnita Bowl
        /// </summary>
        public CarnitasBowl() : base(InitializeDefaults(), Salsa.Medium)
        {
            Name = "Carnitas Bowl";
            Description = "Rice bowl with carnitas and extras";
        }
        
        /// <summary>
        /// Initializes all of the ingredients of a default carnitas bowl
        /// </summary>
        /// <returns>A collection of ingredients</returns>
        private static List<IngredientItems> InitializeDefaults()
        {
            return new List<IngredientItems>
            {
                new IngredientItems(Ingredient.Carnitas) { Included = true, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = false, Default = false },
                new IngredientItems(Ingredient.Queso) { Included = true, Default = true },
                new IngredientItems(Ingredient.PintoBeans) { Included = true, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = false, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = false, Default = false},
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
                    return (decimal)(9.99 + 1);
                }
                else
                {
                    return (decimal)9.99;
                }
            }
        }
    }
}
