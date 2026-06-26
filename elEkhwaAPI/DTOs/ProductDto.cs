using System.ComponentModel.DataAnnotations;

namespace elEkhwaAPI.DTOs
{
    // ده اللي بنرجعه للفرونت (للقراءة)
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? Price { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; }

        // بيانات الفئة المرتبطة بالمنتج
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // ده اللي بييجي من الفرونت (للإنشاء والتعديل)
    public class ProductRequestDto
    {
        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "الاسم يجب أن يكون بين 2 و 200 حرف")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "الوصف لا يتجاوز 1000 حرف")]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "السعر يجب أن يكون رقماً موجباً")]
        public decimal? Price { get; set; }

        public bool IsAvailable { get; set; } = true;

        [Required(ErrorMessage = "الفئة مطلوبة")]
        public int CategoryId { get; set; }
    }
}
