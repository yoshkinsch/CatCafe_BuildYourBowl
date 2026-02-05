using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// Tests for the CarnitasBowl class
    /// </summary>
    public class CarnitasBowlUnitTests
    {
        /// <summary>
        /// Test to check if a new bowl has the correct defaults
        /// </summary>
        [Fact]
        public void CheckDefaultsForBowl()
        {
            CarnitasBowl carnitaBowl = new CarnitasBowl();

            Assert.Equal(Salsa.Medium, carnitaBowl.SalsaChoice);

            foreach(IngredientItems item in carnitaBowl.ExtraIngredients)
            {
                if(item.Default == true)
                {
                    Assert.True(item.Included);
                }
                else
                {
                    Assert.False(item.Included);
                }
            }

            Assert.Equal((uint)680, carnitaBowl.Calories);
            Assert.Equal((decimal)9.99, carnitaBowl.Price);
        }

        /// <summary>
        /// Checks specific Carnita bowl's calories and prices are correctly calculated
        /// </summary>
        /// <param name="hasCarnitas">Whether the bowl has carnitas or not</param>
        /// <param name="hasVeggies">Whether the bowl has vegetables or not</param>
        /// <param name="hasQueso">Whether the bowl has queso or not</param>
        /// <param name="hasPintoBeans">Whether the bowl has pinto beans or not</param>
        /// <param name="salsaInBowl">What type of salsa is in the bowl</param>
        /// <param name="hasGuacamole">Whether the bowl has guacamole or not</param>
        /// <param name="hasSourCream">Whether the bowl has sour cream or not</param>
        /// <param name="expectedCals">The expected calories in the bowl</param>
        /// <param name="expectedPrice">The expected price of the bowl</param>
        [Theory]
        [InlineData(false, false, false, false, Salsa.None, false, false, 210, 9.99)] //No ingredients in the bowl
        [InlineData(true, false, false, false, Salsa.Mild, false, false, 440, 9.99)]
        [InlineData(true, true, false, false, Salsa.Mild, false, false, 460, 9.99)]
        [InlineData(true, true, true, false, Salsa.Medium, false, false, 570, 9.99)]
        [InlineData(true, true, true, true, Salsa.Medium, false, false, 700, 9.99)]
        [InlineData(true, true, true, true, Salsa.Hot, true, false, 850, 10.99)]
        [InlineData(true, true, true, true, Salsa.Green, true, true, 950, 10.99)] //Every ingredient in the bowl
        //Specific required test case
        [InlineData(false, true, false, false, Salsa.Medium, true, true, 500, 10.99)]
        public void CheckChangeOfIngredientsForCaloriesAndPrice(bool hasCarnitas, bool hasVeggies, bool hasQueso, bool hasPintoBeans, Salsa salsaInBowl, 
                                                                bool hasGuacamole, bool hasSourCream, uint expectedCals, decimal expectedPrice)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Carnitas) { Included = hasCarnitas, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = false },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.PintoBeans) { Included = hasPintoBeans, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = false},
            };

            CarnitasBowl carnitaBowl = new CarnitasBowl(salsaInBowl, ingredients);

            Assert.Equal(expectedCals, carnitaBowl.Calories);
            Assert.Equal(expectedPrice, carnitaBowl.Price);
        }

        /// <summary>
        /// Tests that the preparation list for a bowl correctly contains all necessary information
        /// </summary>
        /// <param name="hasCarnitas">Whether the bowl has carnitas or not</param>
        /// <param name="hasVeggies">Whether the bowl has vegetables or not</param>
        /// <param name="hasQueso">Whether the bowl has queso or not</param>
        /// <param name="hasPintoBeans">Whether the bowl has pinto beans or not</param>
        /// <param name="salsaInBowl">What type of salsa is in the bowl</param>
        /// <param name="hasGuacamole">Whether the bowl has guacamole or not</param>
        /// <param name="hasSourCream">Whether the bowl has sour cream or not</param>
        /// <param name="expectedPrepList">The expected prep list of the bowl</param>
        [Theory]
        [InlineData(false, false, false, false, Salsa.None, false, false, new string[] { "Hold Carnitas", "Hold Queso", "Hold Pinto Beans", "Hold Salsa" })] //No ingredients in the bowl
        [InlineData(true, false, false, false, Salsa.Mild, false, false, new string[] { "Hold Queso", "Hold Pinto Beans", "Swap Mild Salsa" })]
        [InlineData(true, true, false, false, Salsa.Mild, false, false, new string[] { "Add Veggies", "Hold Queso", "Hold Pinto Beans", "Swap Mild Salsa" })]
        [InlineData(true, true, true, false, Salsa.Medium, false, false, new string[] { "Add Veggies", "Hold Pinto Beans" })]
        [InlineData(true, true, true, true, Salsa.Medium, false, false, new string[] { "Add Veggies" })]
        [InlineData(true, true, true, true, Salsa.Hot, true, false, new string[] { "Add Veggies", "Add Guacamole", "Swap Hot Salsa" })]
        [InlineData(true, true, true, true, Salsa.Green, true, true, new string[] { "Add Veggies", "Add Guacamole", "Add Sour Cream", "Swap Green Salsa" })] //Every ingredients in the bowl
        [InlineData(true, false, true, false, Salsa.Hot, true, false, new string[] { "Hold Pinto Beans", "Hold Pinto Beans", "Add Guacamole", "Swap Hot Salsa" })]
        //Specific required test case
        [InlineData(false, true, false, false, Salsa.Medium, true, true, new string[] { "Hold Carnitas", "Add Veggies","Hold Queso", "Hold Pinto Beans", "Add Guacamole", "Add Sour Cream" })]
        public void CheckPreparationListInformation(bool hasCarnitas, bool hasVeggies, bool hasQueso, bool hasPintoBeans, Salsa salsaInBowl,
                                                    bool hasGuacamole, bool hasSourCream, string[] expectedPrepList)
        {
            List<IngredientItems> ingredients = new List<IngredientItems>()
            {
                new IngredientItems(Ingredient.Carnitas) { Included = hasCarnitas, Default = true },
                new IngredientItems(Ingredient.Veggies) { Included = hasVeggies, Default = false },
                new IngredientItems(Ingredient.Queso) { Included = hasQueso, Default = true },
                new IngredientItems(Ingredient.PintoBeans) { Included = hasPintoBeans, Default = true },
                new IngredientItems(Ingredient.Guacamole) { Included = hasGuacamole, Default = false },
                new IngredientItems(Ingredient.SourCream) {Included = hasSourCream, Default = false},
            };

            CarnitasBowl carnitaBowl = new CarnitasBowl(salsaInBowl, ingredients);

            Assert.All(expectedPrepList, item => Assert.Contains(item, carnitaBowl.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Bowl work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndBowl()
        {
            CarnitasBowl carnitaBowl = new CarnitasBowl();

            Assert.IsAssignableFrom<Bowl>(carnitaBowl);
            Assert.IsAssignableFrom<IMenuItem>(carnitaBowl);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            CarnitasBowl carnita = new();

            Assert.Equal("Carnitas Bowl", carnita.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            CarnitasBowl carnitas = new();

            Assert.True(carnitas is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the salsa of the CarnitasBowl property "Salsa"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="salsa">Salsa of the carnitas bowl being changed</param>
        /// <param name="propertyName">The property name of the carnitas bowl that is being changed</param>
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
            CarnitasBowl carnita = new();
            Assert.PropertyChanged(carnita, propertyName, () => {
                carnita.SalsaChoice = salsa;
            });
        }

        /// <summary>
        /// Checks that changing the ingredients of the CarnitasBowl property "ExtraIngredients"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="ingredient">Salsa of the carnitas bowl being changed</param>
        /// <param name="propertyName">The property name of the carnitas bowl that is being changed</param>
        [Theory]
        [InlineData(Ingredient.Carnitas, "Price")]
        [InlineData(Ingredient.Veggies, "Price")]
        [InlineData(Ingredient.Queso, "Price")]
        [InlineData(Ingredient.PintoBeans, "Price")]
        [InlineData(Ingredient.Guacamole, "Price")]
        [InlineData(Ingredient.SourCream, "Price")]
        [InlineData(Ingredient.Carnitas, "Calories")]
        [InlineData(Ingredient.Veggies, "Calories")]
        [InlineData(Ingredient.Queso, "Calories")]
        [InlineData(Ingredient.PintoBeans, "Calories")]
        [InlineData(Ingredient.Guacamole, "Calories")]
        [InlineData(Ingredient.SourCream, "Calories")]
        [InlineData(Ingredient.Carnitas, "PreparationInformation")]
        [InlineData(Ingredient.Veggies, "PreparationInformation")]
        [InlineData(Ingredient.Queso, "PreparationInformation")]
        [InlineData(Ingredient.PintoBeans, "PreparationInformation")]
        [InlineData(Ingredient.Guacamole, "PreparationInformation")]
        [InlineData(Ingredient.SourCream, "PreparationInformation")]
        public void ChangingIngredientsShouldNotifyOfPropertyChanges(Ingredient ingredient, string propertyName)
        {
            CarnitasBowl carnita = new();

            bool included;
            foreach(IngredientItems i in carnita.ExtraIngredients)
            {
                if(i.IngredientType == ingredient)
                {
                    included = !i.Included;
                    Assert.PropertyChanged(carnita, propertyName, () => {
                        i.Included = included;
                    });
                }
            }
        }

        #endregion
    }
}