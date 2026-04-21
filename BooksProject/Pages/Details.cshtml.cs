using BooksProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BooksProject.Pages
{
	public class DetailsModel : PageModel
	{
		private readonly IDataHelper<BooksProject.Core.Author> dataHelper;

        public DetailsModel(IDataHelper<BooksProject.Core.Author> dataHelper)
        {
            this.dataHelper = dataHelper;
        }
		
        public BooksProject.Core.Author Author { get; set; }

		public void OnGet(int id)
		{
			GetDetails(id);
		}
		private void GetDetails(int id)
		{
			Author = dataHelper.GetAllData().Where(x=>x.id==id).FirstOrDefault();
		}
	}
}
