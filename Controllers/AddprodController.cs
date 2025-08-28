using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Productcrud.Models;

namespace Productcrud.Controllers
{
    public class AddprodController : Controller
    {
        // GET: Addprod
        public ActionResult Addprod()
        {
            return View();
        }
        [HttpPost]

        public ActionResult Addprod(ProductModel obj)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    ProdRepository s = new ProdRepository();
                    s.AddProd(obj);
                    return RedirectToAction("GetAllProdDetails");
                    
                }
            }
            catch(Exception ex)
            {
                ViewBag.Msg = ex.Message;
                return View();
            }
            return View();
        }
        public ActionResult GetAllProdDetails()
        {
            ProdRepository obj = new ProdRepository();
            ModelState.Clear();
            return View(obj.GetProducts());
        }
        public ActionResult UpdateProdDetails(int id)
           {
                 ProdRepository obj = new ProdRepository();
                return View(obj.GetProducts().Find(Prod => Prod.ProdId == id));
            }
            
        
        [HttpPost]
        
        public ActionResult UpdateProdDetails(ProductModel obj)
        {
            if (ModelState.IsValid)
            {
                ProdRepository s = new ProdRepository();
                s.UpdateProdDetails(obj);
                return RedirectToAction("GetAllProdDetails");
            }
            return View(obj);
        }


        public ActionResult DeleteProduct(int id)
        {
            if(ModelState.IsValid)
            {
                ProdRepository obj = new ProdRepository();
                obj.DeleteProduct(id);
                return RedirectToAction("GetAllProdDetails");
            }
            return View();
        }
    }

}