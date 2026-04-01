using InventaPro.Models;

namespace InventaPro.BLL
{
    public static class SessionManager
    {
        public static User CurrentUser { get; set; }
        
        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static bool IsAdmin
        {
            get 
            { 
                return IsLoggedIn && 
                       (CurrentUser.Username.ToLower() == "admin" || 
                        CurrentUser.UserID == 1);
            }
        }

        public static void Login(User user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool HasPermission(string permissionCode)
        {
            if (!IsLoggedIn)
                return false;
            
            // المستخدم admin لديه صلاحيات كاملة
            if (IsAdmin)
                return true;
            
            UserBLL userBLL = new UserBLL();
            return userBLL.CheckUserPermission(CurrentUser.UserID, permissionCode);
        }
    }
}
