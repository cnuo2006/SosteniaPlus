using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using WebAppSosteniaPlus.Models;

namespace WebAppSosteniaPlus.Controllers
{
    public class VideoesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Videoes
        // Acceso público
        public ActionResult Index()
        {
            return View(db.Videos.ToList());
        }

        // GET: Videoes/Details/5
        // Acceso público
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Video video = db.Videos.Find(id);
            if (video == null)
            {
                return HttpNotFound();
            }
            return View(video);
        }

        // GET: Videoes/Create
        // Solo usuarios autenticados
        [Authorize]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Videoes/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "VideoId,Titulo,Autores,PalabrasClave,Resumen,Duracion,Url,Fecha")] Video video)
        {
            string currentUserId = User.Identity.GetUserId();
            video.UserId = currentUserId;

            if (ModelState.IsValid)
            {
                db.Videos.Add(video);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(video);
        }

        // GET: Videoes/Edit/5
        // Solo el propietario puede editar
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            string currentUserId = User.Identity.GetUserId();
            Video video = db.Videos.Find(id);

            if (video == null || video.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(video);
        }

        // POST: Videoes/Edit/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "VideoId,Titulo,Autores,PalabrasClave,Resumen,Duracion,Url,Fecha")] Video video)
        {
            string currentUserId = User.Identity.GetUserId();
            video.UserId = currentUserId;

            if (ModelState.IsValid)
            {
                db.Entry(video).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(video);
        }

        // GET: Videoes/Delete/5
        // Solo el propietario puede eliminar
        [Authorize]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            string currentUserId = User.Identity.GetUserId();
            Video video = db.Videos.Find(id);

            if (video == null || video.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(video);
        }

        // POST: Videoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            string currentUserId = User.Identity.GetUserId();
            Video video = db.Videos.Find(id);

            if (video == null || video.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            db.Videos.Remove(video);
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