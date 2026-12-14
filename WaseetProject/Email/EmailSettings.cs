namespace WaseetProject.Email
{
    public static class EmailSettings
    {
        public static bool IsEnabled(IConfiguration config) => config.GetValue("Email:Enabled", false);

        public static bool PasswordResetAvailable(IConfiguration config, IWebHostEnvironment env)
            => env.IsDevelopment() || IsEnabled(config);
    }
}
