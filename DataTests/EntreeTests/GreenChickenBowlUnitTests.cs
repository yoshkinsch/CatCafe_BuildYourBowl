using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the GreenChickenBowl class
    /// </summary>
    public class GreenChickenBowlUnitTests
    {
        /// <summary>
        /// Test to check if a new bowl has the correct defaults
        /// </summary>
        [Fact]
        public void CheckDefaultsForBowl()
        {
            GreenChickenBowl greenChickenBowl = new GreenChickenBowl();

            Assert.Equal(Salsa.Green, greenChickenBowl.SalsaChoice);

            foreach (IngredientItems item in greenChickenBowl.ExtraIngredients)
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

            Assert.Equal((uint)890, greenChickenBowl.Calories);
            Assert.Equal((decimal)9.99, greenChickenBowl.Price);
        }

        /// <summary>
        /// Checks specific green-chicken bowl's calories are correctly calculated
        /// </summary>
        /// <param name="hasChicken">Whether or not the bowl has chicken</param>
        /// <param name="hasBlackBeans">Whether or not the bowl has black beans</param>
        /// <param name="hasVeggies">Whether or not the bowl has vegetables</param>
        /// <param name="hasQueso">Whether or not the bowl has queso</param>
        /// <param name="salsaInBowl">Type of salsa in the bowl</param>
        /// <param name="hasGuacamole">Whether or not the bowl has guacamole</param>
        /// <param name="hasSourCream">Whether or not the bowl has sour cream</param>
        /// <param name="expectedCals">The expected calories in the bowl</param>
        [Theory]
        [InlineData(false, false, false, false, Salsa.None, false, false, 210)] //No ingredients in the bowl
        [InlineData(true, false, false, false, Salsa.Mild, false, false, 380)]
        [InlineData(true, true, false, false, Salsa.Mild, false, false, 510)]
        [InlineData(true, true, true, false, Salsa.Medium, false, false, 530)]
        [InlineData(true, true, true, true, Salsa.Medium, false, false, 640)]
        [InlineData(true, true, true, true, Salsa.Hot, true, false, 790)]
        [InlineData(true, true, true, true, Salsa.Green, true, true, 890)] //Every ingredient in the bowl
        [InlineData(false, true, false, false, Salsa.Medium, true, true, 610)]
        public void CheckChangeOfIngredientsForCalories(bool hasChicken, bool hasBlackBeans, bool hasVeggies, bool hasQueso, Salsa salsaInBowl,
                                                        bool hasGuacamole, bool hasSourCream, uint expectedCals)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Chicken) { Included = hasChicken, Default = true },
                new IngredientItems(Ingredient.BlackBeans) { Included = hasBlackBeans, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = true },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = true},
            };

            GreenChickenBowl greenChickenBowl = new GreenChickenBowl(salsaInBowl, ingredients);

            Assert.Equal(expectedCals, greenChickenBowl.Calories);
        }

        /// <summary>
        /// Tests that the preparation list for a bowl correctly contains all necessary information
        /// </summary>
        /// <param name="hasChicken">Whether or not the bowl has chicken</param>
        /// <param name="hasBlackBeans">Whether or not the bowl has black beans</param>
        /// <param name="hasVeggies">Whether or not the bowl has vegetables</param>
        /// <param name="hasQueso">Whether or not the bowl has queso</param>
        /// <param name="salsaInBowl">Type of salsa in the bowl</param>
        /// <param name="hasGuacamole">Whether or not the bowl has guacamole</param>
        /// <param name="hasSourCream">Whether or not the bowl has sour cream</param>
        /// <param name="expectedPrepList">The expected preparation list for the bowl</param>
        [Theory]
        [InlineData(false, false, false, false, Salsa.None, false, false, new string[] { "Hold Chicken", "Hold Black Beans", "Hold Veggies", "Hold Queso", "Hold Guacamole", "Hold Sour Cream", "Hold Salsa" })] //No ingredients in the bowl
        [InlineData(true, false, false, false, Salsa.Mild, false, false, new string[] { "Hold Black Beans", "Hold Veggies", "Hold Queso", "Hold Guacamole", "Hold Sour Cream", "Swap Mild Salsa" })]
        [InlineData(true, true, false, false, Salsa.Mild, false, false, new string[] { "Hold Veggies", "Hold Queso", "Hold Guacamole", "Hold Sour Cream", "Swap Mild Salsa" })]
        [InlineData(true, true, true, false, Salsa.Medium, false, false, new string[] { "Hold Queso", "Hold Guacamole", "Hold Sour Cream", "Swap Medium Salsa" })]
        [InlineData(true, true, true, true, Salsa.Medium, false, false, new string[] { "Hold Guacamole", "Hold Sour Cream", "Swap Medium Salsa" })]
        [InlineData(true, true, true, true, Salsa.Hot, true, false, new string[] { "Hold Sour Cream", "Swap Hot Salsa" })]
        [InlineData(true, true, true, true, Salsa.Green, true, true, new string[] { })] //Every ingredient in the bowl
        [InlineData(false, true, false, false, Salsa.Medium, true, true, new string[] { "Hold Chicken", "Hold Veggies", "Hold Queso", "Swap Medium Salsa" })]
        public void CheckPreparationListInformation(bool hasChicken, bool hasBlackBeans, bool hasVeggies, bool hasQueso, Salsa salsaInBowl,
                                                        bool hasGuacamole, bool hasSourCream, string[] expectedPrepList)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Chicken) { Included = hasChicken, Default = true },
                new IngredientItems(Ingredient.BlackBeans) { Included = hasBlackBeans, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = true },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = true},
            };

            GreenChickenBowl greenChickenBowl = new GreenChickenBowl(salsaInBowl, ingredients);

            Assert.All(expectedPrepList, item => Assert.Contains(item, greenChickenBowl.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Bowl work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndBowl()
        {
            GreenChickenBowl greenChickenBowl = new GreenChickenBowl();

            Assert.IsAssignableFrom<Bowl>(greenChickenBowl);
            Assert.IsAssignableFrom<IMenuItem>(greenChickenBowl);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            GreenChickenBowl green = new();

            Assert.Equal("Green Chicken Bowl", green.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            GreenChickenBowl green = new();

            Assert.True(green is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the salsa of the GreenChickenBowl property "Salsa"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="salsa">Salsa of the green chicken bowl being changed</param>
        /// <param name="propertyName">The property name of the green chicken bowl that is being changed</param>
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
            GreenChickenBowl green = new();
            Assert.PropertyChanged(green, propertyName, () => {
                green.SalsaChoice = salsa;
            });
        }

        /// <summary>
        /// Checks that changing the ingredients of the GreenChickenBowl property "ExtraIngredients"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="ingredient">Salsa of the green chicken bowl being changed</param>
        /// <param name="propertyName">The property name of the green chicken bowl that is being changed</param>
        [Theory]
        [InlineData(Ingredient.Chicken, "Price")]
        [InlineData(Ingredient.Veggies, "Price")]
        [InlineData(Ingredient.Queso, "Price")]
        [InlineData(Ingredient.BlackBeans, "Price")]
        [InlineData(Ingredient.Guacamole, "Price")]
        [InlineData(Ingredient.SourCream, "Price")]
        [InlineData(Ingredient.Chicken, "Calories")]
        [InlineData(Ingredient.Veggies, "Calories")]
        [InlineData(Ingredient.Queso, "Calories")]
        [InlineData(Ingredient.BlackBeans, "Calories")]
        [InlineData(Ingredient.Guacamole, "Calories")]
        [InlineData(Ingredient.SourCream, "Calories")]
        [InlineData(Ingredient.Chicken, "PreparationInformation")]
        [InlineData(Ingredient.Veggies, "PreparationInformation")]
        [InlineData(Ingredient.Queso, "PreparationInformation")]
        [InlineData(Ingredient.BlackBeans, "PreparationInformation")]
        [InlineData(Ingredient.Guacamole, "PreparationInformation")]
        [InlineData(Ingredient.SourCream, "PreparationInformation")]
        public void ChangingIngredientsShouldNotifyOfPropertyChanges(Ingredient ingredient, string propertyName)
        {
            GreenChickenBowl green = new();

            bool included;
            foreach (IngredientItems i in green.ExtraIngredients)
            {
                if (i.IngredientType == ingredient)
                {
                    included = !i.Included;
                    Assert.PropertyChanged(green, propertyName, () => {
                        i.Included = included;
                    });
                }
            }
        }

        #endregion
    }
}
