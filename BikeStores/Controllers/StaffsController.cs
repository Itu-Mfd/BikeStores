using BikeStores.Models;
using PagedList;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStores.Controllers
{
    public class StaffsController : Controller
    {
        private readonly BikeStoreDbContext db = new BikeStoreDbContext();

        public async Task<ActionResult> Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var staff = await db.Staffs.Include(s => s.Store)
                                       .OrderBy(s => s.last_name)
                                       .ToListAsync();
            return View(staff.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Create()
        {
            ViewBag.store_id = new SelectList(await db.Stores.ToListAsync(), "store_id", "store_name");
            ViewBag.manager_id = new SelectList(await db.Staffs.ToListAsync(), "staff_id", "first_name");
            await LoadStores();
            await LoadManagers();
            return View(new Staff());
           

        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Staff m)
        {
            if (!ModelState.IsValid)
            {
                await LoadStores(); await LoadManagers();
                return View(m);
            }
            db.Staffs.Add(m);
            await db.SaveChangesAsync();
            TempData["Success"] = "Staff created.";
            return RedirectToAction("Index", "Home");
        }

        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var s = await db.Staffs.FindAsync(id);
            if (s == null) return HttpNotFound();
            await LoadStores(); await LoadManagers();
            return View(s);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Staff m)
        {
            if (!ModelState.IsValid)
            {
                await LoadStores(); await LoadManagers();
                return View(m);
            }
            db.Entry(m).State = EntityState.Modified;
            await db.SaveChangesAsync();
            TempData["Success"] = "Staff updated.";
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var s = await db.Staffs.Include(x => x.Store).FirstOrDefaultAsync(x => x.staff_id == id);
            if (s == null) return HttpNotFound();
            return View(s);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var s = await db.Staffs.FindAsync(id);
            if (s == null) return HttpNotFound();
            db.Staffs.Remove(s);
            await db.SaveChangesAsync();
            TempData["Success"] = "Staff deleted.";
            return RedirectToAction("Index");
        }

        private async Task LoadStores()
        {
            ViewBag.store_id = new SelectList(await db.Stores.OrderBy(x => x.store_name).ToListAsync(), "store_id", "store_name");
        }

        private async Task LoadManagers()
        {
            var mgrs = await db.Staffs.OrderBy(x => x.last_name).ThenBy(x => x.first_name).ToListAsync();
            ViewBag.manager_id = new SelectList(mgrs, "staff_id", "last_name");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
