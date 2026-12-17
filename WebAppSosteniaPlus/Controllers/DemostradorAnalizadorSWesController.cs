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
    public class DemostradorAnalizadorSWesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: DemostradorAnalizadorSWes
        // Acceso público
        public ActionResult Index()
        {
            var demostradores = db.DemostradorAnalizadorSWs.ToList();
            return View(demostradores);
        }

        // GET: DemostradorAnalizadorSWes/Details/5
        // Acceso público
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DemostradorAnalizadorSW demostradorAnalizadorSW = db.DemostradorAnalizadorSWs.Find(id);

            if (demostradorAnalizadorSW == null)
            {
                return HttpNotFound();
            }

            return View(demostradorAnalizadorSW);
        }

        // GET: DemostradorAnalizadorSWes/Create
        // Solo usuarios autenticados
        [Authorize]
        public ActionResult Create()
        {
            return View();
        }

        // POST: DemostradorAnalizadorSWes/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DemostradorAnalizadorSWId,Nombre,Tipo,Descripcion,Objetivo,Tecnologias,RecursosHWAsociados,Resultados,PalabrasClave")] DemostradorAnalizadorSW demostradorAnalizadorSW)
        {
            string currentUserId = User.Identity.GetUserId();
            demostradorAnalizadorSW.UserId = currentUserId;

            if (ModelState.IsValid)
            {
                db.DemostradorAnalizadorSWs.Add(demostradorAnalizadorSW);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(demostradorAnalizadorSW);
        }

        // GET: DemostradorAnalizadorSWes/Edit/5
        // Solo el propietario puede editar
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DemostradorAnalizadorSW demostradorAnalizadorSW = db.DemostradorAnalizadorSWs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (demostradorAnalizadorSW == null || demostradorAnalizadorSW.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(demostradorAnalizadorSW);
        }

        // POST: DemostradorAnalizadorSWes/Edit/5
        // Solo el propietario puede editar
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DemostradorAnalizadorSWId,Nombre,Tipo,Descripcion,Objetivo,Tecnologias,RecursosHWAsociados,Resultados,PalabrasClave")] DemostradorAnalizadorSW demostradorAnalizadorSW)
        {
            string currentUserId = User.Identity.GetUserId();
            demostradorAnalizadorSW.UserId = currentUserId;
            if (ModelState.IsValid)
            {
                db.Entry(demostradorAnalizadorSW).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(demostradorAnalizadorSW);
        }

        // GET: DemostradorAnalizadorSWes/Delete/5
        // Solo el propietario puede eliminar
        [Authorize]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DemostradorAnalizadorSW demostradorAnalizadorSW = db.DemostradorAnalizadorSWs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (demostradorAnalizadorSW == null || demostradorAnalizadorSW.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            return View(demostradorAnalizadorSW);
        }

        // POST: DemostradorAnalizadorSWes/Delete/5
        // Solo el propietario puede eliminar
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            DemostradorAnalizadorSW demostradorAnalizadorSW = db.DemostradorAnalizadorSWs.Find(id);
            string currentUserId = User.Identity.GetUserId();

            if (demostradorAnalizadorSW == null || demostradorAnalizadorSW.UserId != currentUserId)
            {
                return HttpNotFound();
            }

            db.DemostradorAnalizadorSWs.Remove(demostradorAnalizadorSW);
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