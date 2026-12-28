using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace OtoServisSatis.WebUI.Demo
{
    /// <summary>
    /// Yönetici şifresi herkese açık olduğu için demoda dosya yüklemeyi,
    /// kullanıcı, rol ve slider değişikliklerini engeller.
    /// </summary>
    public class DemoKorumasi : IActionFilter
    {
        private static readonly string[] KilitliSayfalar = { "Users", "Roles", "Sliders" };
        private readonly ITempDataDictionaryFactory _tempData;

        public DemoKorumasi(ITempDataDictionaryFactory tempData)
        {
            _tempData = tempData;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var istek = context.HttpContext.Request;
            if (!HttpMethods.IsPost(istek.Method))
            {
                return;
            }

            var controller = context.RouteData.Values["controller"]?.ToString();
            var kilitli = context.RouteData.Values["area"] is not null && KilitliSayfalar.Contains(controller);
            var dosyaVar = istek.HasFormContentType && istek.Form.Files.Count > 0;
            if (!kilitli && !dosyaVar)
            {
                return;
            }

            _tempData.GetTempData(context.HttpContext)["Mesaj"] = kilitli
                ? "Demoda bu sayfa yalnızca görüntülenebilir."
                : "Demoda dosya yüklenemez. Aracı fotoğrafsız kaydedebilirsin.";
            context.Result = new RedirectToActionResult("Index", controller, null);
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
