using System.ComponentModel;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// Abstract class for sides on menu items
    /// </summary>
    public abstract class Side : IMenuItem
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Protected method that handles a property change in this class
        /// </summary>
        /// <param name="propertyName">Name of the property being changed</param>
        protected void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Public constructor for a Side
        /// </summary>
        /// <param name="ingredients">Ingredients in the side</param>
        /// <param name="cals">Base calories in the side</param>
        public Side(uint cals)
        {
            Cals = cals;
        }

        /// <summary>
        /// Name of the Side
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Description of the Side
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// Size of the Side
        /// </summary>
        public abstract Size Size { get; set; }

        /// <summary>
        /// Price of the Side
        /// </summary>
        public virtual decimal Price { get; }

        /// <summary>
        /// Calories holder for determining calories in Side
        /// </summary>
        private uint Cals { get; }

        /// <summary>
        /// Calories of the Side
        /// </summary>
        public virtual uint Calories
        {
            get
            {
                double cals = Cals;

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
        public virtual IEnumerable<string> PreparationInformation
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

                return instructions;
            }
        }

        /// <summary>
        /// Overridden ToString Method
        /// </summary>
        /// <returns>A string describing this Side</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
