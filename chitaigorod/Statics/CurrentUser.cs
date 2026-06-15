using System;

namespace chitaigorod.Statics
{
    public static class CurrentUser
    {
        public static int Id { get; private set; }
        public static string UserName { get; private set; }
        public static string UserRole { get; private set; }
        public static bool IsLoggedIn { get; private set; }

        public static bool IsAdmin => UserRole == "Admin";
        public static bool IsManager => UserRole == "Manager";
        public static bool IsClient => UserRole == "Client";
        public static bool IsGuest => !IsLoggedIn;

        public static void Login(int id, string userName, string userRole)
        {
            Id = id;
            UserName = userName;
            UserRole = userRole;
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            Id = 0;
            UserName = string.Empty;
            UserRole = string.Empty;
            IsLoggedIn = false;
        }
    }
}