using BookSwap.Data;

namespace BookSwap.Infrastructure
{
    public static class UserExtensions
    {
        public static string GetDisplayName(this ApplicationUser user)
        {
            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            if (!string.IsNullOrEmpty(fullName))
            {
                return fullName;
            }

            var email = user.Email ?? user.UserName ?? "Unknown";
            var atIndex = email.IndexOf('@');
            return atIndex > 0 ? email[..atIndex] : email;
        }
    }
}