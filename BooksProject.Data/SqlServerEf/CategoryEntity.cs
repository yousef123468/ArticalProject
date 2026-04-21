using System;
using System.Collections.Generic;
using System.Text;
using BooksProject.Core;
using Microsoft.EntityFrameworkCore;

namespace BooksProject.Data.SqlServerEf
{
    public class CategoryEntity : IDataHelper<Category>
    {

        
        private readonly AppDbContext _context;


        public CategoryEntity( AppDbContext context)
        {

            _context = context;
            
        }
        public int AddItem(Category table)
        {
           if(_context.Database.CanConnect())
            {
                _context.Category.Add(table);
				_context.SaveChanges();
				return 1;
            }
           return 0;
        }

        public int DeleteItem(int id)
        {
            if (_context.Database.CanConnect())
            {
                var Delete = _context.Category.Find(id);
                if (Delete != null)
                {
                    _context.Category.Remove(Delete);
					_context.SaveChanges();
				}
                return 0;

            }
            return 0;
        }

        public int EditItem(int id, Category table)
        {
            if (_context.Database.CanConnect())
            {
				table.id = id;
				_context.Category.Update(table);
				_context.SaveChanges();
                return 1;
			}
			return 0;  
        }

        public Category? Find(int id)
        {
			return _context.Database.CanConnect()
	          ? _context.Category.Find(id)
	          : null;
		}

        public List<Category> GetAllData()
        {
            if( _context.Database.CanConnect())
            {
              return _context.Category.ToList();
            }
            return null;
        }

        public List<Category> GetAllWithInclude()
        {
            throw new NotImplementedException();
        }

        public List<Category> GetDataById(string id)
        {
            throw new NotImplementedException();
        }

        public List<Category> SearchByItem(string item)
        {
            if (_context.Database.CanConnect())
            {
               return _context.Category.Where(x => x.Name == item || x.id.ToString().Contains(item)).ToList();
                    
            }
            return null;
        }
    }
}
