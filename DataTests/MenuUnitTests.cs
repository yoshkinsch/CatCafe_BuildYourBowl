using BuildYourBowl.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// Unit Tests for the Menu class
    /// </summary>
    public class MenuUnitTests
    {
        #region CountTests

        /// <summary>
        /// Tests that the entree's combinations count is correct
        /// </summary>
        [Fact]
        public void EntreesCountTest()
        {
            int expectedCount = 7;

            Assert.Equal(expectedCount, Menu.Entrees.Count());
        }


        /// <summary>
        /// Tests that the side's combinations count is correct
        /// </summary>
        [Fact]
        public void SidesCountTest()
        {
            int expectedCount = 4 * (2 + 2*2 + 2*2);

            Assert.Equal(expectedCount, Menu.Sides.Count());
        }


        /// <summary>
        /// Tests that the drink's combinations count is correct
        /// </summary>
        [Fact]
        public void DrinksCountTest()
        {
            int expectedCount = (5 * 4) + 4 + 2;

            Assert.Equal(expectedCount, Menu.Drinks.Count());
        }

        /// <summary>
        /// Tests that the kids meal's combinations count is correct
        /// </summary>
        [Fact]
        public void KidsMealsCountTest()
        {
            int expectedCount = (2 * 3 * 3) + (3 * 3) + (3 * 3);

            Assert.Equal(expectedCount, Menu.KidsMeals.Count());
        }


        /// <summary>
        /// Tests that the full menu of all combinations above is correct
        /// </summary>
        [Fact]
        public void FullMenuCountTest()
        {
            int expectedCount = 7 + (4 * (2 + 2 * 2 + 2 * 2)) + ((5 * 4) + 4 + 2) + ((2 * 3 * 3) + (3 * 3) + (3 * 3));

            Assert.Equal(expectedCount, Menu.FullMenu.Count());
        }

        /// <summary>
        /// Tests that the ingredients count is correct
        /// </summary>
        [Fact]
        public void IngredientsCountTest()
        {
            int expectedCount = 11; //11 ingredients

            Assert.Equal(expectedCount, Menu.Ingredients.Count());
        }

        /// <summary>
        /// Tests that the salsa's count is correct
        /// </summary>
        [Fact]
        public void SalsasCountTest()
        {
            int expectedCount = 5; //5 salsa types

            Assert.Equal(expectedCount, Menu.Salsas.Count());
        }

        #endregion

        #region UniqueCombinations

        /// <summary>
        /// A private list to contain all possible combinations of Entree menu items
        /// </summary>
        private List<IMenuItem> _expectedEntrees = new()
        {
            new Bowl(),
            new Nachos(),
            new CarnitasBowl(),
            new GreenChickenBowl(),
            new ChickenFajitaNachos(),
            new ClassicNachos(),
            new SpicySteakBowl()
        };

        /// <summary>
        /// Tests that each unique combinations of Entrees are in Menu
        /// </summary>
        [Fact]
        public void EntreeUniqueCombinationTest()
        {
            foreach(IMenuItem item in _expectedEntrees)
            {
                bool foundItem = Menu.Entrees.Any(e => e.Name == item.Name);

                Assert.True(foundItem);
            }
        }

        /// <summary>
        /// A private list to contain all possible combinations of Side menu items
        /// </summary>
        private List<IMenuItem> _expectedSides = new()
        {
            //All Fries combinations
            new Fries() { Size = Size.Kids, Curly = false },
            new Fries() { Size = Size.Kids, Curly = true },
            new Fries() { Size = Size.Small, Curly = false },
            new Fries() { Size = Size.Small, Curly = true },
            new Fries() { Size = Size.Medium, Curly = false },
            new Fries() { Size = Size.Medium, Curly = true },
            new Fries() { Size = Size.Large, Curly = false },
            new Fries() { Size = Size.Large, Curly = true },
            //All RefriedBeans combinations
            new RefriedBeans() { Size = Size.Kids, Onions = false, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Kids, Onions = true, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Kids, Onions = false, CheddarCheese = true },
            new RefriedBeans() { Size = Size.Kids, Onions = true, CheddarCheese = true },
            new RefriedBeans() { Size = Size.Small, Onions = false, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Small, Onions = true, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Small, Onions = false, CheddarCheese = true },
            new RefriedBeans() { Size = Size.Small, Onions = true, CheddarCheese = true },
            new RefriedBeans() { Size = Size.Medium, Onions = false, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Medium, Onions = true, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Medium, Onions = false, CheddarCheese = true },
            new RefriedBeans() { Size = Size.Medium, Onions = true, CheddarCheese = true },
            new RefriedBeans() { Size = Size.Large, Onions = false, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Large, Onions = true, CheddarCheese = false },
            new RefriedBeans() { Size = Size.Large, Onions = false, CheddarCheese = true },
            new RefriedBeans() { Size = Size.Large, Onions = true, CheddarCheese = true },
            //All StreetCorn Combinations
            new StreetCorn() { Size = Size.Kids, Cilantro = false, CotjaCheese = false },
            new StreetCorn() { Size = Size.Kids, Cilantro = true, CotjaCheese = false },
            new StreetCorn() { Size = Size.Kids, Cilantro = false, CotjaCheese = true },
            new StreetCorn() { Size = Size.Kids, Cilantro = true, CotjaCheese = true },
            new StreetCorn() { Size = Size.Small, Cilantro = false, CotjaCheese = false },
            new StreetCorn() { Size = Size.Small, Cilantro = true, CotjaCheese = false },
            new StreetCorn() { Size = Size.Small, Cilantro = false, CotjaCheese = true },
            new StreetCorn() { Size = Size.Small, Cilantro = true, CotjaCheese = true },
            new StreetCorn() { Size = Size.Medium, Cilantro = false, CotjaCheese = false },
            new StreetCorn() { Size = Size.Medium, Cilantro = true, CotjaCheese = false },
            new StreetCorn() { Size = Size.Medium, Cilantro = false, CotjaCheese = true },
            new StreetCorn() { Size = Size.Medium, Cilantro = true, CotjaCheese = true },
            new StreetCorn() { Size = Size.Large, Cilantro = false, CotjaCheese = false },
            new StreetCorn() { Size = Size.Large, Cilantro = true, CotjaCheese = false },
            new StreetCorn() { Size = Size.Large, Cilantro = false, CotjaCheese = true },
            new StreetCorn() { Size = Size.Large, Cilantro = true, CotjaCheese = true },
        };

        /// <summary>
        /// Tests that each unique combinations of Sides are in Menu
        /// </summary>
        [Fact]
        public void SideUniqueCombinationTest()
        {
            bool foundItem = false;

            foreach (IMenuItem item in _expectedSides)
            {
                if (item is Fries)
                {
                    bool foundName = Menu.Sides.Any(e => e.Name == item.Name);
                    bool foundSize = Menu.Sides.Any(e => e is Fries f && item is Fries fr && f.Size == fr.Size);
                    bool foundCurly = Menu.Sides.Any(e => e is Fries f && item is Fries fr && f.Curly == fr.Curly);

                    if (foundName && foundSize && foundCurly) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is RefriedBeans)
                {
                    bool foundName = Menu.Sides.Any(e => e.Name == item.Name);
                    bool foundSize = Menu.Sides.Any(e => e is RefriedBeans r && item is RefriedBeans re && r.Size == re.Size);
                    bool foundOnion = Menu.Sides.Any(e => e is RefriedBeans r && item is RefriedBeans re && r.Onions == re.Onions);
                    bool foundCheese = Menu.Sides.Any(e => e is RefriedBeans r && item is RefriedBeans re && r.CheddarCheese == re.CheddarCheese);

                    if (foundName && foundSize && foundOnion && foundCheese) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is StreetCorn)
                {
                    bool foundName = Menu.Sides.Any(e => e.Name == item.Name);
                    bool foundSize = Menu.Sides.Any(e => e is StreetCorn s && item is StreetCorn st && s.Size == st.Size);
                    bool foundCilantro = Menu.Sides.Any(e => e is StreetCorn s && item is StreetCorn st && s.Cilantro == st.Cilantro);
                    bool foundCheese = Menu.Sides.Any(e => e is StreetCorn s && item is StreetCorn st && s.CotjaCheese == st.CotjaCheese);

                    if (foundName && foundSize && foundCilantro && foundCheese) { foundItem = true; }
                    else { foundItem = false; break; }
                }

            }

            Assert.True(foundItem);
        }

        /// <summary>
        /// A private list to contain all possible combinations of Drink menu items
        /// </summary>
        private List<IMenuItem> _expectedDrinks = new()
        {
            //All combinations below hold values of drink size and flavor with the exception of ice

            //All AguaFresca Combinations
            new AguaFresca() { DrinkSize = Size.Kids, DrinkFlavor = Flavor.Cucumber },
            new AguaFresca() { DrinkSize = Size.Kids, DrinkFlavor = Flavor.Strawberry },
            new AguaFresca() { DrinkSize = Size.Kids, DrinkFlavor = Flavor.Limonada },
            new AguaFresca() { DrinkSize = Size.Kids, DrinkFlavor = Flavor.Tamarind },
            new AguaFresca() { DrinkSize = Size.Kids, DrinkFlavor = Flavor.Lime },
            new AguaFresca() { DrinkSize = Size.Small, DrinkFlavor = Flavor.Cucumber },
            new AguaFresca() { DrinkSize = Size.Small, DrinkFlavor = Flavor.Strawberry },
            new AguaFresca() { DrinkSize = Size.Small, DrinkFlavor = Flavor.Limonada },
            new AguaFresca() { DrinkSize = Size.Small, DrinkFlavor = Flavor.Tamarind },
            new AguaFresca() { DrinkSize = Size.Small, DrinkFlavor = Flavor.Lime },
            new AguaFresca() { DrinkSize = Size.Medium, DrinkFlavor = Flavor.Cucumber },
            new AguaFresca() { DrinkSize = Size.Medium, DrinkFlavor = Flavor.Strawberry },
            new AguaFresca() { DrinkSize = Size.Medium, DrinkFlavor = Flavor.Limonada },
            new AguaFresca() { DrinkSize = Size.Medium, DrinkFlavor = Flavor.Tamarind },
            new AguaFresca() { DrinkSize = Size.Medium, DrinkFlavor = Flavor.Lime },
            new AguaFresca() { DrinkSize = Size.Large, DrinkFlavor = Flavor.Cucumber },
            new AguaFresca() { DrinkSize = Size.Large, DrinkFlavor = Flavor.Strawberry },
            new AguaFresca() { DrinkSize = Size.Large, DrinkFlavor = Flavor.Limonada },
            new AguaFresca() { DrinkSize = Size.Large, DrinkFlavor = Flavor.Tamarind },
            new AguaFresca() { DrinkSize = Size.Large, DrinkFlavor = Flavor.Lime },
            //All Horchata Combinations
            new Horchata() { DrinkSize = Size.Kids },
            new Horchata() { DrinkSize = Size.Small },
            new Horchata() { DrinkSize = Size.Medium },
            new Horchata() { DrinkSize = Size.Large },
            //All Milk Combinations
            new Milk() { Chocolate = true },
            new Milk() { Chocolate = false },
        };

        /// <summary>
        /// Tests that each unique combinations of Drink is in Menu
        /// </summary>
        [Fact]
        public void DrinkUniqueCombinationTest()
        {
            bool foundItem = false;

            foreach (IMenuItem item in _expectedDrinks)
            {
                if(item is AguaFresca)
                {
                    bool foundName = Menu.Drinks.Any(e => e.Name == item.Name);
                    bool foundDrinkSize = Menu.Drinks.Any(e => e is AguaFresca a && item is AguaFresca ag && a.DrinkSize == ag.DrinkSize);
                    bool foundDrinkFlavor = Menu.Drinks.Any(e => e is AguaFresca a && item is AguaFresca ag && a.DrinkFlavor == ag.DrinkFlavor);

                    if (foundName && foundDrinkSize && foundDrinkFlavor) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if(item is Horchata)
                {
                    bool foundName = Menu.Drinks.Any(e => e.Name == item.Name);
                    bool foundDrinkSize = Menu.Drinks.Any(e => e is Horchata h && item is Horchata ho && h.DrinkSize == ho.DrinkSize);

                    if (foundName && foundDrinkSize) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if(item is Milk)
                {
                    bool foundName = Menu.Drinks.Any(e => e.Name == item.Name);
                    bool foundChocolate = Menu.Drinks.Any(e => e is Milk m && item is Milk mi && m.DrinkSize == mi.DrinkSize);

                    if (foundName && foundChocolate) { foundItem = true; }
                    else { foundItem = false; break; }
                }

            }

            Assert.True(foundItem);
        }

        /// <summary>
        /// A private list to contain all possible combinations of KidsMeal menu items
        /// </summary>
        private List<IMenuItem> _expectedKidsMeals = new()
        {
            //All SlidersMeal Combinations
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new AguaFresca(), SideChoice = new Fries() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new Horchata(), SideChoice = new Fries() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new Milk(), SideChoice = new Fries() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new AguaFresca(), SideChoice = new RefriedBeans() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new Horchata(), SideChoice = new RefriedBeans() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new Milk(), SideChoice = new RefriedBeans() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new AguaFresca(), SideChoice = new StreetCorn() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new Horchata(), SideChoice = new StreetCorn() },
            new SlidersMeal() { AmericanCheese = true, DrinkChoice = new Milk(), SideChoice = new StreetCorn() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new AguaFresca(), SideChoice = new Fries() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new Horchata(), SideChoice = new Fries() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new Milk(), SideChoice = new Fries() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new AguaFresca(), SideChoice = new RefriedBeans() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new Horchata(), SideChoice = new RefriedBeans() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new Milk(), SideChoice = new RefriedBeans() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new AguaFresca(), SideChoice = new StreetCorn() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new Horchata(), SideChoice = new StreetCorn() },
            new SlidersMeal() { AmericanCheese = false, DrinkChoice = new Milk(), SideChoice = new StreetCorn() },
            //All CornDogBitesMeal Combinations
            new CornDogBitesMeal() { DrinkChoice = new AguaFresca(), SideChoice = new Fries() },
            new CornDogBitesMeal() { DrinkChoice = new Horchata(), SideChoice = new Fries() },
            new CornDogBitesMeal() { DrinkChoice = new Milk(), SideChoice = new Fries() },
            new CornDogBitesMeal() { DrinkChoice = new AguaFresca(), SideChoice = new RefriedBeans() },
            new CornDogBitesMeal() { DrinkChoice = new Horchata(), SideChoice = new RefriedBeans() },
            new CornDogBitesMeal() { DrinkChoice = new Milk(), SideChoice = new RefriedBeans() },
            new CornDogBitesMeal() { DrinkChoice = new AguaFresca(), SideChoice = new StreetCorn() },
            new CornDogBitesMeal() { DrinkChoice = new Horchata(), SideChoice = new StreetCorn() },
            new CornDogBitesMeal() { DrinkChoice = new Milk(), SideChoice = new StreetCorn() },
            //All ChickenNuggetsMeal Combinations
            new ChickenNuggetsMeal() { DrinkChoice = new AguaFresca(), SideChoice = new Fries() },
            new ChickenNuggetsMeal() { DrinkChoice = new Horchata(), SideChoice = new Fries() },
            new ChickenNuggetsMeal() { DrinkChoice = new Milk(), SideChoice = new Fries() },
            new ChickenNuggetsMeal() { DrinkChoice = new AguaFresca(), SideChoice = new RefriedBeans() },
            new ChickenNuggetsMeal() { DrinkChoice = new Horchata(), SideChoice = new RefriedBeans() },
            new ChickenNuggetsMeal() { DrinkChoice = new Milk(), SideChoice = new RefriedBeans() },
            new ChickenNuggetsMeal() { DrinkChoice = new AguaFresca(), SideChoice = new StreetCorn() },
            new ChickenNuggetsMeal() { DrinkChoice = new Horchata(), SideChoice = new StreetCorn() },
            new ChickenNuggetsMeal() { DrinkChoice = new Milk(), SideChoice = new StreetCorn() },
        };

        /// <summary>
        /// Tests that each unique combinations of KidsMeals are in Menu
        /// </summary>
        [Fact]
        public void KidsMealUniqueCombinationTest()
        {
            bool foundItem = false;

            foreach (IMenuItem item in _expectedKidsMeals)
            {
                if (item is CornDogBitesMeal || item is ChickenNuggetsMeal)
                {
                    bool foundName = Menu.KidsMeals.Any(e => e.Name == item.Name);
                    bool foundDrinkChoice = Menu.KidsMeals.Any(e => e is KidsMeal k && item is KidsMeal km && k.DrinkChoice.Name == km.DrinkChoice.Name);
                    bool foundSideChoice = Menu.KidsMeals.Any(e => e is KidsMeal k && item is KidsMeal km && k.SideChoice.Name == km.SideChoice.Name);

                    if (foundName && foundDrinkChoice && foundSideChoice) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                else
                {
                    bool foundName = Menu.KidsMeals.Any(e => e.Name == item.Name);
                    bool foundCheese = Menu.KidsMeals.Any(e => e is SlidersMeal s && item is SlidersMeal sl && s.AmericanCheese == sl.AmericanCheese);
                    bool foundDrinkChoice = Menu.KidsMeals.Any(e => e is SlidersMeal s && item is SlidersMeal sl && s.DrinkChoice.Name == sl.DrinkChoice.Name);
                    bool foundSideChoice = Menu.KidsMeals.Any(e => e is SlidersMeal s && item is SlidersMeal sl && s.SideChoice.Name == sl.SideChoice.Name);

                    if (foundName && foundCheese && foundDrinkChoice && foundSideChoice) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                
            }

            Assert.True(foundItem);
        }

        /// <summary>
        /// A private list of the FullMenu with each combination of all menu items
        /// </summary>
        /// <returns>A list of all combinations of Menu Items</returns>
        private IEnumerable<IMenuItem> ExpectedFullMenu()
        {
            List<IMenuItem> fullMenu = new();

            foreach (IMenuItem item in Menu.Entrees)
            {
                fullMenu.Add(item);
            }

            foreach (IMenuItem item in Menu.Sides)
            {
                fullMenu.Add(item);
            }

            foreach (IMenuItem item in Menu.Drinks)
            {
                fullMenu.Add(item);
            }

            foreach (IMenuItem item in Menu.KidsMeals)
            {
                fullMenu.Add(item);
            }

            return fullMenu;
        }

        /// <summary>
        /// Tests that each unique combinations of KidsMeals are in Menu
        /// </summary>
        [Fact]
        public void FullMenuUniqueCombinationTest()
        {
            List<IMenuItem> expectedFullMenu = (List<IMenuItem>)ExpectedFullMenu();

            bool foundItem = false;

            foreach (IMenuItem item in expectedFullMenu)
            {
                if (item is Entree)
                {
                    bool foundName = Menu.Entrees.Any(e => e.Name == item.Name);

                    if (foundName) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is Fries)
                {
                    bool foundName = Menu.Sides.Any(e => e.Name == item.Name);
                    bool foundSize = Menu.Sides.Any(e => e is Fries f && item is Fries fr && f.Size == fr.Size);
                    bool foundCurly = Menu.Sides.Any(e => e is Fries f && item is Fries fr && f.Curly == fr.Curly);

                    if (foundName && foundSize && foundCurly) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is RefriedBeans)
                {
                    bool foundName = Menu.Sides.Any(e => e.Name == item.Name);
                    bool foundSize = Menu.Sides.Any(e => e is RefriedBeans r && item is RefriedBeans re && r.Size == re.Size);
                    bool foundOnion = Menu.Sides.Any(e => e is RefriedBeans r && item is RefriedBeans re && r.Onions == re.Onions);
                    bool foundCheese = Menu.Sides.Any(e => e is RefriedBeans r && item is RefriedBeans re && r.CheddarCheese == re.CheddarCheese);

                    if (foundName && foundSize && foundOnion && foundCheese) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is StreetCorn)
                {
                    bool foundName = Menu.Sides.Any(e => e.Name == item.Name);
                    bool foundSize = Menu.Sides.Any(e => e is StreetCorn s && item is StreetCorn st && s.Size == st.Size);
                    bool foundCilantro = Menu.Sides.Any(e => e is StreetCorn s && item is StreetCorn st && s.Cilantro == st.Cilantro);
                    bool foundCheese = Menu.Sides.Any(e => e is StreetCorn s && item is StreetCorn st && s.CotjaCheese == st.CotjaCheese);

                    if (foundName && foundSize && foundCilantro && foundCheese) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is AguaFresca)
                {
                    bool foundName = Menu.Drinks.Any(e => e.Name == item.Name);
                    bool foundDrinkSize = Menu.Drinks.Any(e => e is AguaFresca a && item is AguaFresca ag && a.DrinkSize == ag.DrinkSize);
                    bool foundDrinkFlavor = Menu.Drinks.Any(e => e is AguaFresca a && item is AguaFresca ag && a.DrinkFlavor == ag.DrinkFlavor);

                    if (foundName && foundDrinkSize && foundDrinkFlavor) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is Horchata)
                {
                    bool foundName = Menu.Drinks.Any(e => e.Name == item.Name);
                    bool foundDrinkSize = Menu.Drinks.Any(e => e is Horchata h && item is Horchata ho && h.DrinkSize == ho.DrinkSize);

                    if (foundName && foundDrinkSize) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is Milk)
                {
                    bool foundName = Menu.Drinks.Any(e => e.Name == item.Name);
                    bool foundChocolate = Menu.Drinks.Any(e => e is Milk m && item is Milk mi && m.DrinkSize == mi.DrinkSize);

                    if (foundName && foundChocolate) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is CornDogBitesMeal || item is ChickenNuggetsMeal)
                {
                    bool foundName = Menu.KidsMeals.Any(e => e.Name == item.Name);
                    bool foundDrinkChoice = Menu.KidsMeals.Any(e => e is KidsMeal k && item is KidsMeal km && k.DrinkChoice.Name == km.DrinkChoice.Name);
                    bool foundSideChoice = Menu.KidsMeals.Any(e => e is KidsMeal k && item is KidsMeal km && k.SideChoice.Name == km.SideChoice.Name);

                    if (foundName && foundDrinkChoice && foundSideChoice) { foundItem = true; }
                    else { foundItem = false; break; }
                }
                if (item is SlidersMeal)
                {
                    bool foundName = Menu.KidsMeals.Any(e => e.Name == item.Name);
                    bool foundCheese = Menu.KidsMeals.Any(e => e is SlidersMeal s && item is SlidersMeal sl && s.AmericanCheese == sl.AmericanCheese);
                    bool foundDrinkChoice = Menu.KidsMeals.Any(e => e is SlidersMeal s && item is SlidersMeal sl && s.DrinkChoice.Name == sl.DrinkChoice.Name);
                    bool foundSideChoice = Menu.KidsMeals.Any(e => e is SlidersMeal s && item is SlidersMeal sl && s.SideChoice.Name == sl.SideChoice.Name);

                    if (foundName && foundCheese && foundDrinkChoice && foundSideChoice) { foundItem = true; }
                    else { foundItem = false; break; }
                }
            }

            Assert.True(foundItem);
        }

        /// <summary>
        /// A private list of the IngredientItems that should be in the menu
        /// </summary>
        /// <returns>A list of the expected Ingredients Items in the Menu</returns>
        private IEnumerable<IngredientItems> ExpectedIngredients()
        {
            List<IngredientItems> ingredientItems = new();
            Ingredient[] ingredients = (Ingredient[])Enum.GetValues(typeof(Ingredient));

            foreach (Ingredient i in ingredients)
            {
                IngredientItems newIngredient = new(i);
                ingredientItems.Add(newIngredient);
            }

            return ingredientItems;
        }

        /// <summary>
        /// Tests that all Ingredient Items are in the Menu
        /// </summary>
        [Fact]
        public void IngredientUniqueCombinationTest()
        {
            List<IngredientItems> expectedIngredientItems = (List<IngredientItems>)ExpectedIngredients();

            foreach (IngredientItems item in expectedIngredientItems)
            {
                bool foundItem = Menu.Ingredients.Any(e => e.Name == item.Name);

                Assert.True(foundItem);
            }
        }

        /// <summary>
        /// A private list of Salsas that should be in the menu
        /// </summary>
        /// <returns>A list of the expected Salsa Types in the Menu</returns>
        private IEnumerable<Salsa> ExpectedSalsas()
        {
            List<Salsa> salsas = new()
            {
                Salsa.None,
                Salsa.Mild,
                Salsa.Medium,
                Salsa.Hot,
                Salsa.Green,
            };

            return salsas;
        }

        /// <summary>
        /// Tests that all Salsa Types are in the Menu
        /// </summary>
        [Fact]
        public void SalsaUniqueCombinationTest()
        {
            List<Salsa> expectedSalsas = (List<Salsa>)ExpectedSalsas();

            Assert.True(expectedSalsas.All(s => Menu.Salsas.Contains(s)));
        }

        #endregion

        #region FilterSearchTests

        /// <summary>
        /// Tests that, if the search is null, should display the full menu
        /// </summary>
        [Fact]
        public void SearchIsNullTest()
        {
            bool result = false;
            string? nullString = null;

            List<IMenuItem> drinks = (List<IMenuItem>)Menu.Drinks;
            List<IMenuItem> entrees = (List<IMenuItem>)Menu.Entrees;
            List<IMenuItem> sides = (List<IMenuItem>)Menu.Sides;
            List<IMenuItem> kidsMeal = (List<IMenuItem>)Menu.KidsMeals;

            drinks = (List<IMenuItem>)Menu.SearchByDrink(nullString);
            entrees = (List<IMenuItem>)Menu.SearchByEntree(nullString);
            sides = (List<IMenuItem>)Menu.SearchBySide(nullString);
            kidsMeal = (List<IMenuItem>)Menu.SearchByKidsMenu(nullString);

            if (drinks.Count != 0 && entrees.Count != 0 && sides.Count != 0 && kidsMeal.Count != 0)
            {
                result = true;
            }

            Assert.True(result);
        }

        /// <summary>
        /// Tests that the minimum and the maximum price of the menu items correctly corrseponds
        /// to the amount of items in each section of the menu (Entree, Sides, etc.)
        /// </summary>
        /// <param name="min">The minimum price</param>
        /// <param name="max">The maximum price</param>
        [Theory]
        [InlineData(null, null)]
        [InlineData(null, 10.0)]
        [InlineData(7.0, null)]
        [InlineData(5.0, 10.0)]
        public void MinMaxPriceTest(double? min, double? max)
        {
            bool result = false;

            IEnumerable<IMenuItem> drinks = Menu.Drinks;
            IEnumerable<IMenuItem> entrees = Menu.Entrees;
            IEnumerable<IMenuItem> sides = Menu.Sides;
            IEnumerable<IMenuItem> kidsMeal = Menu.KidsMeals;

            drinks = Menu.FilterPrice(drinks, min, max);
            entrees = Menu.FilterPrice(entrees, min, max);
            sides = Menu.FilterPrice(sides, min, max);
            kidsMeal = Menu.FilterPrice(kidsMeal, min, max);

            if (min == null && max == null)
            {
                if (drinks.Count() == 26 && entrees.Count() == 7 && sides.Count() == 40 && kidsMeal.Count() == 36)
                {
                    result = true;
                }
            }
            else if (min == null && max != null)
            {
                if (drinks.Count() == 26 && entrees.Count() == 4 && sides.Count() == 40 && kidsMeal.Count() == 36)
                {
                    result = true;
                }
            }
            else if (min != null && max == null)
            {
                if (drinks.Count() == 0 && entrees.Count() == 7 && sides.Count() == 0 && kidsMeal.Count() == 12)
                {
                    result = true;
                }
            }
            else
            {
                if (drinks.Count() == 0 && entrees.Count() == 4 && sides.Count() == 4 && kidsMeal.Count() == 36)
                {
                    result = true;
                }
            }

            Assert.True(result);
        }

        /// <summary>
        /// Tests that the minimum and the maximum calories of the menu items correctly corrseponds
        /// to the amount of items in each section of the menu (Entree, Sides, etc.)
        /// </summary>
        /// <param name="min">The minimum calories</param>
        /// <param name="max">The maximum calories</param>
        [Theory]
        [InlineData(null, null)]
        [InlineData(null, 300.0)]
        [InlineData(600.0, null)]
        [InlineData(200.0, 450.0)]
        public void MinMaxCaloriesTest(double? min, double? max)
        {
            bool result = false;

            IEnumerable<IMenuItem> drinks = Menu.Drinks;
            IEnumerable<IMenuItem> entrees = Menu.Entrees;
            IEnumerable<IMenuItem> sides = Menu.Sides;
            IEnumerable<IMenuItem> kidsMeal = Menu.KidsMeals;

            drinks = Menu.FilterCalories(drinks, min, max);
            entrees = Menu.FilterCalories(entrees, min, max);
            sides = Menu.FilterCalories(sides, min, max);
            kidsMeal = Menu.FilterCalories(kidsMeal, min, max);

            if (min == null && max == null)
            {
                if (drinks.Count() == 26 && entrees.Count() == 7 && sides.Count() == 40 && kidsMeal.Count() == 36)
                {
                    result = true;
                }
            }
            else if (min == null && max != null)
            {
                if (drinks.Count() == 25 && entrees.Count() == 2 && sides.Count() == 28 && kidsMeal.Count() == 0)
                {
                    result = true;
                }
            }
            else if (min != null && max == null)
            {
                if (drinks.Count() == 0 && entrees.Count() == 5 && sides.Count() == 0 && kidsMeal.Count() == 36)
                {
                    result = true;
                }
            }
            else
            {
                if (drinks.Count() == 7 && entrees.Count() == 2 && sides.Count() == 26 && kidsMeal.Count() == 0)
                {
                    result = true;
                }
            }

            Assert.True(result);
        }

        /// <summary>
        /// Checks that the count for the searched entrees have the expected count
        /// </summary>
        /// <param name="searchTerm">The search term for the entree</param>
        /// <param name="expectedCount">The expected count for the entree</param>
        [Theory]
        [InlineData(null, 7)] 
        [InlineData("", 7)] 
        [InlineData("b", 5)] 
        [InlineData("chicken", 3)] 
        [InlineData("fajita nachos", 1)] 
        [InlineData("nachos chicken", 2)] 
        [InlineData("Nachos Chicken", 2)] 
        public void SearchByEntreeCorrectlyReturnsEntreeCountTest(string searchTerm, int expectedCount)
        {
            IEnumerable<IMenuItem> result = Menu.SearchByEntree(searchTerm);

            int actualCount = result.Count();
            Assert.Equal(expectedCount, actualCount);
        }

        /// <summary>
        /// Checks that the count for the searched sides have the expected count
        /// </summary>
        /// <param name="searchTerm">The search term for the sides</param>
        /// <param name="expectedCount">The expected count for the sides</param>
        [Theory]
        [InlineData(null, 40)]
        [InlineData("", 40)]
        [InlineData("b", 16)]
        [InlineData("street", 16)]
        [InlineData("street corn", 16)]
        [InlineData("refried", 16)]
        [InlineData("Fries", 8)]
        public void SearchBySidesCorrectlyReturnsSidesCountTest(string searchTerm, int expectedCount)
        {
            IEnumerable<IMenuItem> result = Menu.SearchBySide(searchTerm);

            int actualCount = result.Count();
            Assert.Equal(expectedCount, actualCount);
        }

        /// <summary>
        /// Checks that the count for the searched drinks have the expected count
        /// </summary>
        /// <param name="searchTerm">The search term for the drinks</param>
        /// <param name="expectedCount">The expected count for the drinks</param>
        [Theory]
        [InlineData(null, 26)]
        [InlineData("", 26)]
        [InlineData("b", 8)]
        [InlineData("agua", 20)]
        [InlineData("agua fresca", 20)]
        [InlineData("Horchata", 4)]
        [InlineData("Milk", 2)]
        public void SearchByDrinksCorrectlyReturnsDrinksCountTest(string searchTerm, int expectedCount)
        {
            IEnumerable<IMenuItem> result = Menu.SearchByDrink(searchTerm);

            int actualCount = result.Count();
            Assert.Equal(expectedCount, actualCount);
        }

        /// <summary>
        /// Checks that the count for the searched drinks have the expected count
        /// </summary>
        /// <param name="searchTerm">The search term for the drinks</param>
        /// <param name="expectedCount">The expected count for the drinks</param>
        [Theory]
        [InlineData(null, 36)]
        [InlineData("", 36)]
        [InlineData("b", 18)]
        [InlineData("chicken", 9)]
        [InlineData("Chicken Nuggets", 9)]
        [InlineData("Corn Dog Bites", 9)]
        [InlineData("sliders", 18)]
        public void SearchByKidsMenuCorrectlyReturnsKidsMealCountTest(string searchTerm, int expectedCount)
        {
            IEnumerable<IMenuItem> result = Menu.SearchByKidsMenu(searchTerm);

            int actualCount = result.Count();
            Assert.Equal(expectedCount, actualCount);
        }

        #endregion
    }
}
