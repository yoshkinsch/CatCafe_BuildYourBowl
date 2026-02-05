using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// Static Menu class for menu items used in the Razor Web Application
    /// </summary>
    public static class Menu
    {
        #region static-enumerables
        /// <summary>
        /// Static property to hold all entree items
        /// </summary>
        public static IEnumerable<IMenuItem> Entrees
        {
            get
            {
                List<IMenuItem> menuItems = new()
                {
                    new Bowl(),
                    new Nachos(),
                    new CarnitasBowl(),
                    new GreenChickenBowl(),
                    new ChickenFajitaNachos(),
                    new ClassicNachos(),
                    new SpicySteakBowl()
                };

                return menuItems;
            }
        }

        /// <summary>
        /// Static property to hold all combinations of side items
        /// </summary>
        public static IEnumerable<IMenuItem> Sides
        {
            get
            {
                List<IMenuItem> menuItems = new()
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

                return menuItems;
            }
        }

        /// <summary>
        /// Static property to hold all combinations of drink items
        /// </summary>
        public static IEnumerable<IMenuItem> Drinks
        {
            get
            {
                List<IMenuItem> menuItems = new()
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

                return menuItems;
            }
        }

        /// <summary>
        /// Static property to hold all combinations of Kids Meal items
        /// </summary>
        public static IEnumerable<IMenuItem> KidsMeals
        {
            get
            {
                List<IMenuItem> menuItems = new()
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

                return menuItems;
            }
        }

        /// <summary>
        /// Static property to hold all the combinations of each Entree, KidsMeal, Side, and Drink
        /// </summary>
        public static IEnumerable<IMenuItem> FullMenu
        {
            get
            {
                List<IMenuItem> fullMenu = new();

                foreach(IMenuItem item in Entrees)
                {
                    fullMenu.Add(item);
                }

                foreach(IMenuItem item in Sides)
                {
                    fullMenu.Add(item);
                }

                foreach(IMenuItem item in Drinks)
                {
                    fullMenu.Add(item);
                }

                foreach(IMenuItem item in KidsMeals)
                {
                    fullMenu.Add(item);
                }

                return fullMenu;
            }
        }

        /// <summary>
        /// Static property to hold all ingredients
        /// </summary>
        public static IEnumerable<IngredientItems> Ingredients
        {
            get
            {
                List<IngredientItems> ingredientItems = new();
                Ingredient[] ingredients = (Ingredient[])Enum.GetValues(typeof(Ingredient));
                
                foreach(Ingredient i in ingredients)
                {
                    IngredientItems newIngredient = new(i);
                    ingredientItems.Add(newIngredient);
                }

                return ingredientItems;
            }
        }

        /// <summary>
        /// Static property to hold all types of salsas
        /// </summary>
        public static IEnumerable<Salsa> Salsas
        {
            get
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
        }
        #endregion

        /// <summary>
        /// Searches through the Enumerable above to find the desired filtered menu item(s)
        /// </summary>
        /// <param name="terms">The search terms for the item</param>
        /// <returns>A filtered list of the menu items</returns>
        public static IEnumerable<IMenuItem> SearchByEntree(string terms)
        {
            if (terms == null || terms == "") return Entrees;

            var filteredItems = Entrees;

            var splitFilter = terms.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            filteredItems = filteredItems.Where(item => 
                    splitFilter.All(term =>
                    item.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                    item.PreparationInformation.Any(info => info.Contains(term, StringComparison.CurrentCultureIgnoreCase)) ||
                    (item is Entree entree && entree.ExtraIngredients.Any(ingredient => ingredient.Included && ingredient.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase)))
                    )
            );

            return filteredItems;
        }

        /// <summary>
        /// Searches through the Enumerable above to find the desired filtered menu item(s)
        /// </summary>
        /// <param name="terms">The search terms for the item</param>
        /// <returns>A filtered list of the menu items</returns>
        public static IEnumerable<IMenuItem> SearchBySide(string terms)
        {
            if (terms == null || terms == "") return Sides;

            var filteredItems = Sides;

            var splitFilter = terms.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            filteredItems = filteredItems.Where(item =>
                    splitFilter.All(term =>
                    item.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                    item.PreparationInformation.Any(info => info.Contains(term, StringComparison.CurrentCultureIgnoreCase))
                    )
            );

            return filteredItems;
        }

        /// <summary>
        /// Searches through the Enumerable above to find the desired filtered menu item(s)
        /// </summary>
        /// <param name="terms">The search terms for the item</param>
        /// <returns>A filtered list of the menu items</returns>
        public static IEnumerable<IMenuItem> SearchByDrink(string terms)
        {
            if (terms == null || terms == "") return Drinks;

            var filteredItems = Drinks;

            var splitFilter = terms.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            filteredItems = filteredItems.Where(item =>
                    splitFilter.All(term =>
                    item.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                    item.PreparationInformation.Any(info => info.Contains(term, StringComparison.CurrentCultureIgnoreCase))
                    )
            );

            return filteredItems;
        }

        /// <summary>
        /// Searches through the Enumerable above to find the desired filtered menu item(s)
        /// </summary>
        /// <param name="terms">The search terms for the item</param>
        /// <returns>A filtered list of the menu items</returns>
        public static IEnumerable<IMenuItem> SearchByKidsMenu(string terms)
        {
            if (terms == null || terms == "") return KidsMeals;

            var filteredItems = KidsMeals;

            var splitFilter = terms.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            filteredItems = filteredItems.Where(item =>
                    splitFilter.All(term =>
                    item.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                    item.PreparationInformation.Any(info => info.Contains(term, StringComparison.CurrentCultureIgnoreCase))
                    )
            );

            return filteredItems;
        }

        /// <summary>
        /// Filters the provided min and max from the menuItem
        /// </summary>
        /// <param name="menuItem">The collection of menu items to filter</param>
        /// <param name="min">The minimum range value</param>
        /// <param name="max">The maximum range value</param>
        /// <returns>The filtered menu item collection</returns>
        public static IEnumerable<IMenuItem> FilterCalories(IEnumerable<IMenuItem> menuItem, double? min, double? max)
        {
            if (min == null && max == null) return menuItem;

            if (min == null)
            {
                return menuItem.Where(menuItem => menuItem.Calories <= max);
            }

            if (max == null)
            {
                return menuItem.Where(menuItem => menuItem.Calories >= min);
            }

            return menuItem.Where(menuItem => menuItem.Calories >= min && menuItem.Calories <= max);
        }

        /// <summary>
        /// Filters the provided min and max from the menuItem
        /// </summary>
        /// <param name="menuItem">The collection of menu items to filter</param>
        /// <param name="min">The minimum range value</param>
        /// <param name="max">The maximum range value</param>
        /// <returns>The filtered menu item collection</returns>
        public static IEnumerable<IMenuItem> FilterPrice(IEnumerable<IMenuItem> menuItem, double? min, double? max)
        {
            if (min == null && max == null) return menuItem;

            if (min == null)
            {
                return menuItem.Where(menuItem => (double)menuItem.Price <= max);
            }

            if (max == null)
            {
                return menuItem.Where(menuItem => (double)menuItem.Price >= min);
            }

            return menuItem.Where(menuItem => (double)menuItem.Price >= min && (double)menuItem.Price <= max);
        }
    }
}
