using System.Linq;
using System.Web.Mvc;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Controllers
{
    public class UserController : Controller
    {
        InsuranceManagementDBEntities1 db = new InsuranceManagementDBEntities1();

        // GET: User
        public ActionResult Index()
        {
            var users = db.Users.ToList();

            return View(users);
        }
        // GET: User/Create
        public ActionResult Create()
        {
            ViewBag.RoleList = new SelectList(new[]
            {
        "Admin",
        "User"
    });

            return View();
        }

        // POST: User/Create
        [HttpPost]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.RoleList = new SelectList(new[]
            {
        "Admin",
        "User"
    });

            return View(user);
        }
        // GET: User/Edit/5
        public ActionResult Edit(int id)
        {
            User user = db.Users.Find(id);

            ViewBag.RoleList = new SelectList(new[]
            {
        "Admin",
        "User"
    });

            return View(user);
        }

        // POST: User/Edit/5
        [HttpPost]
        public ActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                db.Entry(user).State =
                    System.Data.Entity.EntityState.Modified;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(user);
        }
        // GET: User/Delete/5
        public ActionResult Delete(int id)
        {
            User user = db.Users.Find(id);

            return View(user);
        }

        // POST: User/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            User user = db.Users.Find(id);

            db.Users.Remove(user);

            db.SaveChanges();

            return RedirectToAction("Index");
        }
        // GET: User/Details/5
        public ActionResult Details(int id)
        {
            User user = db.Users.Find(id);

            return View(user);
        }
    }
}