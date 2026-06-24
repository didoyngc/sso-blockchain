using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Constants
{
    public class Methods
    {
        public static string GetIntroPage(int roleTypeId)
        {
            if (roleTypeId == 1) return "/UserAuthorization/Index";
            if (roleTypeId == 2) return "/MeetingManagers/Index";
            if (roleTypeId == 3) return "/MeetingUser/MemberMeetings";
            if (roleTypeId == 4) return "/Reporter/Index";
            return "";
        }
        public static string GetMeetingStatus(int status)
        {
            if (status == 0) return "Hazırlanıyor";
            if (status == 1) return "Hazır";
            if (status == 2) return "Başladı";
            if (status == 3) return "Bitti";
            if (status == 4) return "İmzaya gönderildi";
            if (status == 5) return "İmza süreci bitti";
            return "";
        }
        public static string GetMeetingStatusColor(int status)
        {
            if (status == 0) return "black";
            else if (status == 1 ) return "#yellow";
            else if (status == 2 || status == 5) return "#0286c1";
            else if (status == 3) return "green";
            else if (status == 4) return "#e46a76";
            return "black";
        }
    }
}
