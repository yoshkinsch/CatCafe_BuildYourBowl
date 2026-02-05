namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the StreetCorn class
    /// </summary>
    public class StreetCorn : Side
    {
        /// <summary>
        /// Public constructor for a street corn side
        /// </summary>
        /// <param name="size">The size of the side</param>
        public StreetCorn(Size size) : base(300)
        {
            //Properties that should not be changed
            Name = "Street Corn";
            Description = "The zestiest corn out there";

            //Properties that will most likely be changed
            Size = size;
        }

        /// <summary>
        /// Public default constructor for a street corn side
        /// </summary>
        /// <param name="size">The size of the side</param>
        public StreetCorn() : base(300)
        {
            //Properties that should not be changed
            Name = "Street Corn";
            Description = "The zestiest corn out there";
        }

        /// <summary>
        /// Name of the street corn side
        /// </summary>
        public override string Name { get; } 

        /// <summary>
        /// Description of the street corn side
        /// </summary>
        public override string Description { get; }

        /// <summary>
        /// private backing field for the Size property
        /// </summary>
        private Size _size = Size.Medium;

        /// <summary>
        /// Size of the street corn side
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
        /// Private backing field for the CotjaCheese property
        /// </summary>
        private bool _cotjaCheese = true;

        /// <summary>
        /// CotjaCheese for this Side
        /// </summary>
        public bool CotjaCheese
        {
            get { return _cotjaCheese; }
            set
            {
                _cotjaCheese = value;
                OnPropertyChanged(nameof(CotjaCheese));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Private backing field for the Cilantro property
        /// </summary>
        private bool _cilantro = true;

        /// <summary>
        /// Cilantro for this Side
        /// </summary>
        public bool Cilantro
        {
            get { return _cilantro; }
            set
            {
                _cilantro = value;
                OnPropertyChanged(nameof(Cilantro));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        //Temporary will change in future milestones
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

                if (!Cilantro)
                {
                    cals -= 5;
                }

                if (!CotjaCheese)
                {
                    cals -= 80;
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
        /// The price of street corn side
        /// </summary>
        public override decimal Price
        {
            get
            {
                decimal price = 4.50m;

                switch (Size)
                {
                    case Size.Kids:
                        price = 3.25m;
                        break;
                    case Size.Small:
                        price = 3.75m;
                        break;
                    case Size.Large:
                        price = 5.50m;
                        break;
                }

                return price;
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

                if (!CotjaCheese)
                {
                    instructions.Add("Hold Cotja Cheese");
                }

                if (!Cilantro)
                {
                    instructions.Add("Hold Cilantro");
                }

                return instructions;
            }
        }
    }
}
