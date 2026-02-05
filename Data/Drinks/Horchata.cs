namespace BuildYourBowl.Data
{
    /// <summary>
    /// The Horchata drink class
    /// </summary>
    public class Horchata : Drink
    {
        public Horchata(bool hasIce, Size drinkSize)
        {
            Ice = hasIce;
            DrinkSize = drinkSize;
        }

        public Horchata()
        {
            Ice = true;
        }

        /// <summary>
        /// The name of the Horchata drink instance
        /// </summary>
        public override string Name { get; } = "Horchata";

        /// <summary>
        /// The description of the horchata drink
        /// </summary>
        public override string Description { get; } = "Milky drink with cinnamon";

        /// <summary>
        /// Private backing field for the Ice property
        /// </summary>
        private bool _ice = true;

        /// <summary>
        /// Whether or not the horchata drink has ice
        /// </summary>
        public bool Ice
        {
            get { return _ice; }
            set
            {
                _ice = value;
                OnPropertyChanged(nameof(Ice));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Private backing field for the DrinkSize property
        /// </summary>
        private Size _drinkSize = Size.Kids;

        /// <summary>
        /// The size of the horchata Drink
        /// </summary>
        public override Size DrinkSize
        {
            get { return _drinkSize; }
            set
            {
                _drinkSize = value;
                OnPropertyChanged(nameof(DrinkSize));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// The price of a horchata drink
        /// </summary>
        /// <remarks>
        /// The price will change depending on the size of the drink
        /// </remarks>
        public override decimal Price
        {
            get
            {
                decimal price = 3.50m;

                switch (DrinkSize)
                {
                    case Size.Kids:
                        price = 2.50m;
                        break;
                    case Size.Small:
                        price = 3.00m;
                        break;
                    case Size.Large:
                        price = 4.25m;
                        break;
                }

                return price;
            }
        }

        /// <summary>
        /// The amount of calories in the horchata drink
        /// </summary>
        /// <remarks>
        /// Calories change depending on if there is ice in the drink and the size of the drink
        /// </remarks>
        public override uint Calories
        {
            get
            {
                double cals = 280;
                if (!Ice) { cals += 30; }

                switch (DrinkSize)
                {
                    case Size.Kids:
                        cals *= 0.60;
                        break;
                    case Size.Small:
                        cals *= 0.75;
                        break;
                    case Size.Large:
                        cals *= 1.50;
                        break;
                }

                return (uint)cals;
            }
        }

        /// <summary>
        /// The information for preparation of the horchata drink
        /// </summary>
        /// <remarks>
        /// May include to hold the ice and will include the size of the drink
        /// </remarks>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                switch (DrinkSize)
                {
                    case Size.Kids:
                        instructions.Add("Kids");
                        break;
                    case Size.Small:
                        instructions.Add("Small");
                        break;
                    case Size.Medium:
                        instructions.Add("Medium");
                        break;
                    case Size.Large:
                        instructions.Add("Large");
                        break;
                }

                if (!Ice) { instructions.Add("Hold Ice"); }

                return instructions;
            }
        }
        
    }
}
