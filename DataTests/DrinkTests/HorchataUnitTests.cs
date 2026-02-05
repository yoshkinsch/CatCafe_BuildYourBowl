using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the Horchata class
    /// </summary>
    public class HorchataUnitTests
    {
        /// <summary>
        /// Test to see that the drink's size is defaulted correctly and can be set correctly
        /// </summary>
        [Fact]
        public void DrinkSizeTest()
        {
            Horchata drink = new Horchata();
            Assert.Equal(Size.Kids, drink.DrinkSize);

            drink.DrinkSize = Size.Large;
            Assert.Equal(Size.Large, drink.DrinkSize);
        }

        /// <summary>
        /// Test to see that the drink has ice in it initially
        /// </summary>
        [Fact]
        public void DrinkHasIceTest()
        {
            Horchata drink = new Horchata();
            Assert.True(drink.Ice);
        }

        /// <summary>
        /// Test to see if the size of the drink correlates with the correct price
        /// </summary>
        /// <param name="sizeToCheck">The size of the drink to test</param>
        /// <param name="expectedPrice">The expected price of the drink</param>
        [Theory]
        [InlineData(Size.Kids, 2.50)]
        [InlineData(Size.Small, 3.00)]
        [InlineData(Size.Medium, 3.50)]
        [InlineData(Size.Large, 4.25)]
        public void PriceIsCorrespondingWithDrinkSizeTest(Size sizeToCheck, decimal expectedPrice)
        {
            Horchata drink = new Horchata() { DrinkSize = sizeToCheck };

            Assert.Equal(expectedPrice, drink.Price);
        }

        /// <summary>
        /// Test to see if the size of the drink correlates to the correct calories
        /// </summary>
        /// <param name="sizeOfDrink">The size of the drink to test</param>
        /// <param name="expectedCalories">The expected number of calories in the drink</param>
        [Theory]
        [InlineData(Size.Kids, 168)]
        [InlineData(Size.Small, 210)]
        [InlineData(Size.Medium, 280)]
        [InlineData(Size.Large, 420)]
        public void CheckToSeeIfCaloriesIsCorrectlyCalculatedTest(Size sizeOfDrink, uint expectedCalories)
        {
            Horchata drink = new Horchata() { DrinkSize = sizeOfDrink };

            Assert.Equal(expectedCalories, drink.Calories);
        }

        /// <summary>
        /// Test that sets ice to false in a horchata drink,
        /// and checks whether or not the calories are set correctly
        /// </summary>
        [Fact]
        public void CheckDrinkCaloriesWithoutIceTest()
        {
            Horchata drink = new Horchata() { DrinkSize = Size.Medium, Ice = false };

            Assert.Equal((uint)310, drink.Calories);
        }

        /// <summary>
        /// Tests a drink to see if the Preparation List is correct
        /// </summary>
        [Fact]
        public void CheckEnumerablePreparationInformationTest()
        {
            //First drink to test
            Horchata drink = new Horchata() { DrinkSize = Size.Kids, Ice = false };
            IEnumerable<string> result = drink.PreparationInformation;
            Assert.Equal(new List<string> { "Kids", "Hold Ice" }, result);
        }

        /// <summary>
        /// Test to check a specific drink's attributes are correctly set
        /// </summary>
        /// <param name="sizeOfDrink">The size of the drink</param>
        /// <param name="iceInDrink">Whether or not there is ice in the drink</param>
        /// <param name="expectedPrepList">The expected items to be in the prep list</param>
        /// <param name="expectedCals">The expected calories of the drink</param>
        /// <param name="expectedPrice">The expected price of the drink</param>
        [Theory]
        [InlineData(Size.Kids, true, new string[] { "Kids" }, 168, 2.50)]
        [InlineData(Size.Small, true, new string[] { "Small" }, 210, 3.00)]
        [InlineData(Size.Medium, true, new string[] { "Medium" }, 280, 3.50)]
        [InlineData(Size.Large, false, new string[] { "Large", "Hold Ice" }, 465, 4.25)]
        public void CheckSpecificDrinkTest(Size sizeOfDrink, bool iceInDrink, string[] expectedPrepList, uint expectedCals, decimal expectedPrice)
        {
            Horchata drink = new Horchata() { DrinkSize = sizeOfDrink, Ice = iceInDrink };

            Assert.Equal(expectedCals, drink.Calories);
            Assert.Equal(expectedPrice, drink.Price);
            Assert.Equal(expectedPrepList, drink.PreparationInformation);
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Drink work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndDrink()
        {
            Horchata drink = new Horchata();

            Assert.IsAssignableFrom<Drink>(drink);
            Assert.IsAssignableFrom<IMenuItem>(drink);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            Horchata horchata = new();

            Assert.Equal("Horchata", horchata.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            Horchata horchata = new();

            Assert.True(horchata is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the size of the Horchata property "Size"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="size">Size of the horchata being changed</param>
        /// <param name="propertyName">The property name of the horchata that is being changed</param>
        [Theory]
        [InlineData(Size.Kids, "DrinkSize")]
        [InlineData(Size.Small, "DrinkSize")]
        [InlineData(Size.Medium, "DrinkSize")]
        [InlineData(Size.Large, "DrinkSize")]
        [InlineData(Size.Kids, "Price")]
        [InlineData(Size.Small, "Price")]
        [InlineData(Size.Medium, "Price")]
        [InlineData(Size.Large, "Price")]
        [InlineData(Size.Kids, "Calories")]
        [InlineData(Size.Small, "Calories")]
        [InlineData(Size.Medium, "Calories")]
        [InlineData(Size.Large, "Calories")]
        [InlineData(Size.Kids, "PreparationInformation")]
        [InlineData(Size.Small, "PreparationInformation")]
        [InlineData(Size.Medium, "PreparationInformation")]
        [InlineData(Size.Large, "PreparationInformation")]
        public void ChangingSizeShouldNotifyOfPropertyChanges(Size size, string propertyName)
        {
            Horchata horchata = new();
            Assert.PropertyChanged(horchata, propertyName, () => {
                horchata.DrinkSize = size;
            });
        }

        /// <summary>
        /// Checks that PropertyChanged is invoked when Ice is changed
        /// </summary>
        /// <param name="hasIce">Whether or not the drink has ice</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(true, "Ice")]
        [InlineData(false, "Ice")]
        [InlineData(true, "Calories")]
        [InlineData(false, "Calories")]
        [InlineData(true, "PreparationInformation")]
        [InlineData(false, "PreparationInformation")]
        public void ChangingIceShouldNotifyPropertyChanges(bool hasIce, string propertyName)
        {
            Horchata horchata = new();
            Assert.PropertyChanged(horchata, propertyName, () => {
                horchata.Ice = hasIce;
            });
        }

        #endregion
    }
}
