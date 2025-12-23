using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Globe_Her
{
    class CurrentUser
    {

        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static string Email { get; internal set; }
        public static string Phone { get; internal set; }
        public static string EmergencyContact { get; internal set; }
        public static DateTime? CreatedAt { get; internal set; }
    }
}
