using BikeStores.Models;
using PagedList;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStores.Controllers
{
    public class CustomersController : Controller
    {
        private readonly BikeStoreDbContext db = new BikeStoreDbContext();

        public async Task<ActionResult> Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var customers = await db.Customers.OrderBy(c => c.last_name).ToListAsync();
            return View(customers.ToPagedList(pageNumber, pageSize));
        }

        [HttpGet]
        [ValidateAntiForgeryToken]
        public ActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Customer m)
        {
            if (!ModelState.IsValid) return View(m);
            db.Customers.Add(m);
            await db.SaveChangesAsync();
            TempData["Success"] = "Customer created.";
            return RedirectToAction("Index","Home");
        }

        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = await db.Customers.FindAsync(id);
            if (c == null) return HttpNotFound();
            return View(c);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Customer m)
        {
            if (!ModelState.IsValid) return View(m);
            db.Entry(m).State = EntityState.Modified;
            await db.SaveChangesAsync();
            TempData["Success"] = "Customer updated.";
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = await db.Customers.FindAsync(id);
            if (c == null) return HttpNotFound();
            return View(c);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var c = await db.Customers.FindAsync(id);
            if (c == null) return HttpNotFound();
            db.Customers.Remove(c);
            await db.SaveChangesAsync();
            TempData["Success"] = "Customer deleted.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
