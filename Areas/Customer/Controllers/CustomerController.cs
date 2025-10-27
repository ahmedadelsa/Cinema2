using Cinema.DataAccess;

namespace Cinema.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        
    }
}
