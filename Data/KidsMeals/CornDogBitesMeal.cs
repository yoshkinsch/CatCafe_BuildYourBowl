using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the CornDogBitesMeal class
    /// </summary>
    public class CornDogBitesMeal : KidsMeal
    {
        /// <summary>
        /// The name of the corn-dog bites meal menu item
        /// </summary>
        public override string Name { get; } = "Corn Dog Bites Kids Meal";

        /// <summary>
        /// The description of the corn-dog bites meal menu item
        /// </summary>
        public override string Description { get; } = "Mini corn dogs with side and drink";

        /// <summary>
        /// Public constructor for a corn-dog bites kids meal
        /// </summary>
        /// <param name="count">The amount of bites in the meal</param>
        /// <param name="drinkChoice">The drink choice of the meal</param>
        /// <param name="sideChoice">The side choice of the meal</param>
        public CornDogBitesMeal(uint count, Drink drinkChoice, Side sideChoice) : base(5, 8, 0.75m, 50, 250)
        {
            ItemCount = count;
            _drinkChoice = drinkChoice;
            _sideChoice = sideChoice;
        }

        /// <summary>
        /// Public default constructor for a chicken nuggets kids meal
        /// </summary>
        public CornDogBitesMeal() : base(5, 8, 0.75m, 50, 250)
        {
            _drinkChoice = new Milk() { DrinkSize = Size.Kids };
            _sideChoice = new Fries() { Size = Size.Kids, Curly = false };
        }

        /// <summary>
        /// Private backing field for the DrinkChoice property
        /// </summary>
        private Drink _drinkChoice;

        /// <summary>
        /// The drink choice of this meal
        /// </summary>
        public override Drink DrinkChoice
        {
            get { return _drinkChoice; }
            set
            {
                _drinkChoice = value;
                _drinkChoice.PropertyChanged += PropertyChangedOfSideOrDrink;
                OnPropertyChanged(nameof(DrinkChoice));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Private backing field for the SideChoice property
        /// </summary>
        private Side _sideChoice;

        /// <summary>
        /// The side choice of this meal
        /// </summary>
        public override Side SideChoice
        {
            get { return _sideChoice; }
            set
            {
                _sideChoice = value;
                _sideChoice.PropertyChanged += PropertyChangedOfSideOrDrink;
                OnPropertyChanged(nameof(SideChoice));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// A custom event that is added onto a new drink that is used to trigger this menu item's prepartion information
        /// </summary>
        /// <param name="sender">Sending Object</param>
        /// <param name="e">EventArgs</param>
        private void PropertyChangedOfSideOrDrink(object? sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(nameof(PreparationInformation));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(Price));
        }

        /// <summary>
        /// The infromation for preparation of the corn-dog bites meal
        /// </summary>
        /// <remarks>
        /// Only information that will be added is if there are extra corn-dog bites added onto the meal
        /// </remarks>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                if(ItemCount > _baseCount)
                {
                    instructions.Add(ItemCount + " Bites");
                }

                instructions.Add("Side: " + SideChoice.Name);
                foreach (string item in SideChoice.PreparationInformation)
                {
                    instructions.Add("      " + item);
                }

                instructions.Add("Drink: " + DrinkChoice.Name);
                foreach (string item in DrinkChoice.PreparationInformation)
                {
                    instructions.Add("      " + item);
                }

                return instructions;
            }
        }
    }
}
