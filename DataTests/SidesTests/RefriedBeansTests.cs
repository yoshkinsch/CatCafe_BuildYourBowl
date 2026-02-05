using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests the RefriedBeans class
    /// </summary>
    public class RefriedBeansTests
    {
        /// <summary>
        /// Checks the default values for a new refried beans object
        /// </summary>
        [Fact]
        public void CheckDefaultsTest()
        {
            RefriedBeans refriedBeans = new RefriedBeans();

            Assert.True(refriedBeans.Onions);
            Assert.True(refriedBeans.CheddarCheese);
            Assert.Equal(Size.Medium, refriedBeans.Size);
            Assert.Equal(3.50m, refriedBeans.Price);
            Assert.Equal(300d, refriedBeans.Calories);
            Assert.Contains("Medium", refriedBeans.PreparationInformation);
        }

        /// <summary>
        /// Checks if changing the size of refried beans is correctly set
        /// </summary>
        [Fact]
        public void CheckChangeInSizeOfRefriedBeans()
        {
            RefriedBeans refriedBeans = new RefriedBeans();
            refriedBeans.Size = Size.Small;
            Assert.Equal(Size.Small, refriedBeans.Size);
        }

        /// <summary>
        /// Checks if changing the size of refried beans correctly changes the price of refried beans
        /// </summary>
        /// <param name="sizeOfRefriedBeans">The size of the refried beans</param>
        /// <param name="expectedPrice">The expected price of the refried beans</param>
        [Theory]
        [InlineData(Size.Kids, 2.50)]
        [InlineData(Size.Small, 3.00)]
        [InlineData(Size.Medium, 3.50)]
        [InlineData(Size.Large, 4.25)]
        public void CheckPriceOfRefriedBeans(Size sizeOfRefriedBeans, decimal expectedPrice)
        {
            RefriedBeans refriedBeans = new RefriedBeans();
            refriedBeans.Size = sizeOfRefriedBeans;

            Assert.Equal(expectedPrice, refriedBeans.Price);
        }

        /// <summary>
        /// Checks if changing the size of refried beans correctly changes the price of refried beans
        /// </summary>
        /// <param name="sizeOfRefriedBeans">The size of the refried beans</param>
        /// <param name="hasOnions">Whether or not the refried beans have onions</param>
        /// <param name="hasCheese">Whether or not the refried beans have cheedar cheese</param>
        /// <param name="expectedCals">The expected price of the refried beans</param>
        [Theory]
        [InlineData(Size.Kids, false, false, 123)]
        [InlineData(Size.Small, true, false, 157)]
        [InlineData(Size.Medium, false, true, 295)]
        [InlineData(Size.Large, true, true, 450)]
        public void CheckCaloriesOfRefriedBeans(Size sizeOfRefriedBeans, bool hasOnions, bool hasCheese, uint expectedCals)
        {
            RefriedBeans refriedBeans = new RefriedBeans(sizeOfRefriedBeans) { CheddarCheese = hasCheese, Onions = hasOnions };

            Assert.Equal(expectedCals, refriedBeans.Calories);
        }

        /// <summary>
        /// Checks the preparation information for the refried beans
        /// </summary>
        /// <param name="sizeOfRefriedBeans">The size of the refried beans</param>
        /// <param name="hasOnions">Whether or not the refried beans have onions</param>
        /// <param name="hasCheese">Whether or not the refried beans have cheedar cheese</param>
        /// <param name="expectedPrepList">The expected preparation information</param>
        [Theory]
        [InlineData(Size.Kids, false, false, new string[] { "Hold Cheddar Cheese", "Hold Onions", "Kids" })]
        [InlineData(Size.Small, true, false, new string[] { "Hold Cheddar Cheese", "Small" })]
        [InlineData(Size.Medium, false, true, new string[] { "Hold Onions", "Medium" })]
        [InlineData(Size.Large, true, true, new string[] { "Large" })]
        public void CheckPreparationListInformation(Size sizeOfRefriedBeans, bool hasOnions, bool hasCheese, string[] expectedPrepList)
        {
            RefriedBeans refriedBeans = new RefriedBeans(sizeOfRefriedBeans) { CheddarCheese = hasCheese, Onions = hasOnions };

            Assert.All(expectedPrepList, item => Assert.Contains(item, refriedBeans.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Side work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndSide()
        {
            RefriedBeans refriedBeans = new RefriedBeans();

            Assert.IsAssignableFrom<Side>(refriedBeans);
            Assert.IsAssignableFrom<IMenuItem>(refriedBeans);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            RefriedBeans beans = new();

            Assert.Equal("Refried Beans", beans.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            RefriedBeans r = new();

            Assert.True(r is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the size of the RefriedBeans property "Size"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="size">Size of the refried beans being changed</param>
        /// <param name="propertyName">The property name of the refried beans that is being changed</param>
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
            RefriedBeans r = new();
            Assert.PropertyChanged(r, propertyName, () => {
                r.Size = size;
            });
        }

        /// <summary>
        /// Checks that Onions notifies PropertyChanged
        /// </summary>
        /// <param name="hasOnions">Whether or not there are onions</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(true, "Onions")]
        [InlineData(false, "Onions")]
        [InlineData(true, "Price")]
        [InlineData(false, "Price")]
        [InlineData(true, "Calories")]
        [InlineData(false, "Calories")]
        [InlineData(true, "PreparationInformation")]
        [InlineData(false, "PreparationInformation")]
        public void ChangingOnionsShouldNotifyPropertyChanges(bool hasOnions, string propertyName)
        {
            RefriedBeans r = new();
            Assert.PropertyChanged(r, propertyName, () => {
                r.Onions = hasOnions;
            });
        }

        /// <summary>
        /// Checks that CheddarCheese notifies PropertyChanged
        /// </summary>
        /// <param name="hasCheddarCheese">Whether or not there is cheddar cheese</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(true, "CheddarCheese")]
        [InlineData(false, "CheddarCheese")]
        [InlineData(true, "Price")]
        [InlineData(false, "Price")]
        [InlineData(true, "Calories")]
        [InlineData(false, "Calories")]
        [InlineData(true, "PreparationInformation")]
        [InlineData(false, "PreparationInformation")]
        public void ChangingCheddarCheeseShouldNotifyPropertyChanges(bool hasCheddarCheese, string propertyName)
        {
            RefriedBeans r = new();
            Assert.PropertyChanged(r, propertyName, () => {
                r.CheddarCheese = hasCheddarCheese;
            });
        }

        #endregion
    }
}
