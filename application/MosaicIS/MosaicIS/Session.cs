using System;

namespace MosaicIS
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static DateTime LoginTime { get; set; }

        static Session()
        {
            LoginTime = DateTime.Now;
        }
    }
}