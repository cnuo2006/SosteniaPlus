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
    public class NoticiaesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Noticiaes
        // Acceso público: muestra todos los recursos
        public ActionResult Index()
        {
            var noticias = db.Noticias.ToList();
            return View(noticias);
        }

        // GET: Noticiaes/Details/5
        // Acceso público
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Noticia noticia = db.Noticias.Find(id);

            if (noticia == null)
            {
                return HttpNotFound();
            }

            return View(noticia);
        }

        // GET: Noticiaes/Create
        // Solo usuarios autenticados
        [Authorize]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Noticiaes/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "NoticiaId,Titulo,Texto,Autor,PalabrasClave,Fecha")] Noticia noticia)
        {
            string currentUserId = User.Identity.GetUserId();
            noticia.UserId = currentUserId;

            if (ModelState.IsValid)
            {
                db.Noticias.Add(noticia);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(noticia);
        }

        // GET: Noticiaes/Edit/5
        // Solo el propietario puede editar
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Noticia noticia = db.Noticias.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (noticia == null || noticia.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(noticia);
        }

        // POST: Noticiaes/Edit/5
        // Solo el propietario puede editar
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "NoticiaId,Titulo,Texto,Autor,PalabrasClave,Fecha")] Noticia noticia)
        {
            string currentUserId = User.Identity.GetUserId();
            noticia.UserId = currentUserId;
            if (ModelState.IsValid)
            {
                db.Entry(noticia).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(noticia);
        }

        // GET: Noticiaes/Delete/5
        // Solo el propietario puede eliminar
        [Authorize]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Noticia noticia = db.Noticias.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (noticia == null || noticia.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(noticia);
        }

        // POST: Noticiaes/Delete/5
        // Solo el propietario puede eliminar
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Noticia noticia = db.Noticias.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (noticia == null || noticia.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            db.Noticias.Remove(noticia);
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