using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the ChickenNuggetsMeal class
    /// </summary>
    public class ChickenNuggetsMealTests
    {
        #region MockMenuItems

        /// <summary>
        /// Mock Side Menu Item for testing purposes
        /// </summary>
        internal class MockSideMenuItem : Side
        {
            /// <summary>
            /// Name of the MockSide
            /// </summary>
            public override string Name => "Mock Side Menu Item";

            /// <summary>
            /// Description of the MockSide
            /// </summary>
            public override string Description => "An imitation side menu item";

            /// <summary>
            /// Size of the mock side
            /// </summary>
            public override Size Size { get; set; }

            public MockSideMenuItem() : base(350) //Made the base calories for this mock side menu item 350 - similar to that of fries
            {
            }
        }

        /// <summary>
        /// Mock Drink Menu Item for testing purposes
        /// </summary>
        internal class MockDrinkMenuItem : Drink
        {
            /// <summary>
            /// The name of this mock drink
            /// </summary>
            public override string Name => "Mock Drink Menu Item";

            /// <summary>
            /// The description of this mock drink
            /// </summary>
            public override string Description => "An imitation mock menu item";

            

            /// <summary>
            /// The size of the mock drink
            /// </summary>
            public override Size DrinkSize { get; set; }

            /// <summary>
            /// Whether or not this drink contains ice
            /// </summary>
            public bool Ice { get; set; }

            /// <summary>
            /// The preparation information for this mock drink
            /// </summary>
            public override IEnumerable<string> PreparationInformation
            {
                get
                {
                    List<string> instructions = new();

                    switch (DrinkSize)
                    {
                        case Size.Kids:
                            instructions.Add("Kids");
                            break;
                        case Size.Small:
                            instructions.Add("Small");
                            break;
                        case Size.Medium:
                            instructions.Add("Medium");
                            break;
                        case Size.Large:
                            instructions.Add("Large");
                            break;
                    }

                    if (!Ice) { instructions.Add("Hold Ice"); }

                    return instructions;
                }
            }

            public MockDrinkMenuItem()
            {
            }
        }

        #endregion

        /// <summary>
        /// Checks the default values for a new chicken nugget meal object
        /// </summary>
        [Fact]
        public void CheckDefaultsTest()
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal();

            Assert.Equal((uint)5, chickenNuggetMeal.ItemCount);
            Assert.Equal(5.99m, chickenNuggetMeal.Price);
            Assert.Equal(710d, chickenNuggetMeal.Calories);
        }

        /// <summary>
        /// Test to check if the milk is not chocolate by default
        /// </summary>
        [Fact]
        public void CheckMilkTest()
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal();

            if (chickenNuggetMeal.DrinkChoice is Milk m)
            {
                Assert.False(m.Chocolate);
            }
        }

        /// <summary>
        /// Test to check if the side is fries and is not curly as well as a kids size
        /// </summary>
        [Fact]
        public void CheckSideChoiceTest()
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal();

            if (chickenNuggetMeal.SideChoice is Fries f)
            {
                Assert.False(f.Curly);
                Assert.Equal(Size.Kids, f.Size);
            }
        }

        /// <summary>
        /// Checks that the count property of a new chicken nugget meal is correctly set
        /// </summary>
        /// <param name="count">The amount of nuggets in the meal</param>
        /// <param name="expectedCount">The expected value the count property should be set to</param>
        [Theory]
        [InlineData(4, 5)]
        [InlineData(5, 5)]
        [InlineData(6, 6)]
        [InlineData(7, 7)]
        [InlineData(8, 8)]
        [InlineData(9, 5)]
        [InlineData(1000000, 5)]
        [InlineData(0, 5)]
        public void CheckCountProperty(uint count, uint expectedCount)
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal() { ItemCount = count };

            Assert.Equal(expectedCount, chickenNuggetMeal.ItemCount);
        }

        /// <summary>
        /// Checks the price of a specific chicken nugget meal is correctly set
        /// </summary>
        /// <param name="count">The amount of nuggets in the meal</param>
        /// <param name="sizeOfSideChoice">The size of the side</param>
        /// <param name="expectedPrice">The expected price of the meal</param>
        [Theory]
        [InlineData(5, Size.Kids, 5.99)]
        [InlineData(6, Size.Small, 7.24)]
        [InlineData(7, Size.Medium, 8.49)]
        [InlineData(8, Size.Large, 9.74)]
        [InlineData(8, Size.Kids, 8.24)]
        [InlineData(9, Size.Large, 7.49)]
        [InlineData(100, Size.Medium, 6.99)]
        [InlineData(4, Size.Medium, 6.99)]
        public void CheckPriceOfChickenNuggetMeal(uint count, Size sizeOfSideChoice, decimal expectedPrice)
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal()
            {
                ItemCount = count,
                SideChoice = new Fries() { Size = sizeOfSideChoice }
            };

            Assert.Equal(expectedPrice, chickenNuggetMeal.Price);
        }

        /// <summary>
        /// Checks the price of a specific chicken nugget meal is correctly set
        /// </summary>
        /// <param name="count">The amount of nuggets in the meal</param>
        /// <param name="sizeOfSideChoice">The size of the side</param>
        /// <param name="expectedCals">The expected price of the meal</param>
        [Theory]
        [InlineData(5, Size.Kids, 710)]
        [InlineData(6, Size.Small, 822)]
        [InlineData(7, Size.Medium, 970)]
        [InlineData(8, Size.Large, 1205)]
        [InlineData(8, Size.Kids, 890)]
        [InlineData(9, Size.Large, 1025)]
        [InlineData(100, Size.Medium, 850)]
        [InlineData(4, Size.Medium, 850)]
        public void CheckCaloriesOfChickenNuggetMeal(uint count, Size sizeOfSideChoice, decimal expectedCals)
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal()
            {
                ItemCount = count,
                SideChoice = new Fries() { Size = sizeOfSideChoice }
            };

            Assert.Equal(expectedCals, chickenNuggetMeal.Calories);
        }

        /// <summary>
        /// Checks the preparation information for a chicken nugget meal
        /// </summary>
        /// <param name="count">The amount of nuggets in a meal</param>
        /// <param name="expectedPrepList">The expected preparation information in a meal</param>
        [Theory]
        [InlineData(5, new string[] { })]
        [InlineData(6, new string[] { "6 Nuggets" })]
        [InlineData(7, new string[] { "7 Nuggets" })]
        [InlineData(8, new string[] { "8 Nuggets" })]
        [InlineData(9, new string[] { })]
        [InlineData(4, new string[] { })]
        [InlineData(100000, new string[] { })]
        [InlineData(3, new string[] { })]
        public void CheckPreparationListInformation(uint count, string[] expectedPrepList)
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal()
            {
                ItemCount = count,
            };

            Assert.All(expectedPrepList, item => Assert.Contains(item, chickenNuggetMeal.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and KidsMeal work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndKidsMeal()
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal();

            Assert.IsAssignableFrom<KidsMeal>(chickenNuggetMeal);
            Assert.IsAssignableFrom<IMenuItem>(chickenNuggetMeal);

            Assert.IsAssignableFrom<Side>(chickenNuggetMeal.SideChoice);
            Assert.IsAssignableFrom<IMenuItem>(chickenNuggetMeal.SideChoice);

            Assert.IsAssignableFrom<Drink>(chickenNuggetMeal.DrinkChoice);
            Assert.IsAssignableFrom<IMenuItem>(chickenNuggetMeal.DrinkChoice);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            ChickenNuggetsMeal chicken = new();

            Assert.Equal("Chicken Nuggets Kids Meal", chicken.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            ChickenNuggetsMeal chicken = new();

            Assert.True(chicken is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the count of the ChickenNuggetsMeal property "ItemCount"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="count">The amount of nuggets in a meal</param>
        /// <param name="propertyName">The expected propertyName to be changed</param>
        [Theory]
        [InlineData(5, "ItemCount")]
        [InlineData(5, "Calories")]
        [InlineData(5, "Price")]
        [InlineData(5, "PreparationInformation")]
        [InlineData(6, "ItemCount")]
        [InlineData(6, "Calories")]
        [InlineData(6, "Price")]
        [InlineData(6, "PreparationInformation")]
        [InlineData(7, "ItemCount")]
        [InlineData(7, "Calories")]
        [InlineData(7, "Price")]
        [InlineData(7, "PreparationInformation")]
        [InlineData(8, "ItemCount")]
        [InlineData(8, "Calories")]
        [InlineData(8, "Price")]
        [InlineData(8, "PreparationInformation")]
        public void ChangingItemCountShouldNotifyPropertyChanges(uint count, string propertyName)
        {
            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal();
            Assert.PropertyChanged(chickenNuggetMeal, propertyName, () => {
                chickenNuggetMeal.ItemCount = count;
            });
        }

        /// <summary>
        /// Checks that changing the size of the SideChoice in the ChickenNuggetsMeal
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="size">The size of the side choice</param>
        /// <param name="propertyName">The expected propertyName to be changed</param>
        [Theory]
        [InlineData(Size.Kids, "SideChoice")]
        [InlineData(Size.Small, "SideChoice")]
        [InlineData(Size.Medium, "SideChoice")]
        [InlineData(Size.Large, "SideChoice")]
        [InlineData(Size.Kids, "Calories")]
        [InlineData(Size.Small, "Calories")]
        [InlineData(Size.Medium, "Calories")]
        [InlineData(Size.Large, "Calories")]
        [InlineData(Size.Kids, "Price")]
        [InlineData(Size.Small, "Price")]
        [InlineData(Size.Medium, "Price")]
        [InlineData(Size.Large, "Price")]
        [InlineData(Size.Kids, "PreparationInformation")]
        [InlineData(Size.Small, "PreparationInformation")]
        [InlineData(Size.Medium, "PreparationInformation")]
        [InlineData(Size.Large, "PreparationInformation")]
        public void ChangingSideChoiceShouldNotifyPropertyChanges(Size size, string propertyName)
        {
            Side sideChoice = new MockSideMenuItem() { Size = size };

            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal();
            Assert.PropertyChanged(chickenNuggetMeal, propertyName, () => {
                chickenNuggetMeal.SideChoice = sideChoice;
            });
        }

        /// <summary>
        /// Checks that changing the size of the DrinkChoice in the ChickenNuggetsMeal
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="size">The size of the drink choice</param>
        /// <param name="propertyName">The expected propertyName to be changed</param>
        [Theory]
        [InlineData(Size.Kids, "DrinkChoice")]
        [InlineData(Size.Small, "DrinkChoice")]
        [InlineData(Size.Medium, "DrinkChoice")]
        [InlineData(Size.Large, "DrinkChoice")]
        [InlineData(Size.Kids, "Calories")]
        [InlineData(Size.Small, "Calories")]
        [InlineData(Size.Medium, "Calories")]
        [InlineData(Size.Large, "Calories")]
        [InlineData(Size.Kids, "Price")]
        [InlineData(Size.Small, "Price")]
        [InlineData(Size.Medium, "Price")]
        [InlineData(Size.Large, "Price")]
        [InlineData(Size.Kids, "PreparationInformation")]
        [InlineData(Size.Small, "PreparationInformation")]
        [InlineData(Size.Medium, "PreparationInformation")]
        [InlineData(Size.Large, "PreparationInformation")]
        public void ChangingDrinkChoiceShouldNotifyPropertyChanges(Size size, string propertyName)
        {
            Drink drinkChoice = new MockDrinkMenuItem() { DrinkSize = size };

            ChickenNuggetsMeal chickenNuggetMeal = new ChickenNuggetsMeal();
            Assert.PropertyChanged(chickenNuggetMeal, propertyName, () => {
                chickenNuggetMeal.DrinkChoice = drinkChoice;
            });
        }

        #endregion

    }
}
