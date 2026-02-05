using System.ComponentModel;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// Parent class for kids meal menu items
    /// </summary>
    public abstract class KidsMeal : IMenuItem
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Protected method that handles a property change in this class
        /// </summary>
        /// <param name="propertyName">Name of the property being changed</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Protected field in order to store the kids meal's base amount
        /// </summary>
        protected uint _baseCount;

        /// <summary>
        /// Protected field to store the current count of the kids meal
        /// </summary>
        protected uint _curCount;

        /// <summary>
        /// Protected field to store the maximum count of the kids meal
        /// </summary>
        protected uint _maxCount;

        /// <summary>
        /// The multiplier for the Price property to use when there is more than the base count of bites in the kids meal
        /// </summary>
        protected decimal _multiplierPrice;

        /// <summary>
        /// The multiplier used for the calculation of the calories
        /// </summary>
        protected int _calMultiplier;

        /// <summary>
        /// The base calories of a kids meal
        /// </summary>
        protected double _baseCals;

        /// <summary>
        /// The name of the kids meal
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// The description of the kids meal
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// The amount of food sliders/bites/nuggets in the kids meal
        /// </summary>
        public virtual uint ItemCount
        {
            get => _curCount;
            set
            {
                if (value >= _baseCount && value <= _maxCount)
                {
                    _curCount = value;
                    OnPropertyChanged(nameof(ItemCount));
                    OnPropertyChanged(nameof(Calories));
                    OnPropertyChanged(nameof(Price));
                    OnPropertyChanged(nameof(PreparationInformation));
                }
            }
        }

        /// <summary>
        /// Private backing field for the DrinkChoice property
        /// </summary>
        private Drink _drinkChoice;

        /// <summary>
        /// The drink choice of this meal
        /// </summary>
        public virtual Drink DrinkChoice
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
        public virtual Side SideChoice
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
            OnPropertyChanged(nameof(Name));
        }

        /// <summary>
        /// The price of a kids meal
        /// </summary>
        public virtual decimal Price
        {
            get
            {
                decimal price = 5.99m;

                if (ItemCount > _baseCount)
                {
                    price += (ItemCount - _baseCount) * _multiplierPrice;
                }

                switch (SideChoice.Size)
                {
                    case Size.Small:
                        price += 0.50m;
                        break;
                    case Size.Medium:
                        price += 1.00m;
                        break;
                    case Size.Large:
                        price += 1.50m;
                        break;
                }

                switch (DrinkChoice.DrinkSize)
                {
                    case Size.Small:
                        price += 0.50m;
                        break;
                    case Size.Medium:
                        price += 1.00m;
                        break;
                    case Size.Large:
                        price += 1.50m;
                        break;
                }

                return price;
            }
        }

        /// <summary>
        /// The calories for a kids meal
        /// </summary>
        /// <remarks>
        /// The Sliders meal will override this property because it has American Cheese
        /// </remarks>
        public virtual uint Calories
        {
            get
            {
                double cals = _baseCals; //5 Bites (Default)

                if (ItemCount > _baseCount)
                {
                    cals += (ItemCount - _baseCount) * _calMultiplier;
                }

                cals += SideChoice.Calories;

                cals += DrinkChoice.Calories;

                return (uint)cals;
            }
        }

        /// <summary>
        /// The preparation information for a kids meal
        /// </summary>
        /// <remarks>
        /// This method will most likely be overridden to provide sustainabilty and easy reading for the other classes
        /// </remarks>
        public virtual IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                if (ItemCount > _baseCount)
                {
                    instructions.Add(ItemCount + " Portions");
                }

                return instructions;
            }
        }

        /// <summary>
        /// Public constructor for the KidsMeal abstract class
        /// </summary>
        /// <param name="defaultCount">Default amount of bites in the kids meal - also the base amount</param>
        /// <param name="maxCount">Max amount of bites in the kids meal</param>
        /// <param name="multiplierPrice"> The multiplier that is used for calculating the price </param>
        /// <param name="calsMultiplier"> The multiplier that is used for calculating the calories</param>
        /// <param name="baseCals"> The base amount of calories in the kids meal </param>
        public KidsMeal(uint defaultCount, uint maxCount, decimal multiplierPrice, int calsMultiplier, double baseCals)
        {
            _baseCount = defaultCount;
            _curCount = defaultCount;
            _maxCount = maxCount;
            _multiplierPrice = multiplierPrice;
            _calMultiplier = calsMultiplier;
            _baseCals = baseCals;

            _drinkChoice = new Milk() { DrinkSize = Size.Kids };
            _sideChoice = new Fries() { Size = Size.Kids }; //Default constructor defaults to a kids meal fries
        }

        /// <summary>
        /// Overridden ToString Method
        /// </summary>
        /// <returns>A string describing this Kids Meal</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
