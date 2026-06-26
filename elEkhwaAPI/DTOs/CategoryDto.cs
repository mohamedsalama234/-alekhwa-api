using System.ComponentModel.DataAnnotations;

namespace elEkhwaAPI.DTOs
{
    // ده اللي بنرجعه للفرونت (للقراءة)
    public class CategoryResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProductsCount { get; set; }
    }

    // ده اللي بييجي من الفرونت (للإنشاء والتعديل)
    public class CategoryRequestDto
    {
        [Required(ErrorMessage = "اسم الفئة مطلوب")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "الاسم يجب أن يكون بين 2 و 100 حرف")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "الوصف لا يتجاوز 500 حرف")]
        public string? Description { get; set; }
    }

}
