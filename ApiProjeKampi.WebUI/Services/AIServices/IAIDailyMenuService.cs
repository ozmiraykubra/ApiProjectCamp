using ApiProjeKampi.WebUI.Dtos.AISuggestionDtos;

namespace ApiProjeKampi.WebUI.Services.AIServices
{
    public interface IAIDailyMenuService
    {
        List<MenuSuggestionDto> GenerateDailyMenus();
    }
}