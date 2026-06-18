using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Example1.Models;

namespace Example1.Controllers
{
    public class SubscribersController : Controller
    {
        private HRDBContext db = new HRDBContext();

        // GET: Subscribers
        public ActionResult Index()
        {
            var subscriber = db.Subscriber.Include(s => s.Package);
            return View(subscriber.ToList());
        }

        // GET: Subscribers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscriber.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // GET: Subscribers/Create
        public ActionResult Create()
        {
            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name");
            return View();
        }

        // POST: Subscribers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Subscriber_ID,Subscriber_Name,Subscriber_Email,MonthsSubcribed,SubscriptionFee,Package_ID")] Subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                subscriber.SubscriptionFee = subscriber.CalcSubscriptionFee();
                db.Subscriber.Add(subscriber);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // GET: Subscribers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscriber.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // POST: Subscribers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Subscriber_ID,Subscriber_Name,Subscriber_Email,MonthsSubcribed,SubscriptionFee,Package_ID")] Subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subscriber).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // GET: Subscribers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscriber.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // POST: Subscribers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Subscriber subscriber = db.Subscriber.Find(id);
            db.Subscriber.Remove(subscriber);
            db.SaveChanges();
            return RedirectToAction("Index");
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
