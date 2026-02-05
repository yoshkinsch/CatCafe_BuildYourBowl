using BuildYourBowl.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Website.Pages
{
    /// <summary>
    /// The c# class for the Reviews Razor Page
    /// </summary>
    public class ReviewsModel : PageModel
    {
        /// <summary>
        /// OnGet method for the ReviewsModel class
        /// </summary>
        public void OnGet()
        {
        }

        #region ReviewsAndOnPost

        /// <summary>
        /// The OnPost method to hold information after a website has been closed
        /// </summary>
        public void OnPost()
        {
            //Will be automatically called when there is a post request
            //Will want to add name to the list
            ReviewDatabase.AddReview(TextBody);
            TextBody = null;
        }

        /// <summary>
        /// The text body of the review
        /// </summary>
        [BindProperty]
        public string TextBody { get; set; }

        /// <summary>
        /// Every review currently in the website
        /// </summary>
        public IEnumerable<Review> AllReviews => ReviewDatabase.Reviews;

        #endregion
    }
}
