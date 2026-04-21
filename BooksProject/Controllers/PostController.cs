using System.Security.Claims;
using BooksProject.Code;
using BooksProject.Core;
using BooksProject.CoreView;
using BooksProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BooksProject.Controllers
{
	[Authorize]
	public class PostController : Controller
    {
		private readonly IDataHelper<AuthorPost> DataPost;
        private readonly IDataHelper<Category> CategoryHelper;

		private readonly IDataHelper<Author> AuthorHelper;
		private readonly FilesHelper Files;
		private readonly IWebHostEnvironment webHost;
        private readonly IAuthorizationService authorizationService;
        private readonly Task<AuthorizationResult> result;
        private int Paganiton;
        private string userId;
		public PostController(
            IDataHelper<AuthorPost> DataPost
            , IWebHostEnvironment webHost
            ,
            IAuthorizationService authorizationService,
			IDataHelper<Author> AuthorHelper, IDataHelper<Category> CategoryHelper)
		{
			this.DataPost = DataPost;
			this.webHost = webHost;
            this.authorizationService = authorizationService;
            this.AuthorHelper = AuthorHelper;
            this.CategoryHelper = CategoryHelper;
           
            Files = new FilesHelper(this.webHost);
         
           
			this.Paganiton = 5;
		}
		// GET: PostController
		public ActionResult Index(int? id)
		{
			var result = authorizationService.AuthorizeAsync(User, "Admin");
			userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			//Admin
			if (result.Result.Succeeded)
            {


				if (id == null || id == 0)
				{
					return View(DataPost.GetAllData().Take(Paganiton));

				}
				else
				{
					var Data = DataPost.GetAllData().Where(x => x.id > id).Take(Paganiton);
					return View(Data);
				}

			}
            else
            {
				if (id == null || id == 0)
				{
					return View(DataPost.GetDataById(userId).Take(Paganiton));

				}
				else
				{
					var Data = DataPost.GetAllData().Where(x => x.id > id).Take(Paganiton);
					return View(Data);
				}

			}





		}

		public ActionResult Search(string SearchItem)
		{
			var result = authorizationService.AuthorizeAsync(User, "Admin");
			userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (result.Result.Succeeded)
            {
				if (SearchItem != null)
				{
					return View("Index", DataPost.SearchByItem(SearchItem));
				}
				else
				{
					return View("Index", DataPost.GetAllData());
				}
			}
            else
            {
                if(SearchItem==null)
                {
                    return View("Index", DataPost.GetDataById(userId));
                }
                else
                {
                    return View("Index", DataPost.SearchByItem(SearchItem).Where(x => x.UserId == userId));
                }
            }
			
		}
		// GET: PostController/Details/5
		public ActionResult Details(int id)
        {
            return View(DataPost.Find(id));
        }

        // GET: PostController/Create
        public ActionResult Create()
        {
            ViewBag.Categories = new SelectList(CategoryHelper.GetAllData().Select(x => x.Name));
			return View();
        }

        // POST: PostController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PostView collection)
        {
            try
            {
			var	userId1 = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var post = new AuthorPost
                {
                    AddedDate = DateTime.Now,
                    Author = collection.Author,
                    AuthorId = AuthorHelper.GetAllData().Where(x => x.UserId == userId1).Select(x => x.id).First(),
                    category = collection.category,
                    CategoryId = CategoryHelper.GetAllData().Where(x => x.Name == collection.PostCategory).Select(x => x.id).First(),
                    PostCategory = collection.PostCategory,
                    PostDescription = collection.PostDescription,
                    PostImgUrl = Files.UploadFile(collection.PostImgUrl, "Images"),
                    PostTitle = collection.PostTitle,
                    FullName = AuthorHelper.GetAllData().Where(x => x.UserId == userId1).Select(x => x.FullName).First(),
                    UserId = userId1,
                    UserName = AuthorHelper.GetAllData().Where(x => x.UserId == userId1).Select(x => x.UserName).First()

				};
                DataPost.AddItem(post);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PostController/Edit/5
        public ActionResult Edit(int id)
		{
			ViewBag.Categories = new SelectList(CategoryHelper.GetAllData().Select(x => x.Name));
			var authorpost = DataPost.Find(id);
            PostView postview = new PostView
            {

                AddedDate = DateTime.Now,
                Author = authorpost.Author,
                AuthorId = authorpost.AuthorId,
                category = authorpost.category,
                CategoryId = authorpost.CategoryId,
                PostCategory = authorpost.PostCategory,
                PostDescription = authorpost.PostDescription,
                PostTitle = authorpost.PostTitle,
                FullName = authorpost.FullName,
                UserId = authorpost.UserId,
                UserName = authorpost.UserName,
                id = authorpost.id

            };
            return View(postview);
        }

        // POST: PostController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PostView collection)
        {
            try
            {
				var userId1 = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
				/*var existingPost = DataPost.Find(id);
				string imgName = existingPost.PostImgUrl;
				if (collection.PostImgUrl != null)
				{
					imgName = Files.UploadFile(collection.PostImgUrl, "Images");
				}*/
				var post = new AuthorPost
                {
             
                    Author = collection.Author,
                    AuthorId = AuthorHelper.GetAllData().Where(x => x.UserId == userId1).Select(x => x.id).First(),
                    category = collection.category,
                    CategoryId = CategoryHelper.GetAllData().Where(x => x.Name == collection.PostCategory).Select(x => x.id).First(),
                    PostCategory = collection.PostCategory,
                    PostDescription = collection.PostDescription,
                    PostImgUrl = Files.UploadFile(collection.PostImgUrl,"Images"),
                    PostTitle = collection.PostTitle,
                    FullName = AuthorHelper.GetAllData().Where(x => x.UserId == userId1).Select(x => x.FullName).First(),
                    UserId = userId1,
                    UserName = AuthorHelper.GetAllData().Where(x => x.UserId == userId1).Select(x => x.UserName).First()
                    ,
                    id = id
                };
                DataPost.EditItem(id,post);
				return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PostController/Delete/5
        public ActionResult Delete(int id)
        {
			var authorpost = DataPost.Find(id);
			PostView postview = new PostView
			{

				AddedDate = DateTime.Now,
				Author = authorpost.Author,
				AuthorId = authorpost.AuthorId,
				category = authorpost.category,
				CategoryId = authorpost.CategoryId,
				PostCategory = authorpost.PostCategory,
				PostDescription = authorpost.PostDescription,
				PostTitle = authorpost.PostTitle,
				FullName = authorpost.FullName,
				UserId = authorpost.UserId,
				UserName = authorpost.UserName,
				id = authorpost.id

			};
			return View(postview);
		}

        // POST: PostController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, AuthorPost collection)
        {
			try
			{
				DataPost.DeleteItem(id);
				string filepath = "~/images/" + collection.PostImgUrl;
				if (System.IO.File.Exists(filepath))
				{
					System.IO.File.Delete(filepath);

				}

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				return Content(ex.Message);
			}
		}
    }
}
