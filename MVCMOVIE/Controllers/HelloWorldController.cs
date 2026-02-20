using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;


namespace MVCMOVIE.Controllers;

public class HelloWorldController : Controller
{
    //
    //get : /HelloWorld/
    public string Index()
    {
        return "This is my default action...";
    }
    //
    //get: /helloWorld/Welcome/
    //requires using system.text.encoding.web;
    public string Welcome(string name, int ID = 1)
    

    {
        return HtmlEncoder.Default.Encode($"Hello {name}, ID: {ID}");
    }
}
