namespace BuildYourBowl.Data
{
    /// <summary>
    /// Parent class for all bowl menu items
    /// </summary>
    public class Bowl : Entree
    {
        /// <summary>
        /// Name of the bowl
        /// </summary>
        public override string Name { get; } = "Build-Your-Own Bowl";

        /// <summary>
        /// Desciription of a bowl
        /// </summary>
        public override string Description { get; } = "A bowl you get to build";

        /// <summary>
        /// The base ingredient for a bowl
        /// </summary>
        public override IngredientItems BaseIngredient { get; }

        /// <summary>
        /// Private backing field for the Salsa property
        /// </summary>
        private Salsa _salsa;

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
        /// Default salsa for a bowl
        /// </summary>
        public override Salsa DefaultSalsa { get; }

        /// <summary>
        /// List of extra ingredient for a bowl
        /// </summary>
        public override List<IngredientItems> ExtraIngredients { get; }

        /// <summary>
        /// Public constructor for a bowl
        /// </summary>
        public Bowl(List<IngredientItems> ingredients, Salsa defaultSalsa)
        {
            BaseIngredient = new IngredientItems(Ingredient.Rice);
            _salsa = Salsa.Medium;
            DefaultSalsa = defaultSalsa;
            ExtraIngredients = ingredients;
            FillPropertyChanges();
        }

        /// <summary>
        /// Public Default Constructor for the bowl class 
        /// </summary>
        public Bowl()
        {
            BaseIngredient = new IngredientItems(Ingredient.Rice);
            _salsa = Salsa.Medium;
            DefaultSalsa = Salsa.Medium;
            ExtraIngredients = FillIngredientList();
            FillPropertyChanges();
        }

        /// <summary>
        /// A private method to fill up a custom bowl's options for the ExtraIngredients
        /// </summary>
        /// <param name="alreadyAddedItems">
        /// If the field is null, then it will fill the ExtraIngredient with all possible ingredients and the propertychanged event handler
        /// Else it will instead just add a propertychanged event handler to each item 
        /// </param>
        /// <returns>A list filled with all extra ingredients of an entree</returns>
        private List<IngredientItems> FillIngredientList()
        {
            List<IngredientItems> ingredients = new();

            foreach (Ingredient ingredient in Enum.GetValues(typeof(Ingredient)))
            {
                //If statement necessary because the Rice and Chips are included in the Ingredient enum
                if (ingredient != Ingredient.Rice && ingredient != Ingredient.Chips)
                {
                    IngredientItems ingredientItem = new IngredientItems(ingredient);
                    ingredients.Add(ingredientItem);
                }
            }
            return ingredients;
        }
    }
}
