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
    public class ActividadesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Actividades
        // Acceso público
        public ActionResult Index()
        {
            var actividades = db.Actividads.ToList();
            return View(actividades);
        }

        // GET: Actividades/Details/5
        // Acceso público
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Actividad actividad = db.Actividads.Find(id);

            if (actividad == null)
            {
                return HttpNotFound();
            }

            return View(actividad);
        }

        // GET: Actividades/Create
        // Solo usuarios autenticados
        [Authorize]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Actividades/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ActividadID,Titulo,Tipo,Proposito,Destinatarios,RequisitosAsistencia,Fecha,Url")] Actividad actividad)
        {
            string currentUserId = User.Identity.GetUserId();
            actividad.UserId = currentUserId;

            if (ModelState.IsValid)
            {
                db.Actividads.Add(actividad);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(actividad);
        }

        // GET: Actividades/Edit/5
        // Solo el propietario puede editar
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Actividad actividad = db.Actividads.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (actividad == null || actividad.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(actividad);
        }

        // POST: Actividades/Edit/5
        // Solo el propietario puede editar
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ActividadID,Titulo,Tipo,Proposito,Destinatarios,RequisitosAsistencia,Fecha,Url")] Actividad actividad)
        {
            string currentUserId = User.Identity.GetUserId();
            actividad.UserId = currentUserId;
            if (ModelState.IsValid)
            {
                db.Entry(actividad).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(actividad);
        }

        // GET: Actividades/Delete/5
        // Solo el propietario puede eliminar
        [Authorize]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Actividad actividad = db.Actividads.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (actividad == null || actividad.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(actividad);
        }

        // POST: Actividades/Delete/5
        // Solo el propietario puede eliminar
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Actividad actividad = db.Actividads.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (actividad == null || actividad.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            db.Actividads.Remove(actividad);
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