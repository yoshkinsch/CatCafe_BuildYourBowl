using System.ComponentModel;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// Interface for each item on the menu
    /// Requires them to have a Name, Description, Price, Calories, and PreparationInformation
    /// </summary>
    public interface IMenuItem : INotifyPropertyChanged
    {
        /// <summary>
        /// Name of the menu item
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Description of the menu item
        /// </summary>
        string Description { get; }
        
        /// <summary>
        /// Price of the menu item
        /// </summary>
        decimal Price { get; }

        /// <summary>
        /// Calories of the menu item
        /// </summary>
        uint Calories { get; }

        /// <summary>
        /// Preparation information for the menu item
        /// </summary>
        IEnumerable<string> PreparationInformation { get; }
    }
}
