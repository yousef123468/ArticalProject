using BooksProject.Code;
using BooksProject.Core;
using BooksProject.CoreView;
using BooksProject.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Authorization;
namespace BooksProject.Controllers
{
	[Authorize]
	public class AuthorController : Controller
    {
        private readonly IDataHelper<Author> DataAuthor;
        private readonly FilesHelper Files;
        private readonly IWebHostEnvironment webHost;
        private int Paganiton;
        private readonly IAuthorizationService authorizationService;
        public AuthorController(IDataHelper<Author> DataAuthor, IWebHostEnvironment webHost, IAuthorizationService authorizationService)
        {
            this.DataAuthor = DataAuthor;
            this.webHost = webHost;
			Files = new FilesHelper(this.webHost);
            this.Paganiton = 5;
            this.authorizationService = authorizationService;   
		}
		[Authorize("Admin")]
		public ActionResult Index(int? id)
        {
            if(id == null || id == 0)
            {
				return View(DataAuthor.GetAllData().Take(Paganiton));

			}
            else
            {
                var Data = DataAuthor.GetAllData().Where(x=>x.id > id).Take(Paganiton);
                return View(Data);
            }
           
        }

		[Authorize("Admin")]
		public ActionResult Search(string SearchItem)
		{
			if (SearchItem != null)
			{
				return View("Index",DataAuthor.SearchByItem(SearchItem));
			}
			else
			{
				return View("Index",DataAuthor.GetAllData());
			}
		}

		// GET: AuthorController/Edit/5
		[Authorize]
		public ActionResult Edit(int id)
        {
            var Auth = DataAuthor.Find(id);
            AuthorView authorview = new AuthorView
            {
                id = Auth.id,
                FullName = Auth.FullName,
                UserName = Auth.UserName,
                UserId = Auth.UserId,
                bio = Auth.bio,
                FaceBookUrl = Auth.FaceBookUrl,
                InstagramUrl = Auth.InstagramUrl
            };
            return View(authorview);
        }

        // POST: AuthorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
		[Authorize]
		public ActionResult Edit(int id, AuthorView collection)
        {
          /*  var existAuhor = DataAuthor.Find(id);
			string imgname = existAuhor.find

			if (collection.ProfileImageUrl != null)
			{
				imgname = Files.UploadFile(collection.ProfileImageUrl, "Images");
			}*/
			try
            {
                var result = authorizationService.AuthorizeAsync(User, "Admin");
                var author = new Author
                {
                    id = collection.id,
                    FullName = collection.FullName,
                    UserName = collection.UserName,
                    UserId = collection.UserId,
                    bio = collection.bio,
                    FaceBookUrl = collection.FaceBookUrl,
                    InstagramUrl = collection.InstagramUrl,
                    ProfileImageUrl = Files.UploadFile(collection.ProfileImageUrl,"Images")

                };
                DataAuthor.EditItem(id, author);
                if(result.Result.Succeeded)
                {
					return RedirectToAction(nameof(Index));
				}
                else
                {
                    return Redirect("/Index");
                }
                    
                        
			
            }
            catch
            {
                return View();
            }
        }

		// GET: AuthorController/Delete/5
		[Authorize]
		public ActionResult Delete(int id)
        {
			var Auth = DataAuthor.Find(id);
		
			return View(Auth);
		}

        // POST: AuthorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
		[Authorize]
		public ActionResult Delete(int id, Author collection)
        {
            try
            {
              DataAuthor.DeleteItem(id);
                string filepath = "~/images/" + collection.ProfileImageUrl;
                if(System.IO.File.Exists(filepath))
                {
					System.IO.File.Delete(filepath);
                  
				}
			
				return RedirectToAction(nameof(Index));
            }
            catch(Exception ex) 
            {
                return Content(ex.Message);
            }
        }
    }
}
