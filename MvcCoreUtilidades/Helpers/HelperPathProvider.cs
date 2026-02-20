using System.Buffers.Text;

namespace MvcCoreUtilidades.Helpers
{
    //ENUMERACION CON LAS CARPETAS QUE DESEEMOS SUBIR FICHEROS 
    public enum Folders { Uploads,Images,Facturas,Temporal,Productos }
    public class HelperPathProvider
    {
        private IWebHostEnvironment hostEnvironment;
        private IHttpContextAccessor httpContextAccessor;
        public HelperPathProvider(IWebHostEnvironment hostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            this.hostEnvironment = hostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
        }
        //TENEMOS UN METODO QUE SE ENCARGA DE RESOLVER LA RUTA
        //COMO STRING CUANDO RECIBAMOS EL FICHERO Y LA CARPETA
        public string MapPath (string fileName, Folders folders)
        {
            
            
            string carpeta = "";
            if (folders == Folders.Uploads)
            {
                carpeta = "uploads";
            }else if (folders == Folders.Images)
            {
                carpeta = "images";
            }else if(folders == Folders.Facturas)
            {
                carpeta = "facturas";
            }else if(folders == Folders.Temporal)
            {
                carpeta = "temp";
            }
            string rootPath = this.hostEnvironment.WebRootPath;
            string path = Path.Combine (rootPath,carpeta, fileName);
            return path;
        }

        public string MapUrlPath(string fileName, Folders folders)
        {
            var request = this.httpContextAccessor.HttpContext.Request;

            // Construye: http://localhost:999 o https://midominio.com
            string baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";

            string carpeta = "";
            if (folders == Folders.Uploads)
            {
                carpeta = "uploads";
            }
            else if (folders == Folders.Images)
            {
                carpeta = "images";
            }
            else if (folders == Folders.Facturas)
            {
                carpeta = "facturas";
            }
            else if (folders == Folders.Temporal)
            {
                carpeta = "temp";
            }else if( folders == Folders.Productos)
            {
                //ESTA SI VA A CAMBIAR PORQUE ESTO ES SISTEMA DE FICHEROS
                //NECESITAMOS WEB
                carpeta = "images/productos";
            }
            //http:localhost:999/images/productos/1.png
            //quiero buscar la forma de recuperar la URL de nuestro Server
            //en MVC NET CORE
            return $"{baseUrl}/{carpeta}/{fileName}";
        }
    }
}
