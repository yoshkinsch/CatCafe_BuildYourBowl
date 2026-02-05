using System.ComponentModel;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// Parent class for drink objects
    /// </summary>
    public abstract class Drink : IMenuItem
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
        /// Name of the drink object
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Description of the drink object
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// Size of the drink object
        /// </summary>
        public abstract Size DrinkSize { get; set; }

        /// <summary>
        /// Price of the drink object
        /// </summary>
        public virtual decimal Price { get; }

        /// <summary>
        /// Calories of the drink object
        /// </summary>
        public virtual uint Calories { get; }

        /// <summary>
        /// Preparation information for the drink object
        /// </summary>
        public abstract IEnumerable<string> PreparationInformation { get; }

        /// <summary>
        /// Overridden ToString Method
        /// </summary>
        /// <returns>A string describing this Drink</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}