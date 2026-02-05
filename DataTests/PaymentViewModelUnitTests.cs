using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuildYourBowl.Data;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// The unit tests for the PaymentViewModel class
    /// </summary>
    public class PaymentViewModelUnitTests
    {

        /// <summary>
        /// Integration test for the PaymentViewModel class
        /// </summary>
        [Fact]
        public void SimulationOfAOrderAndPayment()
        {
            Order.ResetLastNumUsed(); //This is used because the OrderUnitTests sometimes overlap with these

            //Creates order and assert that its order number is 1
            Order order = new Order();
            Assert.True(order.Number == 1);

            //Adding menu items and then asserting the subtotal, tax, and total
            AddMenuItemsPartOne(order);
            Assert.Equal((decimal)33.47, order.SubTotal);
            Assert.Equal((decimal)3.06, order.Tax);
            Assert.Equal((decimal)36.53, order.Total);

            PaymentViewModel payment = new PaymentViewModel(order);
            payment.Paid = 40;
            Assert.Equal((decimal)3.47, payment.Change);

            //Creates a second order and assert that its order number is 2
            Order order2 = new Order();
            Assert.True(order2.Number == order.Number + 1);

            //Adding menu items and then asserting the subtotal, tax, and total
            AddMenuItemsPartTwo(order2);
            Assert.Equal((decimal)17.99, order2.SubTotal);
            Assert.Equal((decimal)1.65, order2.Tax);
            Assert.Equal((decimal)19.64, order2.Total);

            PaymentViewModel payment2 = new PaymentViewModel(order2);
            Assert.Throws<ArgumentException>(() => payment2.Paid = 15.00m);
        }

        /// <summary>
        /// The second part for the integration test to add menu items
        /// </summary>
        /// <param name="order">Order being used in the test</param>
        private void AddMenuItemsPartTwo(Order order)
        {
            StreetCorn corn = new() { Size = Size.Large, Cilantro = false };
            AguaFresca agua = new() { DrinkSize = Size.Kids, DrinkFlavor = Flavor.Tamarind };
            Bowl bowl = new Bowl() { SalsaChoice = Salsa.Green };
            foreach (IngredientItems i in bowl.ExtraIngredients)
            {
                if (i.IngredientType == Ingredient.BlackBeans)
                {
                    i.Included = true;
                }
                if (i.IngredientType == Ingredient.PintoBeans)
                {
                    i.Included = true;
                }
                if (i.IngredientType == Ingredient.Veggies)
                {
                    i.Included = true;
                }
            }

            order.Add(corn);
            order.Add(agua);
            order.Add(bowl);
        }

        /// <summary>
        /// The first part for the integration test to add menu items
        /// </summary>
        /// <param name="order">Order being used in the test</param>
        private void AddMenuItemsPartOne(Order order)
        {
            SlidersMeal sliders = new() { ItemCount = 3, AmericanCheese = false, 
                SideChoice = new RefriedBeans() { Size = Size.Medium, Onions = false },
                DrinkChoice = new AguaFresca() { DrinkSize = Size.Large, Ice = false }};

            Bowl bowl = new Bowl();
            foreach (IngredientItems i in bowl.ExtraIngredients)
            {
                if (i.IngredientType == Ingredient.Steak)
                {
                    i.Included = true;
                }
                if (i.IngredientType == Ingredient.Queso)
                {
                    i.Included = true;
                }
                if (i.IngredientType == Ingredient.SourCream)
                {
                    i.Included = true;
                }
            }

            ChickenFajitaNachos nachos = new() { SalsaChoice = Salsa.None };
            foreach(IngredientItems i in nachos.ExtraIngredients)
            {
                if(i.IngredientType == Ingredient.Guacamole)
                {
                    i.Included = true;
                }
                if(i.IngredientType == Ingredient.SourCream)
                {
                    i.Included = false;
                }
            }

            order.Add(sliders);
            order.Add(bowl);
            order.Add(nachos);
        }

    }
}
