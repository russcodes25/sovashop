using System.Web.Mvc;

namespace sovashop.Controllers
{
    public class ProductController : Controller
    {
        public ActionResult Detail(int id)
        {
            // You can pass product data to the view here
            return View();
        }
    }
}