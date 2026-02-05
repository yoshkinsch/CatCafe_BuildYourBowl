using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// A review for the Website
    /// </summary>
    public class Review
    {
        /// <summary>
        /// The body of the review that was left
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// The date and time of the review
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// Public constructor for the Review class
        /// </summary>
        /// <param name="text">The body of text of the review</param>
        public Review(string text)
        {
            Text = text;
        }
    }
}
