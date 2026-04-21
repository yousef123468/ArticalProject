using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BooksProject.Core
{
	public class AuthorPost
	{

		[Display(Name = "المعرف")]
		public int id { get; set; }
		[Required]
		[Display(Name = "معرف المستخدم")]
		public string UserId { get; set; }
		[Required]
		[Display(Name = "اسم المستخدم")]
		public string UserName { get; set; }
		[Required]
		[Display(Name = "اسم الناشر")]
		public string FullName { get; set; }

		[Display(Name = "صورة المنشور")]
		[DataType(DataType.Upload)]
		public string? PostImgUrl { get; set; }
		[Required(ErrorMessage = "هذا الحقل مطلوب")]
		[Display(Name = "العنوان")]
		public string PostTitle { get; set; }
		[Required(ErrorMessage = "هذا الحقل مطلوب")]
		[Display(Name = "الوصف")]
		public string PostDescription { get; set; }
		[Required]
		[DataType(DataType.Text)]
		public string PostCategory { get; set; }
        public DateTime AddedDate { get; set; }
		//Navgation Area
		public int AuthorId { get; set; }
		
		public Author Author { get; set; }
		
		public int CategoryId { get; set; }
		public Category category { get; set; }

	}

}
