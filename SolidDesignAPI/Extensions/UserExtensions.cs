using SolidDesignAPI.Models;

namespace SolidDesignAPI.Extensions
{
    public static class UserExtensions
    {
        public static bool IsValid(this User user)
        {
            return !string.IsNullOrWhiteSpace(user.Name)
                   && !string.IsNullOrWhiteSpace(user.Email)
                   && user.Email.Contains("@");
        }
        
        //public static string GetUpperName(this User user)
        //{
        //    return user.Name.ToUpper();
        //}

        
        //public static bool IsGmail(this User user)
        //{
        //    return user.Email.EndsWith("@gmail.com");
        //}
    }
}