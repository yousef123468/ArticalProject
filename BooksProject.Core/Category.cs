using System.ComponentModel.DataAnnotations;

namespace BooksProject.Core
{
	public class Category
	{
		[Required]
		[Display(Name ="المعرف")]
		public int id { get; set; }
		[Required(ErrorMessage ="هذا الحقل مطلوب")]
		[Display(Name = "اسم المنتج")]
		[MaxLength (25,ErrorMessage =("الحد الأقصى 25 حرف"))]
		[MinLength (2 ,ErrorMessage =("الحد الأدنى حرفان"))]
		[DataType(DataType.Text)]
		public string Name { get; set; }

		//Navagation
		public virtual List<AuthorPost> authorPosts { get; set; }
	}
}
