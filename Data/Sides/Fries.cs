namespace BuildYourBowl.Data
{
    /// <summary>
    /// The definition for the Fries class
    /// </summary>
    public class Fries : Side
    {
        /// <summary>
        /// Public constructor for the fries side
        /// </summary>
        /// <param name="size">The size of the side</param>
        public Fries(Size size, bool hasCurly) : base(350)
        {
            //Properties that should not be changed
            Name = "Fries";
            Description = "Crispy salty sticks of deliciousness";

            //Properties that will most likely be changed
            Size = size;
            Curly = hasCurly;
        }

        /// <summary>
        /// The dummy constructor for a kids size of fries (used mainly in the kids meal classes)
        /// </summary>
        public Fries() : base(350)
        {
            Name = "Fries";
            Description = "Crispy salty sticks of deliciousness";

            Size = Size.Medium;
        }

        /// <summary>
        /// Name of the fries side
        /// </summary>
        public override string Name { get; }

        /// <summary>
        /// Description of the fries side
        /// </summary>
        public override string Description { get; }

        /// <summary>
        /// private backing field for the Size property
        /// </summary>
        private Size _size = Size.Medium;

        /// <summary>
        /// Size of the fries side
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
        /// private backing field for the Curly property
        /// </summary>
        private bool _hasCurly = false;

        /// <summary>
        /// Whether or not the fries are curly
        /// </summary>
        public bool Curly
        {
            get { return _hasCurly; }
            set
            {
                _hasCurly = value;
                OnPropertyChanged(nameof(Curly));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// The price for the fries side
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
        /// Preparation infromation override that allows the Fries class to add "Curly" if the fries are curly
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

                if (Curly)
                {
                    instructions.Add("Curly");
                }

                return instructions;
            }
        }
    }
}
