using BooksProject.Core;
using BooksProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BooksProject.Pages
{
    public class ArrticalsModel : PageModel
    {
		private readonly IDataHelper<AuthorPost> PostHelper; 
        public AuthorPost authorPost { get; set; }
		public ArrticalsModel(IDataHelper<AuthorPost> PostHelper)
        {
            this.PostHelper = PostHelper;
			authorPost = new AuthorPost();

		}
        public void OnGet()
        {
            var id = HttpContext.Request.RouteValues["id"];
            authorPost = PostHelper.Find(Convert.ToInt32(id));
        }
    }
}
