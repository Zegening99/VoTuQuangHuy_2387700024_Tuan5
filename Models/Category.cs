using System.ComponentModel.DataAnnotations;

namespace Tuần_5_EntityFramework.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên chủ đề không được để trống")]
        [StringLength(100, ErrorMessage = "Tên chủ đề tối đa 100 ký tự")]
        [Display(Name = "Tên chủ đề")]
        public string CategoryName { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new List<Book>();
    }
}
