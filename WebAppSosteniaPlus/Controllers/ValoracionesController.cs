using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using WebAppSosteniaPlus.Models;

namespace WebAppSosteniaPlus.Controllers
{
    public class ValoracionesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Valoraciones de un recurso
        public ActionResult Index(int recursoID, TipoRecurso tipoRecurso)
        {
            var valoraciones = db.Valoracions
                .Where(v => v.RecursoID == recursoID &&
                            v.TipoRecurso == tipoRecurso)
                .ToList();

            ViewBag.RecursoID = recursoID;
            ViewBag.TipoRecurso = tipoRecurso;

            return View(valoraciones);
        }

        // GET: Detalles
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Valoracion valoracion = db.Valoracions.Find(id);

            if (valoracion == null)
                return HttpNotFound();

            return View(valoracion);
        }

        // GET: Crear valoración
        public ActionResult Create(int? recursoID, TipoRecurso? tipoRecurso)
        {
            if (recursoID == null || tipoRecurso == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Valoracion valoracion = new Valoracion
            {
                RecursoID = recursoID.Value,
                TipoRecurso = tipoRecurso.Value
            };

            return View(valoracion);
        }

        // POST: Crear valoración
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Titulo,Voto,Descripcion,RecursoID,TipoRecurso")] Valoracion valoracion)
        {
            if (ModelState.IsValid)
            {
                valoracion.UserId = User.Identity.IsAuthenticated
                    ? User.Identity.GetUserId()
                    : null;

                db.Valoracions.Add(valoracion);
                db.SaveChanges();

                return RedirectToAction("Index", new
                {
                    recursoID = valoracion.RecursoID,
                    tipoRecurso = valoracion.TipoRecurso
                });
            }

            return View(valoracion);
        }

        // GET: Editar valoración
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Valoracion valoracion = db.Valoracions.Find(id);

            if (valoracion == null)
                return HttpNotFound();

            if (valoracion.UserId != User.Identity.GetUserId())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            return View(valoracion);
        }

        // POST: Editar valoración
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ValoracionID,Titulo,Voto,Descripcion")] Valoracion datos)
        {
            Valoracion valoracion = db.Valoracions.Find(datos.ValoracionID);

            if (valoracion == null)
                return HttpNotFound();

            if (valoracion.UserId == null || valoracion.UserId != User.Identity.GetUserId())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (ModelState.IsValid)
            {
                valoracion.Titulo = datos.Titulo;
                valoracion.Voto = datos.Voto;
                valoracion.Descripcion = datos.Descripcion;

                db.SaveChanges();

                return RedirectToAction("Index", new
                {
                    recursoID = valoracion.RecursoID,
                    tipoRecurso = valoracion.TipoRecurso
                });
            }

            return View(valoracion);
        }

        // GET: Eliminar valoración
        [Authorize]
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Valoracion valoracion = db.Valoracions.Find(id);

            if (valoracion == null)
                return HttpNotFound();

            if (valoracion.UserId == null || valoracion.UserId != User.Identity.GetUserId())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            return View(valoracion);
        }

        // POST: Eliminar valoración
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Valoracion valoracion = db.Valoracions.Find(id);

            if (valoracion == null)
                return HttpNotFound();

            if (valoracion.UserId == null || valoracion.UserId != User.Identity.GetUserId())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            int recursoID = valoracion.RecursoID;
            TipoRecurso tipoRecurso = valoracion.TipoRecurso;

            db.Valoracions.Remove(valoracion);
            db.SaveChanges();

            return RedirectToAction("Index", new
            {
                recursoID = recursoID,
                tipoRecurso = tipoRecurso
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}