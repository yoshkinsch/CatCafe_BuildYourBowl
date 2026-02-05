using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the SpicySteakBowl class
    /// </summary>
    public class SpicySteakBowlUnitTests
    {
        /// <summary>
        /// Test to check if a new bowl has the correct defaults
        /// </summary>
        [Fact]
        public void CheckDefaultsForBowl()
        {
            SpicySteakBowl spicySteakBowl = new SpicySteakBowl();

            Assert.Equal(Salsa.Hot, spicySteakBowl.SalsaChoice);

            foreach (IngredientItems item in spicySteakBowl.ExtraIngredients)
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

            Assert.Equal((uint)620, spicySteakBowl.Calories);
            Assert.Equal((decimal)10.99, spicySteakBowl.Price);
        }

        /// <summary>
        /// Checks a specific bowl's calories and prices are correctly calculated
        /// </summary>
        /// <param name="hasSteak">Whether or not the bowl has chicken</param>
        /// <param name="hasVeggies">Whether or not the bowl has vegetables</param>
        /// <param name="hasQueso">Whether or not the bowl has queso</param>
        /// <param name="salsaInBowl">Type of salsa in the bowl</param>
        /// <param name="hasGuacamole">Whether or not the bowl has guacamole</param>
        /// <param name="hasSourCream">Whether or not the bowl has sour cream</param>
        /// <param name="expectedCals">The expected calories in the bowl</param>
        /// <param name="expectedPrice">The expected price of the bowl</param>
        [Theory]
        [InlineData(false, false, false, Salsa.None, false, false, 210, 10.99)] //No ingredients in the bowl
        [InlineData(true, false, false, Salsa.Mild, false, false, 410, 10.99)]
        [InlineData(true, true, false, Salsa.Mild, false, false, 430, 10.99)]
        [InlineData(true, true, true, Salsa.Medium, false, false, 540, 10.99)]
        [InlineData(true, true, true, Salsa.Medium, true, false, 690, 11.99)]
        [InlineData(true, true, true, Salsa.Hot, true, true, 790, 11.99)]  //Every ingredient in the bowl
        [InlineData(true, false, true, Salsa.Green, true, false, 670, 11.99)]
        [InlineData(false, true, false, Salsa.Medium, false, true, 350, 10.99)]
        public void CheckChangeOfIngredientsForCaloriesAndPrice(bool hasSteak, bool hasVeggies, bool hasQueso, Salsa salsaInBowl,
                                                                bool hasGuacamole, bool hasSourCream, uint expectedCals, decimal expectedPrice)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Steak) { Included = hasSteak, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = false },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = true},
            };

            SpicySteakBowl spicySteakBowl = new SpicySteakBowl(salsaInBowl, ingredients);

            Assert.Equal(expectedCals, spicySteakBowl.Calories);
            Assert.Equal(expectedPrice, spicySteakBowl.Price);
        }

        /// <summary>
        /// Tests that the preparation list for a bowl correctly contains all necessary information
        /// </summary>
        /// <param name="hasSteak">Whether or not the bowl has chicken</param>
        /// <param name="hasVeggies">Whether or not the bowl has vegetables</param>
        /// <param name="hasQueso">Whether or not the bowl has queso</param>
        /// <param name="salsaInBowl">Type of salsa in the bowl</param>
        /// <param name="hasGuacamole">Whether or not the bowl has guacamole</param>
        /// <param name="hasSourCream">Whether or not the bowl has sour cream</param>
        /// <param name="expectedPrepList">The expected preparation list for the bowl</param>
        [Theory]
        [InlineData(false, false, false, Salsa.None, false, false, new string[] { "Hold Steak", "Hold Queso", "Hold Sour Cream", "Hold Salsa" })] //No ingredients in the bowl
        [InlineData(true, false, false, Salsa.Mild, false, false, new string[] { "Hold Queso", "Hold Sour Cream", "Swap Mild Salsa" })]
        [InlineData(true, true, false, Salsa.Mild, false, false, new string[] { "Hold Queso", "Add Veggies", "Hold Sour Cream", "Swap Mild Salsa" })]
        [InlineData(true, true, true, Salsa.Medium, false, false, new string[] { "Add Veggies", "Hold Sour Cream", "Swap Medium Salsa" })]
        [InlineData(true, true, true, Salsa.Medium, true, false, new string[] { "Add Veggies", "Add Guacamole","Hold Sour Cream", "Swap Medium Salsa" })]
        [InlineData(true, true, true, Salsa.Hot, true, true, new string[] { "Add Veggies", "Add Guacamole" })]  //Every ingredient in the bowl
        [InlineData(true, false, true, Salsa.Green, true, false, new string[] { "Add Guacamole", "Hold Sour Cream", "Swap Green Salsa" })]
        [InlineData(false, true, false, Salsa.Medium, false, true, new string[] { "Hold Steak", "Add Veggies", "Hold Queso", "Swap Medium Salsa" })]
        public void CheckPreparationListInformation(bool hasSteak, bool hasVeggies, bool hasQueso, Salsa salsaInBowl,
                                                                bool hasGuacamole, bool hasSourCream, string[] expectedPrepList)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Steak) { Included = hasSteak, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = false },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = true},
            };

            SpicySteakBowl spicySteakBowl = new SpicySteakBowl(salsaInBowl, ingredients);

            Assert.All(expectedPrepList, item => Assert.Contains(item, spicySteakBowl.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Bowl work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndBowl()
        {
            SpicySteakBowl spicySteakBowl = new SpicySteakBowl();

            Assert.IsAssignableFrom<Bowl>(spicySteakBowl);
            Assert.IsAssignableFrom<IMenuItem>(spicySteakBowl);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            SpicySteakBowl spicy = new();

            Assert.Equal("Spicy Steak Bowl", spicy.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            SpicySteakBowl spicy = new();

            Assert.True(spicy is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the salsa of the SpicySteakBowl property "Salsa"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="salsa">Salsa of the spicy steak bowl being changed</param>
        /// <param name="propertyName">The property name of the spicy steak bowl that is being changed</param>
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
            SpicySteakBowl spicy = new();
            Assert.PropertyChanged(spicy, propertyName, () => {
                spicy.SalsaChoice = salsa;
            });
        }

        /// <summary>
        /// Checks that changing the ingredients of the SpicySteakBowl property "ExtraIngredients"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="ingredient">Salsa of the spicy steak bowl being changed</param>
        /// <param name="propertyName">The property name of the spicy steak bowl that is being changed</param>
        [Theory]
        [InlineData(Ingredient.Steak, "Price")]
        [InlineData(Ingredient.Veggies, "Price")]
        [InlineData(Ingredient.Queso, "Price")]
        [InlineData(Ingredient.Guacamole, "Price")]
        [InlineData(Ingredient.SourCream, "Price")]
        [InlineData(Ingredient.Steak, "Calories")]
        [InlineData(Ingredient.Veggies, "Calories")]
        [InlineData(Ingredient.Queso, "Calories")]
        [InlineData(Ingredient.Guacamole, "Calories")]
        [InlineData(Ingredient.SourCream, "Calories")]
        [InlineData(Ingredient.Steak, "PreparationInformation")]
        [InlineData(Ingredient.Veggies, "PreparationInformation")]
        [InlineData(Ingredient.Queso, "PreparationInformation")]
        [InlineData(Ingredient.Guacamole, "PreparationInformation")]
        [InlineData(Ingredient.SourCream, "PreparationInformation")]
        public void ChangingIngredientsShouldNotifyOfPropertyChanges(Ingredient ingredient, string propertyName)
        {
            SpicySteakBowl spicy = new();

            bool included;
            foreach (IngredientItems i in spicy.ExtraIngredients)
            {
                if (i.IngredientType == ingredient)
                {
                    included = !i.Included;
                    Assert.PropertyChanged(spicy, propertyName, () => {
                        i.Included = included;
                    });
                }
            }
        }

        #endregion
    }
}
