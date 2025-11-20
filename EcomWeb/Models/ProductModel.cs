using EcomWeb.Repository.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomWeb.Models
{
	public class ProductModel
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "Yêu cầu nhập Tên Sản Phẩm")]
		public string Name { get; set; }

		public string Slug { get; set; }

		[Required(ErrorMessage = "Yêu cầu nhập Mô Tả Sản Phẩm")]
		public string Description { get; set; }

		[Required(ErrorMessage = "Yêu cầu nhập Giá Sản Phẩm")]
		public decimal Price { get; set; }

        [Required(ErrorMessage = "Yêu cầu chọn 1 thương hiệu")]
        public int BrandId	{ get; set; }
        [Required(ErrorMessage = "Yêu cầu chọn 1 danh mục")]
        public int CategoryId { get; set; }

        public string Image { get; set; }

        public CategoryModel Category { get; set; }
		public BrandModel Brand { get; set; }
		

		[NotMapped]
		[FileExtension]
		public IFormFile? ImageUpload {  get; set; }
	}
}
