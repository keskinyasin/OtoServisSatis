using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Security.Claims;

namespace OtoServisSatis.Tests.Sahte
{
    public static class ControllerHazirla
    {
        /// <summary>Controller'a giriş yapmış bir kullanıcı ve boş bir TempData verir.</summary>
        public static T Hazirla<T>(this T controller, int kullaniciId = 1) where T : Controller
        {
            var kimlik = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, kullaniciId.ToString()) }, "Test");
            var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(kimlik) };
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, new BosTempData());
            return controller;
        }

        private class BosTempData : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
            public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
        }
    }
}
