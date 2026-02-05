using BuildYourBowl.Data;
using System.ComponentModel;
using BuildYourBowl.DataTests;
using System.Collections.Specialized;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// Unit Tests for the Order class
    /// </summary>
    public class OrderUnitTests
    {
        /// <summary>
        /// A mock menu item for testing
        /// </summary>
        internal class MockMenuItem : IMenuItem
        {
            /// <summary>
            /// MockMenuItem name
            /// </summary>
            public string Name { get; set; } = "Mock Menu Item Name";

            /// <summary>
            /// MockMenuItem description
            /// </summary>
            public string Description { get; set; } = "Mock Menu Item Description";

            /// <summary>
            /// Mock Menu Item price
            /// </summary>
            public decimal Price { get; set; } = 0;

            /// <summary>
            /// MockMenuItem calories per each item
            /// </summary>
            public uint CaloriesPerEach { get; set; }

            /// <summary>
            /// MockMenuItem calories in total
            /// </summary>
            public uint Calories { get; set; }

            /// <summary>
            /// MockMenuItem preparation information
            /// </summary>
            public IEnumerable<string> PreparationInformation { get; set; } = Enumerable.Empty<string>();

            public event PropertyChangedEventHandler? PropertyChanged;
        }

        /// <summary>
        /// Test to see if multiple menu item's total price together reflect the overall sub-total
        /// </summary>
        [Fact]
        public void SubtotalShouldReflectItemPrices()
        {
            Order order = new Order();
            order.Add(new MockMenuItem() { Price = 1.00m });
            order.Add(new MockMenuItem() { Price = 2.50m });
            order.Add(new MockMenuItem() { Price = 3.00m });
            Assert.Equal(6.50m, order.SubTotal);
        }

        /// <summary>
        /// Test to see if adding multiple menu items reflects the total count of the order
        /// </summary>
        [Fact]
        public void TotalAmountOfItemsShouldReflectCount()
        {
            Order order = new Order();
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            Assert.Equal(3, order.Count);
        }

        /// <summary>
        /// Test to see if the CopyTo method works in the Order class
        /// </summary>
        [Fact]
        public void CopyToShouldCopyOneOrderToAnother()
        {
            Order order1 = new Order();
            Order order2 = new Order();

            order1.Add(new MockMenuItem() { Price = 1.00m });
            order1.Add(new MockMenuItem() { Price = 2.00m });
            order1.Add(new MockMenuItem());

            order2.Add(new MockMenuItem() { Price = 3.00m });
            order2.Add(new MockMenuItem() { Calories = 550 });
            order2.Add(new MockMenuItem());

            List<IMenuItem> order2List = new List<IMenuItem>();

            foreach (IMenuItem item in order2)
            {
                order2List.Add(item);
            }

            order1.CopyTo(order2List.ToArray(), 0);
        }

        /// <summary>
        /// Test to see if clearing an order really clears the order
        /// </summary>
        [Fact]
        public void ClearShouldClearAllOrder()
        {
            Order order = new Order();

            //Testing with large amount of menu items added
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());
            order.Add(new MockMenuItem());

            order.Clear();

            Assert.Empty(order);
        }

        /// <summary>
        /// Test to see if the Contains method in the order class is working properly
        /// </summary>
        [Fact]
        public void OrderShouldContainItemSearch()
        {
            Order order = new Order();

            MockMenuItem item = new MockMenuItem() { Name = "Apple" };
            order.Add(item);
            bool shouldContainItem = order.Contains(item);

            Assert.True(shouldContainItem);
        }

        /// <summary>
        /// Test to see if an order is able to successfully remove a menu item
        /// </summary>
        [Fact]
        public void OrderShouldRemoveItem()
        {
            Order order = new Order();
            MockMenuItem itemToRemove = new MockMenuItem() { Name = "Apple" };
            order.Add(new MockMenuItem());
            order.Add(itemToRemove);

            List<IMenuItem> orderList = new List<IMenuItem>();

            foreach (IMenuItem menuItem in order)
            {
                orderList.Add(menuItem);
            }

            Assert.True(orderList.Remove(itemToRemove));
        }

        /// <summary>
        /// Test to see if the total amount in the order is truely calculated properly
        /// </summary>
        /// <param name="price1">The price of the first menu item</param>
        /// <param name="price2">The price of the second menu item</param>
        /// <param name="expectedTotal">The expected total price of the two menu items</param>
        [Theory]
        [InlineData(1.00, 1.00, 2.18)]
        [InlineData(2.00, 2.00, 4.37)]
        [InlineData(3.00, 3.00, 6.55)]
        [InlineData(45.00, 50.00, 103.69)]
        public void OrderTotalShouldReflectCalculations(decimal price1, decimal price2, decimal expectedTotal)
        {
            Order order = new Order();
            order.Add(new MockMenuItem() { Price = price1 });
            order.Add(new MockMenuItem() { Price = price2 });

            Assert.Equal(expectedTotal, order.Total);
        }

        /// <summary>
        /// The property changed event should trigger when the tax-rate is changed
        /// </summary>
        [Fact]
        public void ChangingTaxRateShouldNotifyOfPropertyChange()
        {
            Order order = new Order();
            Assert.PropertyChanged(order, "TaxRate", () => {
                order.TaxRate = 0.15m;
            });
        }

        /// <summary>
        /// The property changed event should trigger when the tax-rate is changed
        /// </summary>
        [Fact]
        public void ChangingTaxRateShouldAlsoChangeTax()
        {
            Order order = new Order();
            Assert.PropertyChanged(order, "Tax", () => {
                order.TaxRate = 0.15m;
            });
        }

        /// <summary>
        /// The property changed event should trigger when the tax-rate is changed
        /// </summary>
        [Fact]
        public void ChangingTaxRateShouldAlsoChangeSubTotal()
        {
            Order order = new Order();
            Assert.PropertyChanged(order, "SubTotal", () => {
                order.TaxRate = 0.15m;
            });
        }

        /// <summary>
        /// The property changed event should trigger when the tax-rate is changed
        /// </summary>
        [Fact]
        public void ChangingTaxRateShouldAlsoChangeTotal()
        {
            Order order = new Order();
            Assert.PropertyChanged(order, "Total", () => {
                order.TaxRate = 0.15m;
            });
        }

        /// <summary>
        /// Checks whether or not an order implements a INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ShouldImplementINotifyPropertyChanged()
        {
            Order order = new Order();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(order);
        }

        /// <summary>
        /// Checks whether or not the order can implement the a INotifyCollectionChanged interface
        /// </summary>
        [Fact]
        public void OrderShouldImplementINotifyCollectionChanged()
        {
            Order order = new Order();

            Assert.IsAssignableFrom<INotifyCollectionChanged>(order);
        }

        /// <summary>
        /// Checks if changing the collection of the order (Add, Remove, and Clear) actually follows the order of what happens
        /// </summary>
        [Fact]
        public void CollectionChangedEventsShouldBeRaisedForAddRemoveClear()
        {
            Order order = new Order();
            MockMenuItem menuItem1 = new MockMenuItem();
            MockMenuItem menuItem2 = new MockMenuItem();
            MockMenuItem menuItem3 = new MockMenuItem();

            List<NotifyCollectionChangedEventArgs> eventsRaised = new();

            order.CollectionChanged += (sender, args) =>
            {
                eventsRaised.Add(args);
            };

            order.Add(menuItem1);
            order.Add(menuItem2);
            ((ICollection<IMenuItem>)order).Remove(menuItem1);
            order.Add(menuItem3);
            order.Clear();

            Assert.Collection(eventsRaised,
                args => Assert.Equal(NotifyCollectionChangedAction.Add, args.Action),
                args => Assert.Equal(NotifyCollectionChangedAction.Add, args.Action),
                args => Assert.Equal(NotifyCollectionChangedAction.Remove, args.Action),
                args => Assert.Equal(NotifyCollectionChangedAction.Add, args.Action),
                args => Assert.Equal(NotifyCollectionChangedAction.Reset, args.Action)
            );
        }

        /// <summary>
        /// Creates multiple Order instances where it checks the last order to see if it has the correct Number property
        /// </summary>
        [Fact]
        public void CheckNumberOfOrderIsCorrect()
        {
            Order.ResetLastNumUsed(); //Used for testing purposes because the order number may increase eventhough it is not affected
            Order order1 = new();
            Order order2 = new();
            Order order3 = new();

            Assert.True(order1.Number == 1); 
            Assert.True(order2.Number == order1.Number + 1);
            Assert.True(order3.Number == order2.Number + 1);
        }

        /// <summary>
        /// Creates an order and grabs the date/time before its creation and then the date/time after its creation
        /// </summary>
        [Fact]
        public void CheckDataAndTimeOfOrderIsCorrect()
        {
            DateTime timeBefore = DateTime.Now;
            Order order = new Order();

            Assert.Equal(timeBefore.Date, order.PlacedAt.Date);
        }

        /// <summary>
        /// Does multiple requests on the Number and PlacedAt properties and make sure they do not change
        /// </summary>
        [Fact]
        public void CheckPropertiesDoNotChangeWhenRequested()
        {
            Order order = new Order();

            int originalNumber = order.Number;
            DateTime originalDateTime = order.PlacedAt;

            int numRequest1 = order.Number;
            int numRequest2 = order.Number;
            int numRequest3 = order.Number;

            DateTime dateTimeRequest1 = order.PlacedAt;
            DateTime dateTimeRequest2 = order.PlacedAt;
            DateTime dateTimeRequest3 = order.PlacedAt;

            Assert.Equal(originalNumber, numRequest1);
            Assert.Equal(originalNumber, numRequest2);
            Assert.Equal(originalNumber, numRequest3);

            Assert.Equal(originalDateTime, dateTimeRequest1);
            Assert.Equal(originalDateTime, dateTimeRequest2);
            Assert.Equal(originalDateTime, dateTimeRequest3);
        }
    }
}
