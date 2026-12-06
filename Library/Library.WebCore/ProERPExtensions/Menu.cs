namespace Library.WebCore.ProERPExtensions {
    using System.Linq;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using System.Web;

    /// <summary>
    /// 
    /// </summary>
    public static class Menu {
        /// <summary>
        /// 
        /// </summary>
        static List<Module> _modules;
        /// <summary>
        /// 
        /// </summary>
        static bool isLoaded = false;

        /// <summary>
        /// 
        /// </summary>
        public static void Load() {
            if( !isLoaded ) {
                _modules = new List<Module>();

                try {
                    XElement mds = XElement.Load(HttpContext.Current.Server.MapPath("/module.xml"));

                    var mdl1 = from xele in mds.Elements("module")
                               select new Module {
                                   Deep = ( int )xele.Attribute("deep"),
                                   Text = ( string )xele.Attribute("text"),
                                   Display = ( bool )xele.Attribute("display"),
                                   Link = ( string )xele.Attribute("link"),
                                   Name = ( string )xele.Attribute("name"),
                                   IsModule = ( bool )xele.Attribute("module"),
                               };
                    _modules.AddRange(mdl1);

                    var mdl2 = from xele in mds.Elements("module").Elements("module")
                               select new Module {
                                   Deep = ( int )xele.Attribute("deep"),
                                   Text = ( string )xele.Attribute("text"),
                                   Display = ( bool )xele.Attribute("display"),
                                   Link = ( string )xele.Attribute("link"),
                                   Name = ( string )xele.Attribute("name"),
                                   IsModule = ( bool )xele.Attribute("module"),
                               };
                    _modules.AddRange(mdl2);
                } catch {
                    throw;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intDeep"></param>
        /// <returns></returns>
        public static IEnumerable<Module> GetMenuByDeep(int intDeep) {
            return GetMenuByDeep(intDeep, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intDeep"></param>
        /// <param name="bolIsDisplay"></param>
        /// <returns></returns>
        public static IEnumerable<Module> GetMenuByDeep(int intDeep, bool bolIsDisplay) {
            if( bolIsDisplay )
                return _modules.Where(m => m.Deep == intDeep && m.Display);
            return _modules.Where(m => m.Deep == intDeep);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static Module GetModuleByName(string name) {
            return _modules.Where(m => m.Name == name).FirstOrDefault();
        }
    }
}