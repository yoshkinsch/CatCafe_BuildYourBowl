namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the RefriedBeans class
    /// </summary>
    public class RefriedBeans : Side
    {
        /// <summary>
        /// Public constructor for refried beans side
        /// </summary>
        /// <param name="size">The size of the side</param>
        public RefriedBeans(Size size) : base(300)
        {
            //Properties that should not be changed
            Name = "Refried Beans";
            Description = "Beans fried not just once but twice";

            //Properties that will most likely be changed
            _size = size;
        }

        /// <summary>
        /// Public default constructor for refried beans side
        /// </summary>
        public RefriedBeans() : base(300)
        {
            Name = "Refried Beans";
            Description = "Beans fried not just once but twice";
        }

        /// <summary>
        /// Name of the refried beans side
        /// </summary>
        public override string Name { get; }

        /// <summary>
        /// Description of the refried beans side
        /// </summary>
        public override string Description { get; }

        /// <summary>
        /// private backing field for the Size property
        /// </summary>
        private Size _size = Size.Medium;

        /// <summary>
        /// Size of the refried beans side
        /// </summary>
        public override Size Size
        {
            get { return _size; }
            set
            {
                _size = value;
                OnPropertyChanged(nameof(Size));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Private backing field for the Cilantro property
        /// </summary>
        private bool _onions = true;

        /// <summary>
        /// Cilantro for this Side
        /// </summary>
        public bool Onions
        {
            get { return _onions; }
            set
            {
                _onions = value;
                OnPropertyChanged(nameof(Onions));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Private backing field for the CotjaCheese property
        /// </summary>
        private bool _cheddarCheese = true;

        /// <summary>
        /// CotjaCheese for this Side
        /// </summary>
        public bool CheddarCheese
        {
            get { return _cheddarCheese; }
            set
            {
                _cheddarCheese = value;
                OnPropertyChanged(nameof(CheddarCheese));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// The price for the refried beans side
        /// </summary>
        public override decimal Price
        {
            get
            {
                decimal price = 3.50m;

                switch (Size)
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
        /// Calories holder for determining calories in Side
        /// </summary>
        private protected uint Cals => 300;

        /// <summary>
        /// Calories of the Side
        /// </summary>
        public override uint Calories
        {
            get
            {
                double cals = Cals;

                if (!CheddarCheese)
                {
                    cals -= 90;
                }

                if (!Onions)
                {
                    cals -= 5;
                }

                switch (Size)
                {
                    case Size.Kids:
                        cals = cals * 0.60;
                        break;
                    case Size.Small:
                        cals = cals * 0.75;
                        break;
                    case Size.Large:
                        cals = cals * 1.50;
                        break;
                }

                return (uint)cals;
            }
        }

        /// <summary>
        /// Preparation Infromation of the Side
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                switch (Size)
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

                if (!CheddarCheese)
                {
                    instructions.Add("Hold Cheddar Cheese");
                }

                if (!Onions)
                {
                    instructions.Add("Hold Onions");
                }

                return instructions;
            }
        }
    }
}
