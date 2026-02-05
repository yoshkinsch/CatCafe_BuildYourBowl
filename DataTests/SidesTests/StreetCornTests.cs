using BuildYourBowl.Data;
using System.ComponentModel;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The tests for the StreetCorn class
    /// </summary>
    public class StreetCornTests
    {
        /// <summary>
        /// Checks the default values for a new street corn object
        /// </summary>
        [Fact]
        public void CheckDefaultsTest()
        {
            StreetCorn streetCorn = new StreetCorn();

            Assert.True(streetCorn.CotjaCheese);
            Assert.True(streetCorn.Cilantro);
            Assert.Equal(Size.Medium, streetCorn.Size);
            Assert.Equal(4.50m, streetCorn.Price);
            Assert.Equal(300d, streetCorn.Calories);
            Assert.Contains("Medium", streetCorn.PreparationInformation);
        }

        /// <summary>
        /// Checks if changing the size of street corn is correctly set
        /// </summary>
        [Fact]
        public void CheckChangeInSizeOfStreetCorn()
        {
            StreetCorn streetCorn = new StreetCorn();
            streetCorn.Size = Size.Small;
            Assert.Equal(Size.Small, streetCorn.Size);
        }

        /// <summary>
        /// Checks if changing the size of street corn correctly changes the price of the street corn
        /// </summary>
        /// <param name="sizeOfStreetCorn">The size of the street corn</param>
        /// <param name="expectedPrice">The expected price of the street cron</param>
        [Theory]
        [InlineData(Size.Kids, 3.25)]
        //Specific required test case
        [InlineData(Size.Small, 3.75)]
        [InlineData(Size.Medium, 4.50)]
        [InlineData(Size.Large, 5.50)]
        public void CheckPriceOfStreetCorn(Size sizeOfStreetCorn, decimal expectedPrice)
        {
            StreetCorn streetCorn = new StreetCorn();
            streetCorn.Size = sizeOfStreetCorn;

            Assert.Equal(expectedPrice, streetCorn.Price);
        }

        /// <summary>
        /// Checks if changing the size of street corn correctly changes the calories of the street corn
        /// </summary>
        /// <param name="sizeOfStreetCorn">The size of the street corn</param>
        /// <param name="hasCotjaCheese">Whether or not the street corn has cotja-cheese</param>
        /// <param name="hasCilantro">Whether or not the street corn has cilantro</param>
        /// <param name="expectedCals">The expected calories of the street cron</param>
        [Theory]
        [InlineData(Size.Kids, false, false, 129)]
        //Specific required test case
        [InlineData(Size.Small, true, false, 221)]
        [InlineData(Size.Medium, false, true, 220)]
        [InlineData(Size.Large, true, true, 450)]
        public void CheckCaloriesOfStreetCorn(Size sizeOfStreetCorn, bool hasCotjaCheese, bool hasCilantro, uint expectedCals)
        {
            StreetCorn streetCorn = new StreetCorn(sizeOfStreetCorn) { CotjaCheese = hasCotjaCheese, Cilantro = hasCilantro };

            Assert.Equal(expectedCals, streetCorn.Calories);
        }

        /// <summary>
        /// Checks if changing the size of street corn correctly changes the preparation list of the street corn
        /// </summary>
        /// <param name="sizeOfStreetCorn">The size of the street corn</param>
        /// <param name="hasCotjaCheese">Whether or not the street corn has cotja-cheese</param>
        /// <param name="hasCilantro">Whether or not the street corn has cilantro</param>
        /// <param name="expectedPrepList">The expected perparation list of the street cron</param>
        [Theory]
        [InlineData(Size.Kids, false, false, new string[] { "Hold Cotja Cheese", "Hold Cilantro", "Kids" })]
        //Specific required test case
        [InlineData(Size.Small, true, false, new string[] { "Hold Cilantro", "Small" })]
        [InlineData(Size.Medium, false, true, new string[] { "Hold Cotja Cheese", "Medium" })]
        [InlineData(Size.Large, true, true, new string[] { "Large" })]
        public void CheckPreparationListInformation(Size sizeOfStreetCorn, bool hasCotjaCheese, bool hasCilantro, string[] expectedPrepList)
        {
            StreetCorn streetCorn = new StreetCorn(sizeOfStreetCorn) { CotjaCheese = hasCotjaCheese, Cilantro = hasCilantro };

            Assert.All(expectedPrepList, item => Assert.Contains(item, streetCorn.PreparationInformation));
        }

        /// <summary>
        /// Test to check that casting to IMenuItem and Side work
        /// </summary>
        [Fact]
        public void CastToIMenuItemAndSide()
        {
            StreetCorn streetCorn = new StreetCorn();

            Assert.IsAssignableFrom<Side>(streetCorn);
            Assert.IsAssignableFrom<IMenuItem>(streetCorn);
        }

        /// <summary>
        /// Tests the ToString method in this unit test class
        /// </summary>
        [Fact]
        public void TestToString()
        {
            StreetCorn corn = new();

            Assert.Equal("Street Corn", corn.ToString());
        }

        #region INotifyProperties

        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            StreetCorn s = new();

            Assert.True(s is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks that changing the size of the StreetCorn property "Size"
        /// should invoke NotifyPropertyChanged event(s)
        /// </summary>
        /// <param name="size">Size of the street corn being changed</param>
        /// <param name="propertyName">The property name of the street corn that is being changed</param>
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
            StreetCorn s = new();
            Assert.PropertyChanged(s, propertyName, () => {
                s.Size = size;
            });
        }

        /// <summary>
        /// Checks that CotjaCheese notifies PropertyChanged
        /// </summary>
        /// <param name="hasCotjaCheese">Whether or not there are cotja cheese</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(true, "CotjaCheese")]
        [InlineData(false, "CotjaCheese")]
        [InlineData(true, "Price")]
        [InlineData(false, "Price")]
        [InlineData(true, "Calories")]
        [InlineData(false, "Calories")]
        [InlineData(true, "PreparationInformation")]
        [InlineData(false, "PreparationInformation")]
        public void ChangingCotjaCheeseShouldNotifyPropertyChanges(bool hasCotjaCheese, string propertyName)
        {
            StreetCorn s = new();
            Assert.PropertyChanged(s, propertyName, () => {
                s.CotjaCheese = hasCotjaCheese;
            });
        }

        /// <summary>
        /// Checks that Cilantro notifies PropertyChanged
        /// </summary>
        /// <param name="hasCilantro">Whether or not there is cilantro</param>
        /// <param name="propertyName">The property name being affected</param>
        [Theory]
        [InlineData(true, "Cilantro")]
        [InlineData(false, "Cilantro")]
        [InlineData(true, "Price")]
        [InlineData(false, "Price")]
        [InlineData(true, "Calories")]
        [InlineData(false, "Calories")]
        [InlineData(true, "PreparationInformation")]
        [InlineData(false, "PreparationInformation")]
        public void ChangingCilantroShouldNotifyPropertyChanges(bool hasCilantro, string propertyName)
        {
            StreetCorn s = new();
            Assert.PropertyChanged(s, propertyName, () => {
                s.Cilantro = hasCilantro;
            });
        }

        #endregion
    }
}
