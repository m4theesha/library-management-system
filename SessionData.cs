using System;

namespace Library_Management_System__Final_project_
{
    internal static class SessionData
    {
        // This property can store any value you want to share across forms
        public static string Email { get; set; } = "";

        public static string connString { get; set; } = "Data Source=DESKTOP-DLRKAHT\\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;";

    }
}
