namespace BuildYourBowl.Data
{
    /// <summary>
    /// Parent class for all nacho menu items
    /// </summary>
    public class Nachos : Entree
    {
        /// <summary>
        /// Name of the nacho menu item
        /// </summary>
        public override string Name { get; } = "Build-Your-Own Nachos";

        /// <summary>
        /// Desciription of a nacho menu item
        /// </summary>
        public override string Description { get; } = "Nachos you get to build";

        /// <summary>
        /// The base ingredient for a nacho menu item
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
        /// List of extra ingredient for a nacho menu item
        /// </summary>
        public override List<IngredientItems> ExtraIngredients { get; }

        /// <summary>
        /// Public constructor for a nacho menu item
        /// </summary>
        public Nachos(List<IngredientItems> ingredients, Salsa defaultSalsa)
        {
            BaseIngredient = new IngredientItems(Ingredient.Chips);
            _salsa = Salsa.Medium;
            DefaultSalsa = defaultSalsa;
            ExtraIngredients = ingredients;
            FillPropertyChanges();
        }

        /// <summary>
        /// Public Default Constructor for the Nachos class
        /// </summary>
        public Nachos() //May need to change in later Milestones
        {
            BaseIngredient = new IngredientItems(Ingredient.Chips);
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
