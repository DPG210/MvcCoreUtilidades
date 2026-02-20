using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace MvcCoreUtilidades.Controllers
{
    public class CachingController : Controller
    {
        private IMemoryCache memoryChache;
        public CachingController(IMemoryCache memoryChache)
        {
            this.memoryChache = memoryChache;
        }
        public IActionResult MemoriaPersonalizada(int? tiempo)
        {
            if(tiempo == null)
            {
                tiempo = 60;
            }
            string fecha = DateTime.Now.ToLongDateString() + " -- "
                + DateTime.Now.ToLongTimeString();
            // COMO ESTO ES MANUAL, DEBEMOS PREGUNTAR SI EXISTE ALGO
            // EN CACHE O NO...
            if(this.memoryChache.Get("FECHA") == null)
            {
                //NO EXISTE CACHE TODAVIA
                //CREAMOS EL OBJETO ENTRY OPTIONS CON EL TIEMPO
                MemoryCacheEntryOptions options=
                    new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(tiempo.Value));
                this.memoryChache.Set("FECHA", fecha, options);
                ViewData["mensaje"] = "fecha guardada correctamente";
                ViewData["fecha"] = this.memoryChache.Get("FECHA");
            }
            else
            {
                //EXISTE CACHE Y LO RECUPERAMOS
                fecha = this.memoryChache.Get<string>("FECHA");
                ViewData["mensaje"] = "fecha guardada correctamente";
                ViewData["fecha"] = fecha;

            }
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
        [ResponseCache(Duration = 60,
            Location = ResponseCacheLocation.Client)]
        public IActionResult MemoriaDistribuida()
        {
            string fecha = DateTime.Now.ToLongDateString() + " -- "
                + DateTime.Now.ToLongTimeString();
            ViewData["fecha"] = fecha;
            return View();
        }
    }
}
