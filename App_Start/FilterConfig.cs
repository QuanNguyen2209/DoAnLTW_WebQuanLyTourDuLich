using System.Web;
using System.Web.Mvc;

namespace DoAnLTW_WebQuanLyTourDuLich
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
