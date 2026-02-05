using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the AguaFresca class
    /// </summary>
    public class AguaFrescaUnitTests
    {
        /// <summary>
        /// Test to see that the drink's flavor is defaulted correctly and can be set correctly
        /// </summary>
        [Fact]
        public void DrinkFlavorTest()
        {
            AguaFresca drink = new AguaFresca();
            Assert.Equal(Flavor.Limonada, drink.DrinkFlavor);

            drink.DrinkFlavor = Flavor.Lime;
            Assert.Equal(Flavor.Lime, drink.DrinkFlavor);
        }

        /// <summary>
        /// Test to see that the drink's size is defaulted correctly and can be set correctly
        /// </summary>
        [Fact]
        public void DrinkSizeTest()
        {
            AguaFresca drink = new AguaFresca();
            Assert.Equal(Size.Medium, drink.DrinkSize);

            drink.DrinkSize = Size.Large;
            Assert.Equal(Size.Large, drink.DrinkSize);
        }

        /// <summary>
        /// Test to see that the drink has ice in it initially
        /// </summary>
        [Fact]
        public void DrinkHasIceTest()
        {
            AguaFresca drink = new AguaFresca();
            Assert.True(drink.Ice);
        }

        /// <summary>
        /// Test to see if the size of the drink correlates with the correct price
        /// </summary>
        /// <param name="sizeToCheck">The size of the drink to test</param>
        /// <param name="expectedPrice">The expected price of the drink</param>
        [Theory]
        [InlineData(Size.Kids, 2.00)]
        [InlineData(Size.Small, 2.50)]
        [InlineData(Size.Medium, 3.00)]
        [InlineData(Size.Large, 3.75)]
        public void PriceIsCorrespondingWithDrinkSizeTest(Size sizeToCheck, decimal expectedPrice)
        {
            AguaFresca drink = new AguaFresca() { DrinkSize = sizeToCheck };

            Assert.Equal(expectedPrice, drink.Price);
        }

        /// <summary>
        /// Test to see if the size and flavor of the drink correlates to the correct calories
        /// </summary>
        /// <param name="sizeOfDrink">The size of the drink to test</param>
        /// <param name="flavorOfDrink">The flavor the drink to test</param>
        /// <param name="expectedCalories">The expected number of calories in the drink</param>
        [Theory]
        [InlineData(Size.Kids, Flavor.Strawberry, 90)]
        [InlineData(Size.Small, Flavor.Lime, 93)]
        [InlineData(Size.Medium, Flavor.Cucumber, 75)]
        [InlineData(Size.Large, Flavor.Limonada, 187)]
        public void CheckToSeeIfCaloriesIsCorrectlyCalculatedTest(Size sizeOfDrink, Flavor flavorOfDrink, uint expectedCalories)
        {
            AguaFresca drink = new AguaFresca() { DrinkSize = sizeOfDrink, DrinkFlavor = flavorOfDrink };

            Assert.Equal(expectedCalories, drink.Calories);
        }

        /// <summary>
        /// Tests a drink to see if the Preparation List is correct
        /// </summary>
        [Fact]
        public void CheckEnumerablePreparationInformationTest()
        {
            AguaFresca drink = new AguaFresca() { DrinkSize = Size.Kids, DrinkFlavor = Flavor.Strawberry, Ice = false };
            IEnumerable<string> result = drink.PreparationInformation;
            Assert.Equal(new List<string> { "Kids", "Strawberry", "Hold Ice" }, result);
        }

        /// <summary>
        /// Test to check a specific drink's attributes are correctly set
        /// </summary>
        /// <param name="sizeOfDrink">The size of the drink</param>
        /// <param name="flavorOfDrink">The flavor of the drink</param>
        /// <param name="iceInDrink">Whether or not there is ice in the drink</param>
        /// <param name="expectedPrepList">The expected items to be in the prep list</param>
        /// <param name="expectedCals">The expected calories of the drink</param>
        /// <param name="expectedPrice">The expected price of the drink</param>
        [Theory]
        //Specific required test case
        [InlineData(Size.Large, Flavor.Tamarind, false, new string[] { "Large", "Tamarind", "Hold Ice" }, 240, 4.25)]
        //Rest of the test cases
        [InlineData(Size.Kids, Flavor.Strawberry, true, new string[] { "Kids", "Strawberry" }, 90, 2.00)]
        [InlineData(Size.Small, Flavor.Lime, true, new string[] { "Small", "Lime" }, 93, 2.50)]
        [InlineData(Size.Medium, Flavor.Cucumber, true, new string[] { "Medium", "Cucumber" }, 75, 3.00)]
        public void CheckSpecificDrinkTest(Size sizeOfDrink, Flavor flavorOfDrink, bool iceInDrink, string[] expectedPrepList, uint expectedCals, decimal expectedPrice)
        {
            AguaFresca drink = new AguaFresca() { DrinkSize = sizeOfDrink, DrinkFlavor = flavorOfDrink, Ice = iceInDrink };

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
            AguaFresca drink = new AguaFresca();

            Assert.IsAssignableFrom<Drink>(drink);
            Assert.IsAssignableFrom<IMenuItem>(drink);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            AguaFresca agua = new();

            Assert.Equal("Agua Fresca", agua.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            AguaFresca agua = new();

            Assert.True(agua is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the size of the AguaFresca property "Size"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="size">Size of the agua fresca being changed</param>
        /// <param name="propertyName">The property name of the agua fresca that is being changed</param>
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
            AguaFresca agua = new();
            Assert.PropertyChanged(agua, propertyName, () => {
                agua.DrinkSize = size;
            });
        }

        /// <summary>
        /// Checks that PropertyChanged is invoked when Flavor is changed
        /// </summary>
        /// <param name="flavor">What flavor the drink is</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(Flavor.Tamarind, "DrinkFlavor")]
        [InlineData(Flavor.Tamarind, "Price")]
        [InlineData(Flavor.Tamarind, "Calories")]
        [InlineData(Flavor.Tamarind, "PreparationInformation")]
        [InlineData(Flavor.Cucumber, "DrinkFlavor")]
        [InlineData(Flavor.Cucumber, "Price")]
        [InlineData(Flavor.Cucumber, "Calories")]
        [InlineData(Flavor.Cucumber, "PreparationInformation")]
        [InlineData(Flavor.Strawberry, "DrinkFlavor")]
        [InlineData(Flavor.Strawberry, "Price")]
        [InlineData(Flavor.Strawberry, "Calories")]
        [InlineData(Flavor.Strawberry, "PreparationInformation")]
        [InlineData(Flavor.Lime, "DrinkFlavor")]
        [InlineData(Flavor.Lime, "Price")]
        [InlineData(Flavor.Lime, "Calories")]
        [InlineData(Flavor.Lime, "PreparationInformation")]
        [InlineData(Flavor.Limonada, "DrinkFlavor")]
        [InlineData(Flavor.Limonada, "Price")]
        [InlineData(Flavor.Limonada, "Calories")]
        [InlineData(Flavor.Limonada, "PreparationInformation")]
        public void ChangingFlavorShouldNotifyPropertyChanges(Flavor flavor, string propertyName)
        {
            AguaFresca agua = new();
            Assert.PropertyChanged(agua, propertyName, () => {
                agua.DrinkFlavor = flavor;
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
            AguaFresca agua = new();
            Assert.PropertyChanged(agua, propertyName, () => {
                agua.Ice = hasIce;
            });
        }

        #endregion
    }
}
