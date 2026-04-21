using System.Security.Claims;
using BooksProject.Core;
using BooksProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BooksProject.Pages.Admin
{
    [Authorize]
    public class IndexAdminModel : PageModel
    {
        private readonly IDataHelper<AuthorPost> DataHelper;
        private readonly IDataHelper<BooksProject.Core.Author> Data;
        private readonly IDataHelper<BooksProject.Core.Category> DataCategory;
        public IndexAdminModel(IDataHelper<AuthorPost> DataHelper, IDataHelper<Core.Author> data, IDataHelper<BooksProject.Core.Category> DataCategory)
        {
            this.DataHelper = DataHelper;
            Data = data;
            this.DataCategory = DataCategory;
        }
        public int PostCount { get; set; }
        public int CategoryCount { get; set; }
        public int UserCount { get; set; }
    
        public int DataTime { get; set; }
        public void OnGet()
        {
            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            PostCount = DataHelper.GetDataById(UserId).Count();
            UserCount = Data.GetAllData().Count();
            CategoryCount = DataCategory.GetAllData().Count();
        }
    }
}
