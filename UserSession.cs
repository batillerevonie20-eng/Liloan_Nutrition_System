using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liloan_Nutrition_System
{
    public static class UserSession
    {
        public static string UserID { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; } 
        public static string Role { get; set; }
        public static string Barangay { get; set; }
 

        public static void ClearSession()
        {
            UserID = null;
            Username = null;
            FullName = null; 
            Role = null;
            Barangay = null;
        }
    }
}
