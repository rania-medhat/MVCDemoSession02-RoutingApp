using System.Xml.Linq;
using DemoSession02MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoSession02MVC.Controllers
{
    public class MoviesController :Controller
    {
        public string Index()
        {
            return $"hello from index";
        }
        #region Example 01
        //Get BaseUrl/Movies/GetMovie?id=10&name=filename

        //[HttpGet]
        //public ContentResult GetMovie(int? id,string name)
        //{
        //    //ContentResult result=new ContentResult();
        //    //result.Content= $"Movie is {name} </br> with id {id}";
        //    //result.ContentType = "text/html";
        //    //result.StatusCode = 700;
        //    //return result;

        //    return Content($"Movie is {name} </br> with id {id}", "text/html");
        //}
        #endregion

        //return multible types from contentresult which inherits from iactionresult or actionresult class

        [HttpGet]
        public IActionResult GetMovie(int? id, string name)
        {
            //if id=0 => badrequest
            //if id<0 => not found
            //if id>=10 return data

            if (id == 0) return BadRequest();
            else if (id < 10) return NotFound();
            else return Content($"Movie is {name} </br> with id {id}", "text/html");
        }
        [HttpGet]
        public IActionResult TestRedirectAction()
        {
            //return Redirect("https://www.amazon.eg/s?k=amazon&language=ar_AE&adgrpid=148220656974&hvadid=672482619551&hvdev=c&hvlocphy=1005394&hvnetw=g&hvqmt=e&hvrand=8494329326741388260&hvtargid=kwd-10573980&hydadcr=1513_2304420&tag=txtgostddear-21&ref=pd_sl_7opjby8y4h_e");
            //same controller
            //return RedirectToAction("Index");
            //different controller
            //return RedirectToAction("GetMovie","Movies",new { id = 15, name = "test" });
            //return RedirectToAction(nameof(GetMovie), "Movies", new { id = 15, name = "test" });
            return RedirectToRoute("default",new { Controller = "Movies" ,Action="GetMovie",id=16,name="test"});
        }
        [HttpPost]
        public IActionResult TestModelBinding([FromRoute]int id ,[FromQuery] string name) {
            return Content($"hello {name} your id is {id}");
    }
        [HttpGet]
        //[HttpPost]
        public IActionResult AddMovie(/*[FromBody] Movie movie*/ int[] arr)
        {
            //if (movie is null) return BadRequest();
            /*else*/ return Content($"hello {/*movie.Title*/arr[0]} your id is {/*movie.Id*/arr[1]}");
        }
    }
}
