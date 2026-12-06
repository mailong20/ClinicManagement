namespace Library.WebCore
{
    using System;
    using System.Web;

    public class Common
    {
        /// <summary>
        /// Format datetime string
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string DateTimeRender(DateTime? date)
        {
            if (date.HasValue)
            {
                string rsl = "";
                var disparity = DateTime.Now - date.Value;
                if (disparity.Days > 0)
                    rsl = disparity.Days + " ngày ";
                if (disparity.Hours > 0)
                    rsl += disparity.Hours + " giờ ";
                if (disparity.Minutes > 0)
                    rsl += disparity.Minutes + " phút trước";

                if (string.IsNullOrEmpty(rsl))
                    rsl = "Vài giây trước";

                return rsl;
            } // if (date.HasValue)

            return "Unknown date";
        }

        /// <summary>
        /// 
        /// </summary>
        public static string CurrentUrl
        {
            get
            {
                string rsl = "";
                rsl = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host;
                if (HttpContext.Current.Request.Url.Port != 80)
                {
                    rsl += ":" + HttpContext.Current.Request.Url.Port;
                }
                rsl += HttpContext.Current.Request.Url.PathAndQuery;
                return rsl;
            }
        }
    }
}