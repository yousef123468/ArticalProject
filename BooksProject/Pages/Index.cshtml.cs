using Azure;
using BooksProject.Core;
using BooksProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BooksProject.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IDataHelper<BooksProject.Core.Category> _CategoryHelper;
        private readonly IDataHelper<BooksProject.Core.AuthorPost> PostHelper;
        private readonly IDataHelper<BooksProject.Core.Author> AuthorHelper;
        private readonly int NoOfPost;
        public List<Core.Category> _Categories { get; set; }
        public List<Core.AuthorPost> Posts { get; set; }
        public List<Core.Author> authors { get; set; }
		public int CurrentPage { get; set; }
		public int TotalPages { get; set; }
		public IndexModel(IDataHelper<BooksProject.Core.Category> CategoryHelper, IDataHelper<Core.AuthorPost> PostHelper
			, IDataHelper<BooksProject.Core.Author> AuthorHelper)
        {
            _CategoryHelper = CategoryHelper;
		this.PostHelper = PostHelper;
			this.AuthorHelper = AuthorHelper;
        }
        public void OnGet(string LoadeState,string CategoryName,string search, int page = 1)
        {
			CurrentPage = page;
			int pageSize = 5;
			var query = PostHelper.GetAllData().AsQueryable();
			GetAllCategory();
			GetAllAuthors();

			if (LoadeState == null || LoadeState =="All")
            {
				GetAllPosts();
			}
            else if(LoadeState == "GetByCategory")
            {
                GetByCategory(CategoryName);

			} else if(LoadeState == "Search")
            {
                SearchDAta(search);

			}

			int totalCount = query.Count();
			TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

			Posts = query
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToList();
		}
        private void GetAllCategory()
        {
			_Categories = _CategoryHelper.GetAllData();

		}
        private void GetAllPosts()
        {
            Posts = PostHelper.GetAllData().Take(5).ToList();
        }
		private void GetByCategory(string CategoryName)
		{
			Posts = PostHelper.GetAllData().Where(x=>x.PostCategory == CategoryName).Take(5).ToList();
		}
		private void SearchDAta(string Search)
		{
            Posts = PostHelper.SearchByItem(Search);
		}

		private void GetAllAuthors()
		{
			authors = AuthorHelper.GetAllData();
		}
	}
}
