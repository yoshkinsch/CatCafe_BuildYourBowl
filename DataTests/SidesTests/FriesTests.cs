using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the Fries class
    /// </summary>
    public class FriesTests
    {
        /// <summary>
        /// Checks the default values for a new fries object
        /// </summary>
        [Fact]
        public void CheckDefaultsTest()
        {
            Fries fries = new Fries();
            Assert.False(fries.Curly);
            Assert.Equal(Size.Medium, fries.Size);
            Assert.Equal(3.50m, fries.Price);
            Assert.Equal(350d, fries.Calories);
            Assert.Contains("Medium", fries.PreparationInformation);
        }

        /// <summary>
        /// Checks if changing the size of fries is correctly set
        /// </summary>
        [Fact]
        public void CheckChangeInSizeOfFries()
        {
            Fries fries = new Fries();
            fries.Size = Size.Small;
            Assert.Equal(Size.Small, fries.Size);
        }

        /// <summary>
        /// Checks if changing the size of fries correctly changes the price of fries
        /// </summary>
        /// <param name="sizeOfFries">The size of the fries</param>
        /// <param name="expectedPrice">The expected price of the fries</param>
        [Theory]
        [InlineData(Size.Kids, 2.50)]
        [InlineData(Size.Small, 3.00)]
        [InlineData(Size.Medium, 3.50)]
        [InlineData(Size.Large, 4.25)]
        public void CheckPriceOfFries(Size sizeOfFries, decimal expectedPrice)
        {
            Fries fries = new Fries();
            fries.Size = sizeOfFries;

            Assert.Equal(expectedPrice, fries.Price);
        }

        /// <summary>
        /// Checks if changing the size of fries correctly changes the price of fries
        /// </summary>
        /// <param name="sizeOfFries">The size of the fries</param>
        /// <param name="expectedCals">The expected price of the fries</param>
        [Theory]
        [InlineData(Size.Kids, 210)]
        [InlineData(Size.Small, 262)]
        [InlineData(Size.Medium, 350)]
        [InlineData(Size.Large, 525)]
        public void CheckCaloriesOfFries(Size sizeOfFries, uint expectedCals)
        {
            Fries fries = new Fries();
            fries.Size = sizeOfFries;

            Assert.Equal(expectedCals, fries.Calories);
        }

        /// <summary>
        /// Checks the preparation information for the fries
        /// </summary>
        /// <param name="isCurly">Whether or not the fries are curly</param>
        /// <param name="sizeOfFries">The size of the fries</param>
        /// <param name="expectedPrepList">The expected preparation information</param>
        [Theory]
        [InlineData(true, Size.Kids, new string[] { "Curly", "Kids" })]
        [InlineData(false, Size.Small, new string[] { "Small" })]
        [InlineData(true, Size.Medium, new string[] { "Curly", "Medium" })]
        [InlineData(false, Size.Large, new string[] { "Large" })]
        public void CheckPreparationListInformation(bool isCurly, Size sizeOfFries, string[] expectedPrepList)
        {
            Fries fries = new Fries() { Curly = isCurly, Size = sizeOfFries };

            Assert.All(expectedPrepList, item => Assert.Contains(item, fries.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Side work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndSide()
        {
            Fries fries = new Fries();

            Assert.IsAssignableFrom<Side>(fries);
            Assert.IsAssignableFrom<IMenuItem>(fries);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            Fries fries = new();

            Assert.Equal("Fries", fries.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            Fries f = new Fries();

            Assert.True(f is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the size of the Fries property "Size"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="size">Size of the fries being changed</param>
        /// <param name="propertyName">The property name of the fries that is being changed</param>
        [Theory]
        [InlineData(Size.Kids, "Size")]
        [InlineData(Size.Small, "Size")]
        [InlineData(Size.Medium, "Size")]
        [InlineData(Size.Large, "Size")]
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
            Fries f = new();
            Assert.PropertyChanged(f, propertyName, () => {
                f.Size = size;
            });
        }

        /// <summary>
        /// Checks that PropertyChanged when Curly is changed occurs in the PreparationInformation
        /// </summary>
        /// <param name="isCurly">Whether or not the fries are curly</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(true, "PreparationInformation")]
        [InlineData(false, "PreparationInformation")]
        [InlineData(true, "Curly")]
        [InlineData(false, "Curly")]
        public void ChangingCurlyShouldNotifyPropertyChanges(bool isCurly, string propertyName)
        {
            Fries f = new();
            Assert.PropertyChanged(f, propertyName, () => {
                f.Curly = isCurly;
            });
        }

        #endregion
    }
}
