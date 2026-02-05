namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the AguaFresca Class
    /// </summary>
    public class AguaFresca : Drink
    {
        /// <summary>
        /// The name of the AguaFresca instance
        /// </summary>
        public override string Name { get; } = "Agua Fresca";

        /// <summary>
        /// The description of the agua-fresca menu item
        /// </summary>
        public override string Description { get; } = "Refreshing lightly sweetened fruit drink";

        /// <summary>
        /// Private backing field for the DrinkFlavor property
        /// </summary>
        private Flavor _drinkFlavor = Flavor.Limonada;

        /// <summary>
        /// The flavor of the agua-fresca drink
        /// </summary>
        public Flavor DrinkFlavor
        {
            get { return _drinkFlavor; }
            set
            {
                _drinkFlavor = value;
                OnPropertyChanged(nameof(DrinkFlavor));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Private backing field for the DrinkSize property
        /// </summary>
        private Size _drinkSize = Size.Medium;

        /// <summary>
        /// The size of the agua-fresca drink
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
        /// Private backing field for the Ice property
        /// </summary>
        private bool _ice = true;

        /// <summary>
        /// Whether or not this drink contains ice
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
        /// The price of the agua-fresca drink
        /// </summary>
        /// <remarks>
        /// May change depending on the size of the agua-fresca drink
        /// and if there is tamarind in the drink
        /// </remarks>
        public override decimal Price
        {
            get
            {
                decimal price = 0;

                switch (DrinkSize)
                {
                    case Size.Kids:
                        price += 2.00m;
                        break;
                    case Size.Small:
                        price += 2.50m;
                        break;
                    case Size.Medium:
                        price += 3.00m;
                        break;
                    case Size.Large:
                        price += 3.75m;
                        break;
                }

                if(DrinkFlavor == Flavor.Tamarind) { price += 0.50m; }

                return price;
            }
        }

        /// <summary>
        /// The total number of calories in the agua-fresca drink
        /// </summary>
        public override uint Calories
        {
            get
            {
                double cals = 0;

                if (!Ice) { cals += 10; }

                switch (DrinkFlavor)
                {
                    case Flavor.Limonada:
                    case Flavor.Lime:
                        cals += 125;
                        break;
                    case Flavor.Tamarind:
                    case Flavor.Strawberry:
                        cals += 150;
                        break;
                    case Flavor.Cucumber:
                        cals += 75;
                        break;
                }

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
        /// The information for the preparation for this drink
        /// </summary>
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

                switch (DrinkFlavor)
                {
                    case Flavor.Limonada:
                        instructions.Add("Limonada");
                        break;
                    case Flavor.Lime:
                        instructions.Add("Lime");
                        break;
                    case Flavor.Strawberry:
                        instructions.Add("Strawberry");
                        break;
                    case Flavor.Cucumber:
                        instructions.Add("Cucumber");
                        break;
                    case Flavor.Tamarind:
                        instructions.Add("Tamarind");
                        break;
                }

                if (!Ice) { instructions.Add("Hold Ice"); }

                return instructions;
            }
        }
    }
}
