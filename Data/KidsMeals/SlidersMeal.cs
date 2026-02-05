using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the SlidersMeal class
    /// </summary>
    public class SlidersMeal : KidsMeal
    {

        /// <summary>
        /// The name of the sliders menu item
        /// </summary>
        public override string Name { get; } = "Sliders Kids Meal";

        /// <summary>
        /// The description of the sliders menu item
        /// </summary>
        public override string Description { get; } = "Sliders with side and drink";

        /// <summary>
        /// Public constructor for a sliders kids meal
        /// </summary>
        /// <param name="count">The amount of sliders in this meal</param>
        /// <param name="hasAmericanCheese">Whether or not this meal will contain american cheese</param>
        /// <param name="drinkChoice">Drink choice with the meal</param>
        /// <param name="sideChoice">Side choice with the meal</param>
        public SlidersMeal(uint count, bool hasAmericanCheese, Drink drinkChoice, Side sideChoice) : base(2, 4, 2.00m, 150, 300)
        {
            ItemCount = count;
            AmericanCheese = hasAmericanCheese;
            _drinkChoice = drinkChoice;
            _sideChoice = sideChoice;
        }

        /// <summary>
        /// Public constructor for a sliders kids meal
        /// </summary>
        public SlidersMeal() : base(2, 4, 2.00m, 150, 300)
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
        /// Private backing field for the AmericanCheese property
        /// </summary>
        private bool _americanCheese = true;

        /// <summary>
        /// Whether or not the sliders will contain american cheese
        /// </summary>
        public bool AmericanCheese
        {
            get
            {
                return _americanCheese;
            }
            set
            {
                _americanCheese = value;
                OnPropertyChanged(nameof(AmericanCheese));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// The amount of calories in the sliders menu item
        /// </summary>
        public override uint Calories
        {
            get
            {
                double cals = 300;

                if (ItemCount == _baseCount)
                {
                    if (!AmericanCheese)
                    {
                        cals -= 80;
                    }
                }
                else if (ItemCount > _baseCount && ItemCount <= _maxCount)
                {
                    if (!AmericanCheese)
                    {
                        cals -= 40 * ItemCount;
                        cals += (150 - 40) * ItemCount;
                    }
                    else
                    {
                        cals += 150 * (ItemCount - _baseCount);
                    }


                }

                cals += SideChoice.Calories;

                cals += DrinkChoice.Calories;

                return (uint)cals;
            }
        }

        /// <summary>
        /// The infromation for preparation of the sliders menu item
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                if (ItemCount > _baseCount)
                {
                    instructions.Add(ItemCount + " Sliders");
                }

                if (!AmericanCheese) { instructions.Add("Hold American Cheese"); }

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
