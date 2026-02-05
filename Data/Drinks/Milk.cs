namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the Milk class
    /// </summary>
    public class Milk : Drink
    {
        /// <summary>
        /// The name of the Milk menu item
        /// </summary>
        public override string Name { get; } = "Milk";

        /// <summary>
        /// The description of the Milk menu item
        /// </summary>
        public override string Description { get; } = "Creamy beverage in plain or chocolate";

        /// <summary>
        /// Private backing field for the Chocolate property
        /// </summary>
        private bool _chocolate = false;

        /// <summary>
        /// Whether or not the milk has chocolate
        /// </summary>
        public bool Chocolate
        {
            get { return _chocolate; }
            set
            {
                _chocolate = value;
                OnPropertyChanged(nameof(Chocolate));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Private backing field for the DrinkSize property
        /// </summary>
        private Size _drinkSize = Size.Kids;

        /// <summary>
        /// Size of the milk menu item
        /// </summary>
        public override Size DrinkSize
        {
            get { return _drinkSize; }
            set
            {
                _drinkSize = Size.Kids;
                OnPropertyChanged(nameof(DrinkSize));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }
        
        /// <summary>
        /// Price of the milk menu item
        /// </summary>
        public override decimal Price { get; } = (decimal)2.50;

        /// <summary>
        /// Calories in the Milk menu item
        /// </summary>
        /// <remarks>
        /// May change depending if there is chocolate in the milk or not
        /// </remarks>
        public override uint Calories
        {
            get
            {
                if (!Chocolate)
                {
                    return 200;
                }
                else
                {
                    return 270;
                }
            }
        }

        /// <summary>
        /// Information for preparation for the milk menu item
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                if (Chocolate)
                {
                    instructions.Add("Chocolate");
                }

                return instructions;
            }
        }
    }
}
