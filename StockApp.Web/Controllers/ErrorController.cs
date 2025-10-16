using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace StockApp.Web.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index(int? statusCode = null)
        {
            var feature = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var exception = feature?.Error;

            ViewBag.StatusCode = statusCode ?? 500;
            ViewBag.ErrorMessage = exception?.Message ?? "Beklenmeyen bir hata oluştu.";

            
            return View("Error");
        }
    }
}