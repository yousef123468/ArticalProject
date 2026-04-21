using System;
using System.Collections.Generic;
using System.Text;
using BooksProject.Core;
using Microsoft.EntityFrameworkCore;

namespace BooksProject.Data.SqlServerEf
{
    public class AuthorEntity : IDataHelper<Author>
    {

        
        private readonly AppDbContext _context;


        public AuthorEntity( AppDbContext context)
        {

            _context = context;
            
        }
        public int AddItem(Author table)
        {
           if(_context.Database.CanConnect())
            {
                _context.Author.Add(table);
				_context.SaveChanges();
				return 1;
            }
           return 0;
        }

        public int DeleteItem(int id)
        {
            if (_context.Database.CanConnect())
            {
                var Delete = _context.Author.Find(id);
                if (Delete != null)
                {
                    _context.Author.Remove(Delete);
					_context.SaveChanges();
				}
                return 0;

            }
            return 0;
        }

        public int EditItem(int id, Author table)
        {
            if (_context.Database.CanConnect())
            {
				table.id = id;
				_context.Author.Update(table);
				_context.SaveChanges();
                return 1;
			}
			return 0;  
        }

        public Author? Find(int id)
        {
			return _context.Database.CanConnect()
	          ? _context.Author.Find(id)
	          : null;
		}

        public List<Author> GetAllData()
        {
            if( _context.Database.CanConnect())
            {
              return _context.Author.ToList();
            }
            return null;
        }

        public List<Author> GetAllWithInclude()
        {
            throw new NotImplementedException();
        }

        public List<Author> GetDataById(string id)
        {
            throw new NotImplementedException();
        }

        public List<Author> SearchByItem(string item)
        {
            if (_context.Database.CanConnect())
            {
               return _context.Author.Where(x => x.FullName == item 
               || x.id.ToString().Contains(item)
               || x.bio.Contains(item)
               || x.FaceBookUrl.Contains(item)).ToList();
            }
            return null;
        }
    }
}
