using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// Unit tests for the Nachos parent class
    /// </summary>
    public class NachosUnitTests
    {
        /// <summary>
        /// MockMenuItem for the nachos unit tests
        /// </summary>
        internal class MockMenuItem : Nachos
        {
            public MockMenuItem(List<IngredientItems> ingredients, Salsa salsaChoice) : base(ingredients, Salsa.Medium)
            {
                SalsaChoice = salsaChoice;
            }

            public MockMenuItem() : base()
            {
                //Used for initializing all of the "base" classes properties
            }

            /// <summary>
            /// MockMenuItem name
            /// </summary>
            public override string Name { get; } = "Mock Menu Item Name";

            /// <summary>
            /// MockMenuItem description
            /// </summary>
            public override string Description { get; } = "Mock Menu Item Description";

            /// <summary>
            /// Mock Menu Item price
            /// </summary>
            public override decimal Price { get; }

            /// <summary>
            /// MockMenuItem calories in total
            /// </summary>
            public override uint Calories { get; }
        }

        /// <summary>
        /// Checks that casting will work on nachos
        /// </summary>
        [Fact]
        public void CheckCastingForBowlToIMenuItem()
        {
            List<IngredientItems> ingredientsNone = new List<IngredientItems>();
            Salsa salsa = Salsa.Mild;

            Nachos bowl = new MockMenuItem(ingredientsNone, salsa);

            Assert.IsAssignableFrom<IMenuItem>(bowl);
        }

        /// <summary>
        /// Checks that sending in perameters for a nachos object is set correctly
        /// </summary>
        [Fact]
        public void CheckConstructorForBowl()
        {
            List<IngredientItems> ingredients = new List<IngredientItems>();
            Salsa salsa = Salsa.Green;

            Nachos bowl = new MockMenuItem(ingredients, salsa);

            Assert.Equal(new IngredientItems(Ingredient.Chips).Name, bowl.BaseIngredient.Name);
            Assert.Equal(Salsa.Green, bowl.SalsaChoice);
            Assert.Equal(Salsa.Medium, bowl.DefaultSalsa);
            Assert.Empty(bowl.ExtraIngredients);
        }

        /// <summary>
        /// Checks whether or not adding ingredients to the list works
        /// </summary>
        /// <param name="chicken">Whether or notthere is chicken in this mock nachos</param>
        /// <param name="steak">Whether or not there is steak in this mock nachos</param>
        /// <param name="veggies">Whether or not there is vegetables in this mock nachos</param>
        /// <param name="expectedPrepList">The expected preparation list for this mock nachos</param>
        [Theory]
        [InlineData(true, true, true, new string[] { })]
        [InlineData(true, true, false, new string[] { "Hold Veggies" })]
        [InlineData(true, false, true, new string[] { "Hold Steak" })]
        [InlineData(false, true, true, new string[] { "Hold Chicken" })]
        [InlineData(false, true, false, new string[] { "Hold Chicken", "Hold Veggies" })]
        [InlineData(false, false, false, new string[] { "Hold Chicken", "Hold Steak", "Hold Veggies" })]
        public void CheckIngredientsListIsCorrect(bool chicken, bool steak, bool veggies, string[] expectedPrepList)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Chicken) { Included = chicken, Default = true },
                new IngredientItems(Ingredient.Steak) { Included = steak, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = veggies, Default = true }
            };
            Salsa salsa = Salsa.Medium;

            Nachos bowl = new MockMenuItem(ingredients, salsa);

            Assert.All(expectedPrepList, item => Assert.Contains(item, bowl.PreparationInformation));
        }

        /// <summary>
        /// Checks if switching the salsa choice actually works
        /// </summary>
        /// <param name="salsaChoice">The salsa choice for these nachos</param>
        [Theory]
        [InlineData(Salsa.None)]
        [InlineData(Salsa.Mild)]
        [InlineData(Salsa.Medium)]
        [InlineData(Salsa.Hot)]
        [InlineData(Salsa.Green)]
        public void SalsaChoiceChangesCorrectly(Salsa salsaChoice)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>();
            Salsa salsa = salsaChoice;

            Nachos bowl = new MockMenuItem(ingredients, salsa);

            Assert.Equal(salsaChoice, bowl.SalsaChoice);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            Nachos nachos = new();

            Assert.Equal("Build-Your-Own Nachos", nachos.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            Nachos nachos = new();

            Assert.True(nachos is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the salsa of the Nachos property "Salsa"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="salsa">Salsa of the nachos being changed</param>
        /// <param name="propertyName">The property name of the nachos that is being changed</param>
        [Theory]
        [InlineData(Salsa.None, "SalsaChoice")]
        [InlineData(Salsa.Mild, "SalsaChoice")]
        [InlineData(Salsa.Medium, "SalsaChoice")]
        [InlineData(Salsa.Hot, "SalsaChoice")]
        [InlineData(Salsa.Green, "SalsaChoice")]
        [InlineData(Salsa.None, "Calories")]
        [InlineData(Salsa.Mild, "Calories")]
        [InlineData(Salsa.Medium, "Calories")]
        [InlineData(Salsa.Hot, "Calories")]
        [InlineData(Salsa.Green, "Calories")]
        [InlineData(Salsa.None, "PreparationInformation")]
        [InlineData(Salsa.Mild, "PreparationInformation")]
        [InlineData(Salsa.Medium, "PreparationInformation")]
        [InlineData(Salsa.Hot, "PreparationInformation")]
        [InlineData(Salsa.Green, "PreparationInformation")]
        public void ChangingSalsaShouldNotifyOfPropertyChanges(Salsa salsa, string propertyName)
        {
            Nachos nachos = new MockMenuItem();
            Assert.PropertyChanged(nachos, propertyName, () => {
                nachos.SalsaChoice = salsa;
            });
        }

        /// <summary>
        /// Checks that changing the ingredients of the Nachos property "ExtraIngredients"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="ingredient">Salsa of the nachos being changed</param>
        /// <param name="propertyName">The property name of the nachos that is being changed</param>
        [Theory]
        [InlineData(Ingredient.Carnitas, "Price")]
        [InlineData(Ingredient.Steak, "Price")]
        [InlineData(Ingredient.Chicken, "Price")]
        [InlineData(Ingredient.Veggies, "Price")]
        [InlineData(Ingredient.Queso, "Price")]
        [InlineData(Ingredient.PintoBeans, "Price")]
        [InlineData(Ingredient.BlackBeans, "Price")]
        [InlineData(Ingredient.Guacamole, "Price")]
        [InlineData(Ingredient.SourCream, "Price")]
        [InlineData(Ingredient.Carnitas, "Calories")]
        [InlineData(Ingredient.Steak, "Calories")]
        [InlineData(Ingredient.Chicken, "Calories")]
        [InlineData(Ingredient.Veggies, "Calories")]
        [InlineData(Ingredient.Queso, "Calories")]
        [InlineData(Ingredient.PintoBeans, "Calories")]
        [InlineData(Ingredient.BlackBeans, "Calories")]
        [InlineData(Ingredient.Guacamole, "Calories")]
        [InlineData(Ingredient.SourCream, "Calories")]
        [InlineData(Ingredient.Carnitas, "PreparationInformation")]
        [InlineData(Ingredient.Steak, "PreparationInformation")]
        [InlineData(Ingredient.Chicken, "PreparationInformation")]
        [InlineData(Ingredient.Veggies, "PreparationInformation")]
        [InlineData(Ingredient.Queso, "PreparationInformation")]
        [InlineData(Ingredient.PintoBeans, "PreparationInformation")]
        [InlineData(Ingredient.BlackBeans, "PreparationInformation")]
        [InlineData(Ingredient.Guacamole, "PreparationInformation")]
        [InlineData(Ingredient.SourCream, "PreparationInformation")]
        public void ChangingIngredientsShouldNotifyOfPropertyChanges(Ingredient ingredient, string propertyName)
        {
            Nachos nachos = new MockMenuItem();

            bool included;
            foreach (IngredientItems i in nachos.ExtraIngredients)
            {
                if (i.IngredientType == ingredient)
                {
                    included = !i.Included;
                    Assert.PropertyChanged(nachos, propertyName, () => {
                        i.Included = included;
                    });
                }
            }
        }

        #endregion
    }
}
