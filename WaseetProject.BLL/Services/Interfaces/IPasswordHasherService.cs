namespace WaseetProject.BLL.Services.Interfaces
{
    // تشفير/فحص كلمة المرور
    // التنفيذ في الـ PL عشان يستخدم PasswordHasher بتاع Identity
    public interface IPasswordHasherService
    {
        string Hash(string password);
        bool Verify(string passwordHash, string password);
    }
}
