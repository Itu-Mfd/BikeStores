using BikeStores.Models;
using BikeStores.ViewModel;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStores.Controllers
{
    public class ProductsController : Controller
    {
        private readonly BikeStoreDbContext db = new BikeStoreDbContext();

        // GET: Products
        public async Task<ActionResult> Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var products = await db.Products.Include(p => p.Brand)
                                            .Include(p => p.Category)
                                            .OrderBy(p => p.product_name)
                                            .ToListAsync();
            var vm = products.Select(p => new ProductVM
            {
                product_id = p.product_id,
                product_name = p.product_name,
                brand_id = p.brand_id,
                category_id = p.category_id,
                model_year = p.model_year,
                list_price = p.list_price,
                BrandName = p.Brand.brand_name,
                CategoryName = p.Category.category_name,
                image_path = GuessBrandImagePath(p.Brand.brand_name)
            }).ToList();

            return View(products.ToPagedList(pageNumber, pageSize));
        }

        // Simple brand→image mapper; you can extend with your file names
        private string GuessBrandImagePath(string brandName)
        {
            var key = (brandName ?? "").Trim().ToLower();

            if (key.Contains("trek"))
                return "~/Images/Bikes_Images/Trek_Marlin_bike.jpeg";
            if (key.Contains("electra"))
                return "~/Images/Bikes_Images/Electra_Cruiser.jpeg";
            if (key.Contains("haro"))
                return "~/Images/Bikes_Images/Haro_Bikes1.jpeg";
            if (key.Contains("heller"))
                return "~/Images/Bikes_Images/Heller_bike1.jpeg";
            if (key.Contains("pure"))
                return "~/Images/Bikes_Images/Pure_Cycles1.jpeg";
            if (key.Contains("ritchey"))
                return "~/Images/Bikes_Images/Ritchey_bike2.jpeg";
            if (key.Contains("strider"))
                return "~/Images/Bikes_Images/Strider_sport_bike.jpeg";
            if (key.Contains("sun"))
                return "~/Images/Bikes_Images/Sun_Bicycles1.jpeg";
            if (key.Contains("surly"))
                return "~/Images/Bikes_Images/Surly_bike.jpeg";

            // fallback if no match
            return "~/Images/Bikes_Images/Electra_Cruiser.jpeg";
        }


        // GET: Products/Create
        public async Task<ActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new ProductVM());
        }

        // POST: Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ProductVM m)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(m);
            }

            var entity = new Product
            {
                product_name = m.product_name,
                brand_id = m.brand_id,
                category_id = m.category_id,
                model_year = (short)m.model_year,
                list_price = m.list_price
            };

            db.Products.Add(entity);
            await db.SaveChangesAsync();
            TempData["Success"] = "Product created successfully.";
            return RedirectToAction("Index");
        }

        // GET: Products/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var p = await db.Products.FindAsync(id);
            if (p == null) return HttpNotFound();

            var vm = new ProductVM
            {
                product_id = p.product_id,
                product_name = p.product_name,
                brand_id = p.brand_id,
                category_id = p.category_id,
                model_year = p.model_year,
                list_price = p.list_price,
                image_path = GuessBrandImagePath((await db.Brands.FindAsync(p.brand_id))?.brand_name)
            };

            await PopulateDropdowns();
            return View(vm);
        }

        // POST: Products/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(ProductVM m)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(m);
            }

            var p = await db.Products.FindAsync(m.product_id);
            if (p == null) return HttpNotFound();

            p.product_name = m.product_name;
            p.brand_id = m.brand_id;
            p.category_id = m.category_id;
            p.model_year = (short)m.model_year;
            p.list_price = m.list_price;

            await db.SaveChangesAsync();
            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction("Index");
        }

        // GET: Products/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = await db.Products.Include(x => x.Brand).Include(x => x.Category).FirstOrDefaultAsync(x => x.product_id == id);
            if (p == null) return HttpNotFound();

            var vm = new ProductVM
            {
                product_id = p.product_id,
                product_name = p.product_name,
                BrandName = p.Brand?.brand_name,
                CategoryName = p.Category?.category_name,
                list_price = p.list_price,
                image_path = GuessBrandImagePath(p.Brand?.brand_name)
            };
            return View(vm);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var p = await db.Products.FindAsync(id);
            if (p == null) return HttpNotFound();

            db.Products.Remove(p);
            await db.SaveChangesAsync();
            TempData["Success"] = "Product deleted.";
            return RedirectToAction("Index");
        }

        private async Task PopulateDropdowns()
        {
            ViewBag.Brands = new SelectList(await db.Brands.OrderBy(b => b.brand_name).ToListAsync(), "brand_id", "brand_name");
            ViewBag.Categories = new SelectList(await db.Categories.OrderBy(c => c.category_name).ToListAsync(), "category_id", "category_name");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
