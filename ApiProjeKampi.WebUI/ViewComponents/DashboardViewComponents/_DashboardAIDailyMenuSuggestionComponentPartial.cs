using ApiProjeKampi.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebUI.ViewComponents.DashboardViewComponents
{
    public class _DashboardAIDailyMenuSuggestionComponentPartial : ViewComponent
    {
        private readonly MenuSuggestionService _menuSuggestionService;

        public _DashboardAIDailyMenuSuggestionComponentPartial(MenuSuggestionService menuSuggestionService)
        {
            _menuSuggestionService = menuSuggestionService;
        }

        public IViewComponentResult Invoke()
        {
            var menus = _menuSuggestionService.GetDailyMenus();

            return View(menus);
        }
    }
}