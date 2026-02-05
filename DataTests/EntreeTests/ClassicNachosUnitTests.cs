using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// Tests for the ClassicNachos class
    /// </summary>
    public class ClassicNachosUnitTests
    {
        /// <summary>
        /// Test to check the defaults for classic nachos
        /// </summary>
        [Fact]
        public void CheckDefaultsForBowl()
        {
            ClassicNachos chickenFajitaNacho = new ClassicNachos();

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

            Assert.Equal((uint)710, chickenFajitaNacho.Calories);
            Assert.Equal((decimal)12.99, chickenFajitaNacho.Price);
        }

        /// <summary>
        /// Checks specific ClassicNacho's calories and prices are correctly calculated
        /// </summary>
        /// <param name="hasSteak">Whether the nachos has steak or not</param>
        /// <param name="hasChicken">Whether the nachos has Chicken or not</param>
        /// <param name="hasQueso">Whether the nachos has queso or not</param>
        /// <param name="salsaInNachos">What type of salsa is in the nachos</param>
        /// <param name="hasGuacamole">Whether the nachos has guacamole or not</param>
        /// <param name="hasSourCream">Whether the nachos has sour cream or not</param>
        /// <param name="expectedCals">The expected calories in the nachos</param>
        /// <param name="expectedPrice">The expected price of the nachos</param>
        [Theory]
        [InlineData(false, false, false, Salsa.None, false, false, 250, 12.99)] //No ingredients in the nachos
        [InlineData(true, false, false, Salsa.Mild, false, false, 450, 12.99)]
        [InlineData(true, true, false, Salsa.Mild, false, false, 600, 12.99)]
        [InlineData(true, true, true, Salsa.Medium, false, false, 710, 12.99)]
        [InlineData(true, true, true, Salsa.Hot, true, false, 860, 13.99)]
        [InlineData(true, true, true, Salsa.Green, true, true, 960, 13.99)] //Every ingredient in the nachos
        [InlineData(false, false, false, Salsa.Green, true, true, 520, 13.99)]
        [InlineData(false, false, true, Salsa.Hot, false, false, 380, 12.99)]
        public void CheckChangeOfIngredientsForCaloriesAndPrice(bool hasSteak, bool hasChicken, bool hasQueso, Salsa salsaInNachos,
                                                                bool hasGuacamole, bool hasSourCream, uint expectedCals, decimal expectedPrice)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Steak) { Included = hasSteak, Default = true },
                new IngredientItems(Ingredient.Chicken) { Included = hasChicken, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = false },
            };

            ClassicNachos classicNachos = new ClassicNachos(salsaInNachos, ingredients);

            Assert.Equal(expectedCals, classicNachos.Calories);
            Assert.Equal(expectedPrice, classicNachos.Price);
        }

        /// <summary>
        /// Tests that the preparation list for nachos correctly contains all necessary information
        /// </summary>
        /// <param name="hasSteak">Whether or not the nachos have steak</param>
        /// <param name="hasChicken">Whether or not the nachos have chicken</param>
        /// <param name="hasQueso">Whether or not the nachos have queso</param>
        /// <param name="salsaInNachos">Type of salsa in the nachos</param>
        /// <param name="hasGuacamole">Whether or not the nachos have guacamole</param>
        /// <param name="hasSourCream">Whether or not the nachos have sour cream</param>
        /// <param name="expectedPrepList">The expected preparation list for the nachos</param>
        [Theory]
        [InlineData(false, false, false, Salsa.None, false, false, new string[] { "Hold Steak", "Hold Chicken", "Hold Queso", "Hold Salsa" })] //No ingredients in the nachos
        [InlineData(true, false, false, Salsa.Mild, false, false, new string[] { "Hold Chicken", "Hold Queso", "Swap Mild Salsa" })]
        [InlineData(true, true, false, Salsa.Mild, false, false, new string[] { "Hold Queso", "Swap Mild Salsa" })]
        [InlineData(true, true, true, Salsa.Medium, false, false, new string[] { })]
        [InlineData(true, true, true, Salsa.Hot, true, false, new string[] { "Swap Hot Salsa", "Add Guacamole" })]
        [InlineData(true, true, true, Salsa.Green, true, true, new string[] { "Swap Green Salsa", "Add Guacamole", "Add Sour Cream" })] //Every ingredient in the nachos
        [InlineData(false, false, false, Salsa.Green, true, true, new string[] {"Hold Steak", "Hold Chicken", "Hold Queso", "Swap Green Salsa" })]
        [InlineData(false, false, true, Salsa.Hot, false, false, new string[] { "Hold Steak", "Hold Chicken", "Swap Hot Salsa", })]
        public void CheckPreparationListInformation(bool hasSteak, bool hasChicken, bool hasQueso, Salsa salsaInNachos,
                                                    bool hasGuacamole, bool hasSourCream, string[] expectedPrepList)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Steak) { Included = hasSteak, Default = true },
                new IngredientItems(Ingredient.Chicken) { Included = hasChicken, Default = true },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = false },
            };

            ClassicNachos classicNachos = new ClassicNachos(salsaInNachos, ingredients);

            Assert.All(expectedPrepList, item => Assert.Contains(item, classicNachos.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Nachos work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndNachos()
        {
            ClassicNachos classicNachos = new ClassicNachos();

            Assert.IsAssignableFrom<Nachos>(classicNachos);
            Assert.IsAssignableFrom<IMenuItem>(classicNachos);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            ClassicNachos classic = new();

            Assert.Equal("Classic Nachos", classic.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            ClassicNachos classic = new();

            Assert.True(classic is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the salsa of the ClassicNachos property "Salsa"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="salsa">Salsa of the classic nachos being changed</param>
        /// <param name="propertyName">The property name of the classic nachos that is being changed</param>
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
            ClassicNachos classic = new();
            Assert.PropertyChanged(classic, propertyName, () => {
                classic.SalsaChoice = salsa;
            });
        }

        /// <summary>
        /// Checks that changing the ingredients of the ClassicNachos property "ExtraIngredients"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="ingredient">Salsa of the classic nachos being changed</param>
        /// <param name="propertyName">The property name of the classic nachos that is being changed</param>
        [Theory]
        [InlineData(Ingredient.Steak, "Price")]
        [InlineData(Ingredient.Chicken, "Price")]
        [InlineData(Ingredient.Queso, "Price")]
        [InlineData(Ingredient.Guacamole, "Price")]
        [InlineData(Ingredient.SourCream, "Price")]
        [InlineData(Ingredient.Steak, "Calories")]
        [InlineData(Ingredient.Chicken, "Calories")]
        [InlineData(Ingredient.Queso, "Calories")]
        [InlineData(Ingredient.Guacamole, "Calories")]
        [InlineData(Ingredient.SourCream, "Calories")]
        [InlineData(Ingredient.Steak, "PreparationInformation")]
        [InlineData(Ingredient.Chicken, "PreparationInformation")]
        [InlineData(Ingredient.Queso, "PreparationInformation")]
        [InlineData(Ingredient.Guacamole, "PreparationInformation")]
        [InlineData(Ingredient.SourCream, "PreparationInformation")]
        public void ChangingIngredientsShouldNotifyOfPropertyChanges(Ingredient ingredient, string propertyName)
        {
            ClassicNachos classic = new();

            bool included;
            foreach (IngredientItems i in classic.ExtraIngredients)
            {
                if (i.IngredientType == ingredient)
                {
                    included = !i.Included;
                    Assert.PropertyChanged(classic, propertyName, () => {
                        i.Included = included;
                    });
                }
            }
        }

        #endregion
    }
}
