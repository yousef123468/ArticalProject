using BooksProject.Core;
using BooksProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BooksProject.Controllers
{
	[Authorize("Admin")]
	public class CategoryController : Controller
    {
        private readonly IDataHelper<Category> data;
        private  int PageNext;
       
        public CategoryController(IDataHelper<Category> data )
        {
            this.data = data;
           this.PageNext = 5;
        }

        public ActionResult Index(int?id)
        {
            if(id == null||id ==0)
            {
				return View(data.GetAllData().Take(PageNext));
			}
            else
            {
                var Data = data.GetAllData().Where(x => x.id > id).Take(PageNext);
                return View(Data);
            }
            
        }


		public ActionResult Search(string SearchItem)
		{
			if(SearchItem != null)
            {
                return View("Index",data.SearchByItem(SearchItem));
            }
            else
            {
                return View("Index",data.GetAllData())    ; 
            }
		}

		// GET: CategoryController/Create
		public ActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category collection)
        {
            try
            {
                var result = data.AddItem(collection);

                if(result == 1 )
                {
					return RedirectToAction(nameof(Index));
				}
                else
                {
					return View();
				}
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoryController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Category collection)
        {
            try
            {
                var result = data.EditItem(id,collection);
                if (result == 1)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View();
                }

              
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoryController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Category collection)
        {
           
            try
			{
				var result = data.DeleteItem(id);
				if (result == 1)
				{

					return RedirectToAction(nameof(Index));
				}
                else
                {
                    return View();
                }
            }
            catch
            {
                return View();
            }
        }
    }
}
