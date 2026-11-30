using System;

namespace NT106_GROUP10
{
    public static class UserSession
    {
        public static string UserId { get; set; }
        public static string Email { get; set; }
        public static string Username { get; set; }
        public static string DisplayName { get; set; }
        public static string Bio { get; set; }
        public static string Gender { get; set; }
        public static string AvatarUrl { get; set; }

        public static void Clear()
        {
            UserId = null;
            Email = null;
            Username = null;
            DisplayName = null;
            Bio = null;
            Gender = null;
            AvatarUrl = null;
        }
    }
}