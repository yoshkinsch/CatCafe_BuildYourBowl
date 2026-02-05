using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the Milk class
    /// </summary>
    public class MilkUnitTests
    {
        /// <summary>
        /// Test to see that the drink's size is defaulted correctly
        /// </summary>
        [Fact]
        public void DrinkSizeTest()
        {
            Milk drink = new Milk();
            Assert.Equal(Size.Kids, drink.DrinkSize);
        }

        /// <summary>
        /// Test to check if the milk's price is correct
        /// </summary>
        [Fact]
        public void CheckPriceOfMilkTest()
        {
            Milk drink = new Milk();

            Assert.Equal(2.50m, drink.Price);
        }

        /// <summary>
        /// Test to check if the 
        /// </summary>
        /// <param name="hasChocolate">Whether or not the drink has chocolate</param>
        /// <param name="expectedCalories">The expected calories in the drink</param>
        [Theory]
        [InlineData(false, 200)]
        [InlineData(true, 270)]
        public void CheckMilkChocolateCaloriesTest(bool hasChocolate, uint expectedCalories)
        {
            Milk drink = new Milk() { Chocolate = hasChocolate };

            Assert.Equal(expectedCalories, drink.Calories);
        }

        /// <summary>
        /// Test to see if the milk with chocolate is added,
        /// to the milk object's preparation information
        /// </summary>
        [Fact]
        public void CheckEnumerablePreparationInformationTest()
        {
            Milk drink = new Milk() { Chocolate = true };

            IEnumerable<string> result = drink.PreparationInformation;

            Assert.Equal(new List<string> { "Chocolate" }, result);
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Drink work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndDrink()
        {
            Milk drink = new Milk();

            Assert.IsAssignableFrom<Drink>(drink);
            Assert.IsAssignableFrom<IMenuItem>(drink);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            Milk milk = new();

            Assert.Equal("Milk", milk.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            Milk milk = new();

            Assert.True(milk is INotifyPropertyChanged);
        }

        /// <summary>
        /// For this test, it checks first whether or not changing the size of the milk works (in this case should always be a kids size)
        /// and then second will check to see if the PropertyChanged gets invoked ever when someone tries to change the size of the 
        /// milk to something other than kids size (should always be getting set to kids sized milk)
        /// </summary>
        /// <param name="size">Size of the milk being changed</param>
        /// <param name="propertyName">The property name of the milk that is being changed</param>
        [Theory]
        [InlineData(Size.Kids, "DrinkSize")]
        [InlineData(Size.Small, "DrinkSize")]
        [InlineData(Size.Medium, "DrinkSize")]
        [InlineData(Size.Large, "DrinkSize")]
        [InlineData(Size.Kids, "Price")]
        [InlineData(Size.Small, "Price")]
        [InlineData(Size.Medium, "Price")]
        [InlineData(Size.Large, "Price")]
        [InlineData(Size.Kids, "PreparationInformation")]
        [InlineData(Size.Small, "PreparationInformation")]
        [InlineData(Size.Medium, "PreparationInformation")]
        [InlineData(Size.Large, "PreparationInformation")]
        public void ChangingSizeShouldNotifyOfPropertyChanges(Size size, string propertyName)
        {
            Milk milk = new();
            Assert.PropertyChanged(milk, propertyName, () => {
                milk.DrinkSize = size;
            });
        }

        /// <summary>
        /// Checks that PropertyChanged is invoked when Chocolate is changed
        /// </summary>
        /// <param name="hasChocolate">Whether or not the milk has chocolate</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(true, "Chocolate")]
        [InlineData(false, "Chocolate")]
        [InlineData(true, "Calories")]
        [InlineData(false, "Calories")]
        [InlineData(true, "PreparationInformation")]
        [InlineData(false, "PreparationInformation")]
        public void ChangingChocolateShouldNotifyPropertyChanges(bool hasChocolate, string propertyName)
        {
            Milk milk = new();
            Assert.PropertyChanged(milk, propertyName, () => {
                milk.Chocolate = hasChocolate;
            });
        }

        #endregion
    }
}
