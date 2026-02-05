using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the SlidersMeal class
    /// </summary>
    public class SlidersMealTests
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
        /// Checks the default values for a new slider meal object
        /// </summary>
        [Fact]
        public void CheckDefaultsTest()
        {
            SlidersMeal slidersMeal = new SlidersMeal();

            Assert.Equal((uint)2, slidersMeal.ItemCount);
            Assert.Equal(5.99m, slidersMeal.Price);
            Assert.Equal(710d, slidersMeal.Calories);
        }

        /// <summary>
        /// Test to check if the milk is not chocolate by default
        /// </summary>
        [Fact]
        public void CheckMilkTest()
        {
            SlidersMeal slidersMeal = new SlidersMeal();

            if (slidersMeal.DrinkChoice is Milk m)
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
            SlidersMeal slidersMeal = new SlidersMeal();

            if (slidersMeal.SideChoice is Fries f)
            {
                Assert.False(f.Curly);
            }
        }

        /// <summary>
        /// Checks that the count property of a new slider meal is correctly set
        /// </summary>
        /// <param name="count">The amount of sliders in the meal</param>
        /// <param name="expectedCount">The expected value the count property should be set to</param>
        [Theory]
        [InlineData(2, 2)]
        //Specific required test case
        [InlineData(3, 3)]
        [InlineData(4, 4)]
        [InlineData(5, 2)]
        [InlineData(6, 2)]
        [InlineData(7, 2)]
        [InlineData(1000000, 2)]
        [InlineData(1, 2)]
        public void CheckCountProperty(uint count, uint expectedCount)
        {
            SlidersMeal slidersMeal = new SlidersMeal() { ItemCount = count };

            Assert.Equal(expectedCount, slidersMeal.ItemCount);
        }

        /// <summary>
        /// Checks the price of a slider bite meal is correctly set
        /// </summary>
        /// <param name="count">The amount of sliders in the meal</param>
        /// <param name="sizeOfSideChoice">The size of the side</param>
        /// <param name="expectedPrice">The expected price of the meal</param>
        [Theory]
        [InlineData(2, Size.Kids, 5.99)]
        [InlineData(3, Size.Small, 8.49)]
        [InlineData(4, Size.Medium, 10.99)]
        [InlineData(5, Size.Large, 7.49)]
        [InlineData(6, Size.Kids, 5.99)]
        //Specific required test case
        [InlineData(3, Size.Large, 9.49)]
        [InlineData(100, Size.Medium, 6.99)]
        [InlineData(1, Size.Medium, 6.99)]
        public void CheckPriceOfSlidersMeal(uint count, Size sizeOfSideChoice, decimal expectedPrice)
        {
            SlidersMeal slidersMeal = new SlidersMeal()
            {
                ItemCount = count,
                SideChoice = new Fries() { Size = sizeOfSideChoice }
            };

            Assert.Equal(expectedPrice, slidersMeal.Price);
        }

        /// <summary>
        /// Checks the calories of a specific slider meal is correctly set
        /// </summary>
        /// <param name="count">The amount of sliders in the meal</param>
        /// <param name="hasCheese">Whether or not the sliders have american cheese</param>
        /// <param name="sizeOfSideChoice">The size of the side</param>
        /// <param name="expectedCals">The expected price of the meal</param>
        [Theory]
        [InlineData(2, true, Size.Kids, 710)]
        [InlineData(3, true, Size.Small, 912)]
        [InlineData(4, false, Size.Medium, 1130)]
        [InlineData(5, false, Size.Large, 945)]
        [InlineData(6, true, Size.Kids, 710)]
        //Specific required test case
        [InlineData(3, false, Size.Large, 1235)]
        [InlineData(100, true, Size.Medium, 850)]
        [InlineData(70, false, Size.Medium, 770)]
        public void CheckCaloriesOfSlidersMeal(uint count, bool hasCheese, Size sizeOfSideChoice, decimal expectedCals)
        {
            SlidersMeal slidersMeal = new SlidersMeal()
            {
                ItemCount = count,
                AmericanCheese = hasCheese,
                SideChoice = new Fries() { Size = sizeOfSideChoice }
            };

            Assert.Equal(expectedCals, slidersMeal.Calories);
        }

        /// <summary>
        /// Checks the preparation information for a slider meal
        /// </summary>
        /// <param name="count">The amount of slider in a meal</param>
        /// <param name="hasCheese">Whether or not the sliders have american cheese</param>
        /// <param name="expectedPrepList">The expected preparation information in a meal</param>
        [Theory]
        [InlineData(2, true, new string[] { })]
        [InlineData(2, false, new string[] { "Hold American Cheese" })]
        //Specific required test case
        [InlineData(3, false, new string[] { "3 Sliders", "Hold American Cheese" })]
        [InlineData(4, true, new string[] { "4 Sliders" })]
        [InlineData(5, false, new string[] { "Hold American Cheese" })]
        [InlineData(6, false, new string[] { "Hold American Cheese" })]
        [InlineData(100000, false, new string[] { "Hold American Cheese" })]
        [InlineData(999, true, new string[] { })]
        public void CheckPreparationListInformation(uint count, bool hasCheese, string[] expectedPrepList)
        {
            SlidersMeal slidersMeal = new SlidersMeal()
            {
                ItemCount = count,
                AmericanCheese = hasCheese
            };

            Assert.All(expectedPrepList, item => Assert.Contains(item, slidersMeal.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and KidsMeal work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndKidsMeal()
        {
            SlidersMeal slidersMeal = new SlidersMeal();

            Assert.IsAssignableFrom<KidsMeal>(slidersMeal);
            Assert.IsAssignableFrom<IMenuItem>(slidersMeal);

            Assert.IsAssignableFrom<Side>(slidersMeal.SideChoice);
            Assert.IsAssignableFrom<IMenuItem>(slidersMeal.SideChoice);

            Assert.IsAssignableFrom<Drink>(slidersMeal.DrinkChoice);
            Assert.IsAssignableFrom<IMenuItem>(slidersMeal.DrinkChoice);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            SlidersMeal sliders = new();

            Assert.Equal("Sliders Kids Meal", sliders.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            SlidersMeal sliders = new();

            Assert.True(sliders is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the count of the SlidersMeal property "ItemCount"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="count">The amount of sliders in a meal</param>
        /// <param name="propertyName">The expected propertyName to be changed</param>
        [Theory]
        [InlineData(2, "ItemCount")]
        [InlineData(2, "Calories")]
        [InlineData(2, "Price")]
        [InlineData(2, "PreparationInformation")]
        [InlineData(3, "ItemCount")]
        [InlineData(3, "Calories")]
        [InlineData(3, "Price")]
        [InlineData(3, "PreparationInformation")]
        [InlineData(4, "ItemCount")]
        [InlineData(4, "Calories")]
        [InlineData(4, "Price")]
        [InlineData(4, "PreparationInformation")]
        public void ChangingItemCountShouldNotifyPropertyChanges(uint count, string propertyName)
        {
            SlidersMeal sliders = new SlidersMeal();
            Assert.PropertyChanged(sliders, propertyName, () => {
                sliders.ItemCount = count;
            });
        }

        /// <summary>
        /// Checks that changing the size of the SideChoice in the SlidersMeal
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

            SlidersMeal sliders = new SlidersMeal();
            Assert.PropertyChanged(sliders, propertyName, () => {
                sliders.SideChoice = sideChoice;
            });
        }

        /// <summary>
        /// Checks that changing the size of the DrinkChoice in the SlidersMeal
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

            SlidersMeal sliders = new SlidersMeal();
            Assert.PropertyChanged(sliders, propertyName, () => {
                sliders.DrinkChoice = drinkChoice;
            });
        }

        #endregion
    }
}
