using BikeStores.Models;
using BikeStores.ViewModel;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStores.Controllers
{
    public class MaintainController : Controller
    {
 
        private readonly BikeStoreDbContext db = new BikeStoreDbContext();

        // GET: Maintain
        // ========= INDEX =========
        public async Task<ActionResult> Index(int? staffPage, int? customerPage, int? productPage)
        {
            int pageSize = 5;

            ViewBag.Stores = await db.Stores.ToListAsync();
            ViewBag.Managers = await db.Staffs.ToListAsync();
            ViewBag.Brands = await db.Brands.ToListAsync();
            ViewBag.Categories = await db.Categories.ToListAsync();

            // Staff
            var staffList = await db.Staffs
                .Include(s => s.Store)
                .Include(s => s.Manager)
                .OrderBy(s => s.staff_id)
                .Select(s => new StaffViewModel
                {
                    staff_id = s.staff_id,
                    first_name = s.first_name,
                    last_name = s.last_name,
                    email = s.email,
                    phone = s.phone,
                    active = s.active,
                    store_name = s.Store.store_name,
                    manager_name = s.Manager != null ? s.Manager.first_name + " " + s.Manager.last_name : "N/A"
                })
                .ToListAsync();

            var pagedStaff = staffList.ToPagedList(staffPage ?? 1, pageSize);

            // Customers
            var customerList = await db.Customers
                .OrderBy(c => c.customer_id)
                .Select(c => new CustomerViewModel
                {
                    customer_id = c.customer_id,
                    first_name = c.first_name,
                    last_name = c.last_name,
                    email = c.email,
                    phone = c.phone,
                    city = c.city,
                    state = c.state,
                    street = c.street,
                    zip_code = c.zip_code
                })
                .ToListAsync();

            var pagedCustomers = customerList.ToPagedList(customerPage ?? 1, pageSize);

            // Products
            var productsFromDb = await db.Products
     .Include(p => p.Brand)
     .Include(p => p.Category)
     .OrderBy(p => p.product_id)
     .ToListAsync();

            var productList = productsFromDb.Select(p => new ProductViewModel
            {
                product_id = p.product_id,
                product_name = p.product_name,
                brand_name = p.Brand.brand_name,
                category_name = p.Category.category_name,
                model_year = p.model_year,
                list_price = p.list_price,
                ImagePath = MapBrandToImage(p.Brand.brand_name)
            }).ToList();


            var pagedProducts = productList.ToPagedList(productPage ?? 1, pageSize);

            // ViewModel
            var model = new MaintainViewModel
            {
                StaffPaged = pagedStaff,
                CustomersPaged = pagedCustomers,
                ProductsPaged = pagedProducts
            };

            return View(model);
        }

        // ========== STAFF METHODS ==========
        private async Task<List<StaffViewModel>> GetStaffListAsync()
        {
            return await db.Staffs
                .Include(s => s.Store)
                .Include(s => s.Manager)
                .Select(s => new StaffViewModel
                {
                    staff_id = s.staff_id,
                    first_name = s.first_name,
                    last_name = s.last_name,
                    email = s.email,
                    phone = s.phone,
                    active = s.active,
                    store_id = s.store_id,
                    store_name = s.Store.store_name,
                    manager_id = s.manager_id,
                    manager_name = s.Manager != null ? s.Manager.first_name + " " + s.Manager.last_name : "N/A"
                }).ToListAsync();
        }

        // POST: Update Staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateStaff(Staff staff)
        {
            if (ModelState.IsValid)
            {
                // Handle empty manager_id
                if (Request.Form["manager_id"] == "")
                {
                    staff.manager_id = null;
                }

                db.Entry(staff).State = EntityState.Modified;
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // POST: Delete Staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            var staff = await db.Staffs.FindAsync(id);
            if (staff != null)
            {
                db.Staffs.Remove(staff);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // ========== CUSTOMER METHODS ==========
        private async Task<List<CustomerViewModel>> GetCustomerListAsync()
        {
            return await db.Customers
                .Select(c => new CustomerViewModel
                {
                    customer_id = c.customer_id,
                    first_name = c.first_name,
                    last_name = c.last_name,
                    phone = c.phone,
                    email = c.email,
                    street = c.street,
                    city = c.city,
                    state = c.state,
                    zip_code = c.zip_code
                }).ToListAsync();
        }

        // POST: Update Customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // POST: Delete Customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            var customer = await db.Customers.FindAsync(id);
            if (customer != null)
            {
                db.Customers.Remove(customer);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // ========== PRODUCT METHODS ==========
        private async Task<List<ProductViewModel>> GetProductListAsync()
        {
            var products = await db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .ToListAsync();

            return products.Select(p => new ProductViewModel
            {
                product_id = p.product_id,
                product_name = p.product_name,
                brand_id = p.brand_id,
                brand_name = p.Brand.brand_name,
                category_id = p.category_id,
                category_name = p.Category.category_name,
                model_year = p.model_year,
                list_price = p.list_price,
                ImagePath = MapBrandToImage(p.Brand.brand_name)
            }).ToList();
        }

        // POST: Update Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                db.Entry(product).State = EntityState.Modified;
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // POST: Delete Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var product = await db.Products.FindAsync(id);
            if (product != null)
            {
                db.Products.Remove(product);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // ========== IMAGE MAPPER ==========
        private string MapBrandToImage(string brandName)
        {
            if (string.IsNullOrWhiteSpace(brandName))
                return "~/Images/Bikes_Images/Electra_Cruiser.jpeg";
            var brand = brandName.Trim().ToLower();
            if (brand.Contains("trek")) return "~/Images/Bikes_Images/Trek_Marlin_bike.jpeg";
            if (brand.Contains("electra")) return "~/Images/Bikes_Images/Electra_Cruiser.jpeg";
            if (brand.Contains("haro")) return "~/Images/Bikes_Images/Haro_Bikes1.jpeg";
            if (brand.Contains("heller")) return "~/Images/Bikes_Images/Heller_bike1.jpeg";
            if (brand.Contains("pure")) return "~/Images/Bikes_Images/Pure_Cycles1.jpeg";
            if (brand.Contains("ritchey")) return "~/Images/Bikes_Images/Ritchey_bike2.jpeg";
            if (brand.Contains("strider")) return "~/Images/Bikes_Images/Strider_sport_bike.jpeg";
            if (brand.Contains("sun")) return "~/Images/Bikes_Images/Sun_Bicycles1.jpeg";
            if (brand.Contains("surly")) return "~/Images/Bikes_Images/Surly_bike.jpeg";
            return "~/Images/Bikes_Images/Electra_Cruiser.jpeg";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}