using BooksProject.Data;
using BooksProject.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BooksProject.Pages
{
  
    public class AuthorsModel : PageModel
	{
		private readonly IDataHelper<BooksProject.Core.Author> DataHelper;
		private int Paganiton;
		public AuthorsModel(IDataHelper<BooksProject.Core.Author> DataHelper)
        {
            this.DataHelper = DataHelper;
            Paganiton = 6;
		}
        public List<BooksProject.Core.Author> AuthorsList  { get; set; }
        public void OnGet(string LoadeState , string search ,int? id)
        {
       
            if(LoadeState == null || LoadeState =="All")
            {
				GeatAllAuthors(id);
			}
            else if(LoadeState =="Search")
            {
				SearchByName(search);
			}
         

		}

        private void GeatAllAuthors(int?id)
        {
            if(id==null || id == 0)
            {
                AuthorsList = DataHelper.GetAllData();
			}
            else
            {
                AuthorsList = DataHelper.GetAllData().Where(x => x.id > id).Take(Paganiton).ToList();
			}
			
        }
        private void SearchByName(string Search)
        {
            AuthorsList = DataHelper.SearchByItem(Search);
        }
    }
}
