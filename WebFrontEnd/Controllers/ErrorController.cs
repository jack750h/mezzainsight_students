using Microsoft.Reporting.Map.WebForms.BingMaps;
using System.Web.Mvc;

public class ErrorController : Controller
{
    public ActionResult General()
    {
        return View();
    }

    public ActionResult NotFound()
    {
        Response.StatusCode = 404;
        return View();
    }

    public ActionResult ServerError()
    {
        Response.StatusCode = 500;
        return View();
    }
}