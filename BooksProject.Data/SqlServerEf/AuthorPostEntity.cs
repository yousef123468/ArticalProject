using System;
using System.Collections.Generic;
using System.Text;
using BooksProject.Core;
using Microsoft.EntityFrameworkCore;

namespace BooksProject.Data.SqlServerEf
{
    public class AuthorPostEntity : IDataHelper<AuthorPost>
    {


        private readonly AppDbContext _context;


        public AuthorPostEntity(AppDbContext context)
        {

            _context = context;

        }
		public List<AuthorPost> GetAllWithInclude()
		{
			return _context.Authorpost
				.Include(x => x.Author)
				.Include(x => x.category)
				.ToList();
		}
		public int AddItem(AuthorPost table)
        {
            if (_context.Database.CanConnect())
            {
                _context.Authorpost.Add(table);
                _context.SaveChanges();
                return 1;
            }
            return 0;
        }

        public int DeleteItem(int id)
        {
            if (_context.Database.CanConnect())
            {
                var Delete = _context.Authorpost.Find(id);
                if (Delete != null)
                {
                    _context.Authorpost.Remove(Delete);
                    _context.SaveChanges();
                }
                return 0;

            }
            return 0;
        }

        public int EditItem(int id, AuthorPost table)
        {
            if (_context.Database.CanConnect())
            {
                table.id = id;
                _context.Authorpost.Update(table);
                _context.SaveChanges();
                return 1;
            }
            return 0;
        }

        public AuthorPost? Find(int id)
        {
            return _context.Database.CanConnect()
              ? _context.Authorpost.Find(id)
              : null;
        }

        public List<AuthorPost> GetAllData()
        {
            if (_context.Database.CanConnect())
            {
                return _context.Authorpost.ToList();
            }
            return null;
        }

        public List<AuthorPost> GetDataById(string Userid)
        {
			if (_context.Database.CanConnect())
			{
				return _context.Authorpost
		    .Where(x => x.UserId == Userid)
		    .ToList();
			}
			return null;
		}

        public List<AuthorPost> SearchByItem(string item)
        {
            if (_context.Database.CanConnect())
            {
				return _context.Authorpost
					.Include(x => x.Author)
					.Include(x => x.category)
					.Where(x =>
						x.Author.FullName.Contains(item) ||
						x.id.ToString().Contains(item) ||
						x.Author.UserId.Contains(item) ||
						x.Author.UserName.Contains(item) ||
						x.CategoryId.ToString().Contains(item) ||
						x.AuthorId.ToString().Contains(item) ||
						x.PostTitle.Contains(item)
					)
					.ToList();
			}
            return null;
        }
    }
}
