using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for CornDogBitesMeal class
    /// </summary>
    public class CornDogBitesMealTests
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
        /// Checks the default values for a new corn-dog bite meal object
        /// </summary>
        [Fact]
        public void CheckDefaultsTest()
        {
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal();

            if (cornDogBitesMeal.SideChoice is Fries f)
            {
                Assert.False(f.Curly);
                Assert.Equal(Size.Kids, f.Size);
            }

            if (cornDogBitesMeal.DrinkChoice is Milk m)
            {
                Assert.False(m.Chocolate);
            }

            Assert.Equal((uint)5, cornDogBitesMeal.ItemCount);
            Assert.Equal(5.99m, cornDogBitesMeal.Price);
            Assert.Equal(660d, cornDogBitesMeal.Calories);
        }

        /// <summary>
        /// Test to check if the milk is not chocolate by default
        /// </summary>
        [Fact]
        public void CheckMilkTest()
        {
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal();

            if (cornDogBitesMeal.DrinkChoice is Milk m)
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
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal();

            if (cornDogBitesMeal.SideChoice is Fries f)
            {
                Assert.False(f.Curly);
                Assert.Equal(Size.Kids, f.Size);
            }
        }

        /// <summary>
        /// Checks that the count property of a new corn-dog bite meal is correctly set
        /// </summary>
        /// <param name="count">The amount of corn-dog bites in the meal</param>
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
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal() { ItemCount = count };

            Assert.Equal(expectedCount, cornDogBitesMeal.ItemCount);
        }

        /// <summary>
        /// Checks the price of a specific corn-dog bite meal is correctly set
        /// </summary>
        /// <param name="count">The amount of corn-dog bites in the meal</param>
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
        public void CheckPriceOfCornDogBitesMeal(uint count, Size sizeOfSideChoice, decimal expectedPrice)
        {
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal()
            {
                ItemCount = count,
                SideChoice = new Fries() { Size = sizeOfSideChoice }
            };

            Assert.Equal(expectedPrice, cornDogBitesMeal.Price);
        }

        /// <summary>
        /// Checks the calories of a specific corn-dog bite meal is correctly set
        /// </summary>
        /// <param name="count">The amount of corn-dog bites in the meal</param>
        /// <param name="sizeOfSideChoice">The size of the side</param>
        /// <param name="expectedCals">The expected price of the meal</param>
        [Theory]
        [InlineData(5, Size.Kids, 660)]
        [InlineData(6, Size.Small, 762)]
        [InlineData(7, Size.Medium, 900)]
        [InlineData(8, Size.Large, 1125)]
        [InlineData(8, Size.Kids, 810)]
        [InlineData(9, Size.Large, 975)]
        [InlineData(100, Size.Medium, 800)]
        [InlineData(4, Size.Medium, 800)]
        public void CheckCaloriesOfCornDogBitesMeal(uint count, Size sizeOfSideChoice, decimal expectedCals)
        {
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal()
            {
                ItemCount = count,
                SideChoice = new Fries() { Size = sizeOfSideChoice }
            };

            Assert.Equal(expectedCals, cornDogBitesMeal.Calories);
        }

        /// <summary>
        /// Checks the preparation information for a corn-dog bite meal
        /// </summary>
        /// <param name="count">The amount of nuggets in a meal</param>
        /// <param name="expectedPrepList">The expected preparation information in a meal</param>
        [Theory]
        [InlineData(5, new string[] { })]
        [InlineData(6, new string[] { "6 Bites" })]
        [InlineData(7, new string[] { "7 Bites" })]
        [InlineData(8, new string[] { "8 Bites" })]
        [InlineData(9, new string[] { })]
        [InlineData(4, new string[] { })]
        [InlineData(100000, new string[] { })]
        [InlineData(3, new string[] { })]
        public void CheckPreparationListInformation(uint count, string[] expectedPrepList)
        {
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal()
            {
                ItemCount = count,
            };

            Assert.All(expectedPrepList, item => Assert.Contains(item, cornDogBitesMeal.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and KidsMeal work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndKidsMeal()
        {
            CornDogBitesMeal cornDogBitesMeal = new CornDogBitesMeal();

            Assert.IsAssignableFrom<KidsMeal>(cornDogBitesMeal);
            Assert.IsAssignableFrom<IMenuItem>(cornDogBitesMeal);

            Assert.IsAssignableFrom<Side>(cornDogBitesMeal.SideChoice);
            Assert.IsAssignableFrom<IMenuItem>(cornDogBitesMeal.SideChoice);

            Assert.IsAssignableFrom<Drink>(cornDogBitesMeal.DrinkChoice);
            Assert.IsAssignableFrom<IMenuItem>(cornDogBitesMeal.DrinkChoice);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            CornDogBitesMeal corn = new();

            Assert.Equal("Corn Dog Bites Kids Meal", corn.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            CornDogBitesMeal corn = new();

            Assert.True(corn is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the count of the CornDogBitesMeal property "ItemCount"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="count">The amount of bites in a meal</param>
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
            CornDogBitesMeal cornDogBites = new CornDogBitesMeal();
            Assert.PropertyChanged(cornDogBites, propertyName, () => {
                cornDogBites.ItemCount = count;
            });
        }

        /// <summary>
        /// Checks that changing the size of the SideChoice in the CornDogBitesMeal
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

            CornDogBitesMeal cornDogBites = new CornDogBitesMeal();
            Assert.PropertyChanged(cornDogBites, propertyName, () => {
                cornDogBites.SideChoice = sideChoice;
            });
        }

        /// <summary>
        /// Checks that changing the size of the DrinkChoice in the CornDogBitesMeal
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

            CornDogBitesMeal cornDogBites = new CornDogBitesMeal();
            Assert.PropertyChanged(cornDogBites, propertyName, () => {
                cornDogBites.DrinkChoice = drinkChoice;
            });
        }

        #endregion
    }
}
