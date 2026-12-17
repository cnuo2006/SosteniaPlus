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
    public class RecursosHWesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: RecursosHWes
        // Acceso público
        public ActionResult Index()
        {
            var recursosHW = db.RecursosHWs.ToList();
            return View(recursosHW);
        }

        // GET: RecursosHWes/Details/5
        // Acceso público
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            RecursosHW recursosHW = db.RecursosHWs.Find(id);

            if (recursosHW == null)
            {
                return HttpNotFound();
            }

            return View(recursosHW);
        }

        // GET: RecursosHWes/Create
        // Solo usuarios autenticados
        [Authorize]
        public ActionResult Create()
        {
            return View();
        }

        // POST: RecursosHWes/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "RecursoHWID,Nombre,TipoRecurso,Magnitudes,Ubicacion,Fabricante,FechaAdquisicion,FechaImplantacion,ObjetivoImplantacion,PalabrasClave")] RecursosHW recursosHW)
        {
            string currentUserId = User.Identity.GetUserId();
            recursosHW.UserId = currentUserId;

            if (ModelState.IsValid)
            {
                db.RecursosHWs.Add(recursosHW);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(recursosHW);
        }

        // GET: RecursosHWes/Edit/5
        // Solo el propietario puede editar
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            RecursosHW recursosHW = db.RecursosHWs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (recursosHW == null || recursosHW.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(recursosHW);
        }

        // POST: RecursosHWes/Edit/5
        // Solo el propietario puede editar
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "RecursoHWID,Nombre,TipoRecurso,Magnitudes,Ubicacion,Fabricante,FechaAdquisicion,FechaImplantacion,ObjetivoImplantacion,PalabrasClave")] RecursosHW recursosHW)
        {
            string currentUserId = User.Identity.GetUserId();
            recursosHW.UserId = currentUserId;
            if (ModelState.IsValid)
            {
                db.Entry(recursosHW).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(recursosHW);
        }

        // GET: RecursosHWes/Delete/5
        // Solo el propietario puede eliminar
        [Authorize]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            RecursosHW recursosHW = db.RecursosHWs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (recursosHW == null || recursosHW.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(recursosHW);
        }

        // POST: RecursosHWes/Delete/5
        // Solo el propietario puede eliminar
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            RecursosHW recursosHW = db.RecursosHWs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (recursosHW == null || recursosHW.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            db.RecursosHWs.Remove(recursosHW);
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