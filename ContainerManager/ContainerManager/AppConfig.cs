namespace ContainerManager
{
    /// <summary>
    /// Thông tin kết nối tới Supabase (dán vào đây sau khi bạn tạo project trên supabase.com).
    /// Xem hướng dẫn lấy 2 giá trị này trong README.md, mục "Thiết lập Supabase".
    /// </summary>
    public static class AppConfig
    {
        // Ví dụ: "https://abcdxyzcompany.supabase.co"
        public const string SupabaseUrl = "https://hbqjhwtmkmmoeiciuayp.supabase.co";

        // Project Settings -> API -> anon public key
        public const string SupabaseAnonKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImhicWpod3Rta21tb2VpY2l1YXlwIiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODI5Njg1MjcsImV4cCI6MjA5ODU0NDUyN30.gEl1LmuvCm4rveb-ZIJtkS-gzSkYVpATWrj5FH8PU2c";

        // Tên bảng dữ liệu trong Supabase (đã tạo sẵn theo script trong README.md)
        public const string TableName = "container_records";
    }
}
