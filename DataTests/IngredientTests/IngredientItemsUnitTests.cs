using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.DataTests
{
    /// <summary>
    /// Unit Tests for the IngredientItems class
    /// </summary>
    public class IngredientItemsUnitTests
    {
        /// <summary>
        /// Checks whether or not the class implements the INotifyPropertyChanged interface
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            Ingredient ingredient = Ingredient.BlackBeans;
            IngredientItems ingredientItems = new IngredientItems(ingredient);

            Assert.True(ingredientItems is INotifyPropertyChanged);
        }

        /// <summary>
        /// Checks whether the default and included properties are set correctly
        /// </summary>
        /// <param name="ingredient">The ingredient to test</param>
        [Theory]
        [InlineData(Ingredient.BlackBeans)]
        [InlineData(Ingredient.PintoBeans)]
        [InlineData(Ingredient.Queso)]
        [InlineData(Ingredient.Veggies)]
        [InlineData(Ingredient.SourCream)]
        [InlineData(Ingredient.Guacamole)]
        [InlineData(Ingredient.Chicken)]
        [InlineData(Ingredient.Steak)]
        [InlineData(Ingredient.Carnitas)]
        [InlineData(Ingredient.Rice)]
        [InlineData(Ingredient.Chips)]
        public void CheckDefaultandIncludedForAllIngredients(Ingredient ingredient)
        {
            IngredientItems testObj = new IngredientItems(ingredient);

            Assert.False(testObj.Included);
            Assert.False(testObj.Default);
        }

        /// <summary>
        /// Checks that the name for an ingredient is initialized correctly
        /// </summary>
        /// <param name="ingredient">The ingredient to test</param>
        /// <param name="name">The name of the ingredient</param>
        [Theory]
        [InlineData(Ingredient.BlackBeans, "Black Beans")]
        [InlineData(Ingredient.PintoBeans, "Pinto Beans")]
        [InlineData(Ingredient.Queso, "Queso")]
        [InlineData(Ingredient.Veggies, "Veggies")]
        [InlineData(Ingredient.SourCream, "Sour Cream")]
        [InlineData(Ingredient.Guacamole, "Guacamole")]
        [InlineData(Ingredient.Chicken, "Chicken")]
        [InlineData(Ingredient.Steak, "Steak")]
        [InlineData(Ingredient.Carnitas, "Carnitas")]
        [InlineData(Ingredient.Rice, "Rice")]
        [InlineData(Ingredient.Chips, "Chips")]
        public void CheckNamesForAllIngredients(Ingredient ingredient, string name)
        {
            IngredientItems testObj = new IngredientItems(ingredient);

            Assert.Equal(name, testObj.Name);
        }

        /// <summary>
        /// Checks that the unit cost for an ingredient is initialized correctly
        /// </summary>
        /// <param name="ingredient">The ingredient to test</param>
        /// <param name="unitCost">The unit cost of the ingredient</param>
        [Theory]
        [InlineData(Ingredient.BlackBeans, 1)]
        [InlineData(Ingredient.PintoBeans, 1)]
        [InlineData(Ingredient.Queso, 1)]
        [InlineData(Ingredient.Veggies, 0)]
        [InlineData(Ingredient.SourCream, 0)]
        [InlineData(Ingredient.Guacamole, 1)]
        [InlineData(Ingredient.Chicken, 2)]
        [InlineData(Ingredient.Steak, 2)]
        [InlineData(Ingredient.Carnitas, 2)]
        [InlineData(Ingredient.Rice, 0)]
        [InlineData(Ingredient.Chips, 0)]
        public void CheckUnitCostForAllIngredients(Ingredient ingredient, decimal unitCost)
        {
            IngredientItems testObj = new IngredientItems(ingredient);

            Assert.Equal(unitCost, testObj.UnitCost);
        }

        /// <summary>
        /// Checks that the calories for an ingredient is initialized correctly
        /// </summary>
        /// <param name="ingredient">The ingredient to test</param>
        /// <param name="calories">The calories of the ingredient</param>
        [Theory]
        [InlineData(Ingredient.BlackBeans, 130)]
        [InlineData(Ingredient.PintoBeans, 130)]
        [InlineData(Ingredient.Queso, 110)]
        [InlineData(Ingredient.Veggies, 20)]
        [InlineData(Ingredient.SourCream, 100)]
        [InlineData(Ingredient.Guacamole, 150)]
        [InlineData(Ingredient.Chicken, 150)]
        [InlineData(Ingredient.Steak, 180)]
        [InlineData(Ingredient.Carnitas, 210)]
        [InlineData(Ingredient.Rice, 210)]
        [InlineData(Ingredient.Chips, 250)]
        public void CheckCaloriesForAllIngredients(Ingredient ingredient, uint calories)
        {
            IngredientItems testObj = new IngredientItems(ingredient);

            Assert.Equal(calories, testObj.Calories);
        }

        /// <summary>
        /// Checks that the property changed for an ingredient is correctly called
        /// </summary>
        /// <param name="ingredient">The ingredient to test</param>
        [Theory]
        [InlineData(Ingredient.BlackBeans)]
        [InlineData(Ingredient.PintoBeans)]
        [InlineData(Ingredient.Queso)]
        [InlineData(Ingredient.Veggies)]
        [InlineData(Ingredient.SourCream)]
        [InlineData(Ingredient.Guacamole)]
        [InlineData(Ingredient.Chicken)]
        [InlineData(Ingredient.Steak)]
        [InlineData(Ingredient.Carnitas)]
        [InlineData(Ingredient.Rice)]
        [InlineData(Ingredient.Chips)]
        public void ChangingIncludedShouldNotifyPropertyChanges(Ingredient ingredient)
        {
            IngredientItems testObj = new IngredientItems(ingredient);

            //For the assert below, we know all of the ingredient are set to false initially
            //so changing it to true is the only thing we need to worry about
            Assert.PropertyChanged(testObj, "Included", () => {
                testObj.Included = true;
            });
        }



    }
}
