using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MVC1.Models;

namespace MVC1.Controllers
{
    public class ProductController : Controller
    {
        /*    [HttpGet] *///by default get
                          //public string index()
                          //{
                          //   // return "Hello";
                          //    return "<h1>Hello</h1>";
                          //}
                          //public ContentResult Index()
                          //        {
                          //ContentResult result = new ContentResult()
                          //{
                          //    Content = "<h1>Hello</h1>",
                          //    ContentType = "text/html",
                          //    StatusCode = 200
                          //};
                          //    return Content("<h1>Hello</h1>", "text/html");
                          //}
                          //[NonAction]
                          //public int Help()
                          //{
                          //    return 200;
                          //}
                           
        //public ViewResult Index()
        //{
        //    return View();
        //}

        //public JsonResult GetProducts()
        //{
        //    List<Product> products = new List<Product>()
        //    {
        //        new Product{ Id = 1, Name = "Laptop" },
        //         new Product { Id = 2, Name = "Iphone" }
        //    };
        //    return Json(products);
        //}
        //public BadRequestResult GetProductById(int Id)
        //{

        //        return BadRequest();
        //}

        //public ActionResult GetProductById(int Id)
        //{
        //    if(Id<0)
        //    return BadRequest();
        //    else if(Id==0)
        //        return RedirectToAction(nameof(Index));
        //    else if (Id>100)
        //        return NotFound();
        //    else
        //        return Json (new Product() { Id = 1,Name="Laptop" });
        //}

        //public IActionResult RedirectToLink()
        //{
        //    return Redirect("https://routeeg.com/assignments/6b12a8a0e510b2ab73ed86d1");
        //}

        //public IActionResult DownloadFile()
        //{
        //    var file = System.IO.File.ReadAllBytes("path");
        //   return File(file,"Application/File type","fileName");

        //}
    }
}