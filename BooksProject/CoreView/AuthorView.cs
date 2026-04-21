using System.ComponentModel.DataAnnotations;

namespace BooksProject.CoreView
{
    public class AuthorView
    {
		[Required]
		[Display(Name = "المعرف")]
		public int id { get; set; }
		[Required]
		[Display(Name = "معرف المستخدم")]
		public string UserId { get; set; }

		[Display(Name = "اسم المستخدم")]
		public string UserName { get; set; }
		[Required]
		[Display(Name = "اسم الناشر")]
		public string FullName { get; set; }
		[MaxLength(60)]
		[Display(Name = "السيرة الذاتيه")]
		public string? bio { get; set; }
		[Display(Name = "صورة الحساب")]
		public IFormFile? ProfileImageUrl { get; set; }
		public string? FaceBookUrl { get; set; }
		public int? InstagramUrl { get; set; }

	}
}
