using System.Web.Http;

namespace PedidoApi
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            GlobalConfiguration.Configuration.EnsureInitialized();
        }

        protected void Application_BeginRequest()
        {
            if (Request.Path == "/")
            {
                Response.Redirect("~/swagger", true);
            }
        }
    }
}
