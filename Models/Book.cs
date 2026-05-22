using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tuần_5_EntityFramework.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [StringLength(200, ErrorMessage = "Tên sách tối đa 200 ký tự")]
        [Display(Name = "Tên sách")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [StringLength(100, ErrorMessage = "Tên tác giả tối đa 100 ký tự")]
        [Display(Name = "Tác giả")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá bán không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0")]
        [Display(Name = "Giá bán (VNĐ)")]
        public decimal Price { get; set; }

        [Display(Name = "Giá gốc (VNĐ)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá gốc phải lớn hơn 0")]
        public decimal? OriginalPrice { get; set; }

        [Display(Name = "Mô tả")]
        [StringLength(2000)]
        public string? Description { get; set; }

        [Display(Name = "Ảnh bìa")]
        public string? ImagePath { get; set; }

        [Display(Name = "Số lượng")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải >= 0")]
        public int Quantity { get; set; }

        [Display(Name = "Thể loại")]
        [StringLength(100)]
        public string? Genre { get; set; }

        [Display(Name = "Thời gian giao hàng")]
        [StringLength(100)]
        public string? DeliveryTime { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chủ đề")]
        [Display(Name = "Chủ đề")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        [NotMapped]
        [Display(Name = "File ảnh")]
        public IFormFile? ImageFile { get; set; }

        // Tính % giảm giá
        [NotMapped]
        public int DiscountPercent
        {
            get
            {
                if (OriginalPrice.HasValue && OriginalPrice.Value > 0 && Price < OriginalPrice.Value)
                    return (int)Math.Round((1 - Price / OriginalPrice.Value) * 100);
                return 0;
            }
        }
    }
}
