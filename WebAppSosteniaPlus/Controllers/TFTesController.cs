using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebAppSosteniaPlus.Models;
using Microsoft.AspNet.Identity;

namespace WebAppSosteniaPlus.Controllers
{
    public class TFTesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: TFTes
        // Acceso público
        public ActionResult Index()
        {
            var tfts = db.TFTs.ToList();
            return View(tfts);
        }

        // GET: TFTes/Details/5
        // Acceso público
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            TFT tft = db.TFTs.Find(id);

            if (tft == null)
            {
                return HttpNotFound();
            }

            return View(tft);
        }

        // GET: TFTes/Create
        // Solo usuarios autenticados
        [Authorize]
        public ActionResult Create()
        {
            return View();
        }

        // POST: TFTes/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TFTId,Titulo,Tipo,AutorDirectores,Anio,Resumen,PalabrasClave,Url")] TFT tft)
        {
            string currentUserId = User.Identity.GetUserId();
            tft.UserId = currentUserId;

            if (ModelState.IsValid)
            {
                db.TFTs.Add(tft);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tft);
        }

        // GET: TFTes/Edit/5
        // Solo el propietario puede editar
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            TFT tft = db.TFTs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (tft == null || tft.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(tft);
        }

        // POST: TFTes/Edit/5
        // Solo el propietario puede editar
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "TFTId,Titulo,Tipo,AutorDirectores,Anio,Resumen,PalabrasClave,Url")] TFT tft)
        {
            string currentUserId = User.Identity.GetUserId();
            tft.UserId = currentUserId;
            if (ModelState.IsValid)
            {
                db.Entry(tft).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tft);
        }

        // GET: TFTes/Delete/5
        // Solo el propietario puede eliminar
        [Authorize]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            TFT tft = db.TFTs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (tft == null || tft.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(tft);
        }

        // POST: TFTes/Delete/5
        // Solo el propietario puede eliminar
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TFT tft = db.TFTs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (tft == null || tft.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            db.TFTs.Remove(tft);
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