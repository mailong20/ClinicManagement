namespace Library.WebCore.MVCExtensions {
    using System;
    using System.Text.RegularExpressions;
    using System.Web;

    /// <summary>
    /// Author          : Byrs (datnguyen0705@gmail.com)
    /// Date created    : Apr 18, 2013
    /// Description     : 
    /// </summary>
    public class ViewRender {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string SubString(string input, int length) {
            if( string.IsNullOrEmpty(input) )
                return string.Empty;
            input = HttpUtility.HtmlDecode(input);
            Regex regex = new Regex(@"</?\w+((\s+\w+(\s*=\s*(?:"".*?""|'.*?'|[^'"">\s]+))?)+\s*|\s*)/?>", RegexOptions.Singleline);
            input = regex.Replace(input, " ");
            if( input.Length > length )
                return input.Substring(0, length) + " ...";
            return input;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string DatetimeRender(DateTime? date) {
            if( date.HasValue ) {
                if( date.Value.Date == DateTime.Now.Date )
                    return "Hôm nay - " + date.Value.ToString("HH:mm");
                else
                    return date.Value.ToString("dd/MM/yy HH:mm");
            }
            return "Unknown";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string DateRender(DateTime? date) {
            if( date.HasValue ) {
                if( date.Value.Date == DateTime.Now.Date )
                    return "Hôm nay ";
                else
                    return date.Value.ToString("dd/MM/yy HH:mm");
            }
            return "Unknown";
        }

        /// <summary>
        /// 
        /// </summary>
        public static string NOT_FOUND_URL {
            get {
                return "/error/err_not_found?refer=" + HttpUtility.UrlEncode(Library.WebCore.Common.CurrentUrl);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static string NOT_PERMISSION_URL {
            get {
                return "/error/err_permission?refer=" + HttpUtility.UrlEncode(Library.WebCore.Common.CurrentUrl);
            }
        }
    }
}