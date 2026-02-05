using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// Tests for the ChickenFajitaNachos class
    /// </summary>
    public class ChickenFajitaNachosUnitTests
    {
        /// <summary>
        /// Test to check the defaults for chicken nachos
        /// </summary>
        [Fact]
        public void CheckDefaultsForBowl()
        {
            ChickenFajitaNachos chickenFajitaNacho = new ChickenFajitaNachos();

            Assert.Equal(Salsa.Medium, chickenFajitaNacho.SalsaChoice);

            foreach (IngredientItems item in chickenFajitaNacho.ExtraIngredients)
            {
                if (item.Default == true)
                {
                    Assert.True(item.Included);
                }
                else
                {
                    Assert.False(item.Included);
                }
            }

            Assert.Equal((uint)650, chickenFajitaNacho.Calories);
            Assert.Equal((decimal)10.99, chickenFajitaNacho.Price);
        }

        /// <summary>
        /// Checks specific ChickenFajitaNacho's calories and prices are correctly calculated
        /// </summary>
        /// <param name="hasChicken">Whether the nachos have carnitas or not</param>
        /// <param name="hasVeggies">Whether the nachos have vegetables or not</param>
        /// <param name="hasQueso">Whether the nachos have queso or not</param>
        /// <param name="salsaInNachos">What type of salsa is in the nachos</param>
        /// <param name="hasGuacamole">Whether the nachos have guacamole or not</param>
        /// <param name="hasSourCream">Whether the nachos have sour cream or not</param>
        /// <param name="expectedCals">The expected calories in the nachos</param>
        /// <param name="expectedPrice">The expected price of the nachos</param>
        [Theory]
        [InlineData(false, false, false, Salsa.None, false, false, 250, 10.99)] //No ingredients in the nachos
        [InlineData(true, false, false, Salsa.Mild, false, false, 420, 10.99)]
        [InlineData(true, true, false, Salsa.Mild, false, false, 440, 10.99)]
        [InlineData(true, true, true, Salsa.Medium, false, false, 550, 10.99)]
        [InlineData(true, true, true, Salsa.Hot, true, false, 700, 11.99)]
        [InlineData(true, true, true, Salsa.Green, true, true, 800, 11.99)] //Every ingredient in the nachos
        [InlineData(false, false, false, Salsa.Green, true, true, 520, 11.99)]
        //Specific required test case
        [InlineData(false, false, true, Salsa.Hot, false, false, 380, 10.99)]
        public void CheckChangeOfIngredientsForCaloriesAndPrice(bool hasChicken, bool hasVeggies, bool hasQueso, Salsa salsaInNachos,
                                                                bool hasGuacamole, bool hasSourCream, uint expectedCals, decimal expectedPrice)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Chicken) { Included = hasChicken, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = true },
            };

            ChickenFajitaNachos chickenFajitaNacho = new ChickenFajitaNachos(salsaInNachos, ingredients);

            Assert.Equal(expectedCals, chickenFajitaNacho.Calories);
            Assert.Equal(expectedPrice, chickenFajitaNacho.Price);
        }

        /// <summary>
        /// Tests that the preparation list for nachos correctly contains all necessary information
        /// </summary>
        /// <param name="hasChicken">Whether or not the nachos have chicken</param>
        /// <param name="hasVeggies">Whether or not the nachos have vegetables</param>
        /// <param name="hasQueso">Whether or not the nachos have queso</param>
        /// <param name="salsaInNachos">Type of salsa in the nachos</param>
        /// <param name="hasGuacamole">Whether or not the nachos have guacamole</param>
        /// <param name="hasSourCream">Whether or not the nachos have sour cream</param>
        /// <param name="expectedPrepList">The expected preparation list for the nachos</param>
        [Theory]
        [InlineData(false, false, false, Salsa.None, false, false, new string[] { "Hold Chicken", "Hold Veggies", "Hold Queso", "Hold Salsa", "Hold Sour Cream" })] //No ingredients in the nachos
        [InlineData(true, false, false, Salsa.Mild, false, false, new string[] { "Hold Veggies", "Swap Mild Salsa", "Hold Sour Cream" })]
        [InlineData(true, true, false, Salsa.Mild, false, false, new string[] { "Swap Mild Salsa", "Hold Sour Cream" })]
        [InlineData(true, true, true, Salsa.Medium, false, false, new string[] { "Hold Sour Cream" })]
        [InlineData(true, true, true, Salsa.Hot, true, false, new string[] { "Swap Hot Salsa", "Add Guacamole", "Hold Sour Cream" })]
        [InlineData(true, true, true, Salsa.Green, true, true, new string[] { "Swap Green Salsa", "Add Guacamole" })] //Every ingredient in the nachos
        [InlineData(false, false, false, Salsa.Green, true, true, new string[] { "Hold Chicken", "Hold Veggies", "Hold Queso", "Swap Green Salsa", "Add Guacamole" })]
        //Specific required test case
        [InlineData(false, false, true, Salsa.Hot, false, false, new string[] { "Hold Chicken", "Hold Veggies", "Swap Hot Salsa", "Hold Sour Cream" })]
        public void CheckPreparationListInformation(bool hasChicken, bool hasVeggies, bool hasQueso, Salsa salsaInNachos,
                                                    bool hasGuacamole, bool hasSourCream, string[] expectedPrepList)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Chicken) { Included = hasChicken, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = true },
            };

            ChickenFajitaNachos chickenFajitaNacho = new ChickenFajitaNachos(salsaInNachos, ingredients);

            Assert.All(expectedPrepList, item => Assert.Contains(item, chickenFajitaNacho.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Nachos work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndNachos()
        {
            ChickenFajitaNachos chickenFajitaNacho = new ChickenFajitaNachos();

            Assert.IsAssignableFrom<Nachos>(chickenFajitaNacho);
            Assert.IsAssignableFrom<IMenuItem>(chickenFajitaNacho);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            ChickenFajitaNachos chicken = new();

            Assert.Equal("Chicken Fajita Nachos", chicken.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            ChickenFajitaNachos chicken = new();

            Assert.True(chicken is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the salsa of the ChickenFajitaNachos property "Salsa"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="salsa">Salsa of the chicken fajita nachos being changed</param>
        /// <param name="propertyName">The property name of the chicken fajita nachos that is being changed</param>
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
            ChickenFajitaNachos chickenFajita = new();
            Assert.PropertyChanged(chickenFajita, propertyName, () => {
                chickenFajita.SalsaChoice = salsa;
            });
        }

        /// <summary>
        /// Checks that changing the ingredients of the ChickenFajitaNachos property "ExtraIngredients"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="ingredient">Salsa of the chicken fajita nachos being changed</param>
        /// <param name="propertyName">The property name of the chicken fajita nachos that is being changed</param>
        [Theory]
        [InlineData(Ingredient.Chicken, "Price")]
        [InlineData(Ingredient.Veggies, "Price")]
        [InlineData(Ingredient.Queso, "Price")]
        [InlineData(Ingredient.Guacamole, "Price")]
        [InlineData(Ingredient.SourCream, "Price")]
        [InlineData(Ingredient.Chicken, "Calories")]
        [InlineData(Ingredient.Veggies, "Calories")]
        [InlineData(Ingredient.Queso, "Calories")]
        [InlineData(Ingredient.Guacamole, "Calories")]
        [InlineData(Ingredient.SourCream, "Calories")]
        [InlineData(Ingredient.Chicken, "PreparationInformation")]
        [InlineData(Ingredient.Veggies, "PreparationInformation")]
        [InlineData(Ingredient.Queso, "PreparationInformation")]
        [InlineData(Ingredient.Guacamole, "PreparationInformation")]
        [InlineData(Ingredient.SourCream, "PreparationInformation")]
        public void ChangingIngredientsShouldNotifyOfPropertyChanges(Ingredient ingredient, string propertyName)
        {
            ChickenFajitaNachos chicken = new();

            bool included;
            foreach (IngredientItems i in chicken.ExtraIngredients)
            {
                if (i.IngredientType == ingredient)
                {
                    included = !i.Included;
                    Assert.PropertyChanged(chicken, propertyName, () => {
                        i.Included = included;
                    });
                }
            }
        }

        #endregion
    }
}
