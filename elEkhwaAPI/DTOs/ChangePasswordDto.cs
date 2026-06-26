using System.ComponentModel.DataAnnotations;

namespace elEkhwaAPI.DTOs
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "كلمة المرور الحالية مطلوبة")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة")]
        [MinLength(6, ErrorMessage = "كلمة المرور الجديدة لازم تكون 6 أحرف على الأقل")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
