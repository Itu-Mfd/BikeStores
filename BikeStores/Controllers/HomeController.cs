using BikeStores.Models;
using BikeStores.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using PagedList;
using System.Data.Entity;

namespace BikeStores.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoreDbContext db = new BikeStoreDbContext();

        public async Task<ActionResult> Index(int? customerPage, int? staffPage, int? productPage, int? brandId, int? categoryId)
        {
            int pageSize = 5;

            // For dropdown filters
            ViewBag.Brands = await db.Brands.OrderBy(b => b.brand_name).ToListAsync();
            ViewBag.Categories = await db.Categories.OrderBy(c => c.category_name).ToListAsync();

            ViewBag.Stores = await db.Stores.ToListAsync();
            ViewBag.Managers = await db.Staffs.ToListAsync();

            // Base product query
            var productQuery = db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .OrderBy(p => p.product_name)
                .AsQueryable();

            // Apply filters
            if (brandId != null)
                productQuery = productQuery.Where(p => p.brand_id == brandId);

            if (categoryId != null)
                productQuery = productQuery.Where(p => p.category_id == categoryId);

            var vm = new HomeViewModel
            {
                Customers = (await db.Customers.OrderBy(c => c.last_name).ToListAsync())
                                .ToPagedList(customerPage ?? 1, pageSize),

                Staff = (await db.Staffs.Include(s => s.Store).OrderBy(s => s.last_name).ToListAsync())
                                .ToPagedList(staffPage ?? 1, pageSize),

                Products = (await productQuery.ToListAsync())
                               .ToPagedList(productPage ?? 1, pageSize)
            };

            // Assign images to each product
            foreach (var p in vm.Products)
                p.ImagePath = GuessBrandImagePath(p.Brand?.brand_name);

            return View(vm);
        }


        // Simple brand→image mapper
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


    }
}