using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BuildYourBowl.Data
{
    /// <summary>
    /// A static class to hold a list of Reviews and
    /// deserialize the reviews.
    /// </summary>
    public static class ReviewDatabase
    {
        /// <summary>
        /// A private list for storing the reviews on the website
        /// </summary>
        private static List<Review> _reviews;

        static ReviewDatabase()
        {
            if (File.Exists("reviews.json"))
            {
                string json = File.ReadAllText("reviews.json");

                //deserialize turns json into an object (or a list of objects)
                _reviews = JsonConvert.DeserializeObject<List<Review>>(json);
            }
            if (_reviews == null)
            {
                _reviews = new List<Review>();
            }
        }

        /// <summary>
        /// An IEnumerable/List of reviews - public property
        /// </summary>
        public static IEnumerable<Review> Reviews => _reviews.OrderByDescending(r => r.Time);

        /// <summary>
        /// Adds a review to a list of reviews
        /// </summary>
        /// <param name="textBody">The body of text of the review</param>
        public static void AddReview(string textBody)
        {
            if (textBody != null && textBody != "")
            {
                Review review = new(textBody) { Time = DateTime.Now };
                _reviews.Add(review);

                //Add to external database (or json)
                //Serialize turns an object (or list of objects) into json
                File.WriteAllText("reviews.json", JsonConvert.SerializeObject(Reviews));
            }
        }
    }
}
