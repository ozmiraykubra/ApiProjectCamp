using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebUI.ViewComponents.AdminLayoutViewComponent
{
    public class HeadAdminLayoutComponentPartialcs:ViewComponent    
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
