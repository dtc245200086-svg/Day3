using System.ComponentModel.DataAnnotations;

namespace Day3.Models
{
    public class Product
    {
        // entity model with validation attributes
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên không được dài quá 100 ký tự")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả không được dài quá 500 ký tự")]
        public string? Description { get; set; }
    }
}
