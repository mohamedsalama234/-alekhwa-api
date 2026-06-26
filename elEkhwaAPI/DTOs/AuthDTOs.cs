namespace elEkhwaAPI.DTOs
{
    // البيانات اللي بنستقبلها عند إنشاء حساب جديد
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // البيانات اللي بنستقبلها عند تسجيل الدخول
    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // الشكل اللي بنرجعه للمستخدم بعد أي عملية auth
    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
