using MVCLaboratorio08.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace MVCLaboratorio08.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            if (Session["Products"] == null)
            {
                List<ProductModel> models = new List<ProductModel>();
                models.Add(new ProductModel
                {
                    ProductID = 1,
                    Name = "Product 1",
                    Price = 100,
                    Description = "Descripción 1",
                    DateExpiration = DateTime.Now,
                    Enabled = true
                });
                models.Add(new ProductModel
                {
                    ProductID = 2,
                    Name = "Product 2",
                    Price = 200,
                    Description = "Descripción 2",
                    DateExpiration = DateTime.Now,
                    Enabled = true
                });
                models.Add(new ProductModel
                {
                    ProductID = 3,
                    Name = "Product 3",
                    Price = 300,
                    Description = "Descripción 3",
                    DateExpiration = DateTime.Now,
                    Enabled = true
                });
                Session["Products"] = models;

                return View(models);
            }
            else
            {
                var newModels = ((List<ProductModel>)Session["Products"]).Where(p => p.Enabled == true);
                return View(newModels);
            }
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                var product = ((List<ProductModel>)Session["Products"]).Where(p => p.ProductID == id).FirstOrDefault();

                return View(product);
            }
            catch
            {
                
                return RedirectToAction("Index");
            }
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                model.Enabled = true;
                ((List<ProductModel>)Session["Products"]).Add(model);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var product = ((List<ProductModel>)Session["Products"]).Where(p => p.ProductID == id).FirstOrDefault();

            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                var product = ((List<ProductModel>)Session["Products"]).Where(p => p.ProductID == id).FirstOrDefault();

                product.ProductID = model.ProductID;
                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.DateExpiration = model.DateExpiration;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var product = ((List<ProductModel>)Session["Products"]).Where(p => p.ProductID == id).FirstOrDefault();

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, ProductModel model)
        {
            try
            {
                var product = ((List<ProductModel>)Session["Products"]).Where(p => p.ProductID == id).FirstOrDefault();

                product.Enabled = false;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
