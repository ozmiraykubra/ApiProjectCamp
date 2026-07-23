using ApiProjeKampi.WebUI.Dtos.AISuggestionDtos;

namespace ApiProjeKampi.WebUI.Services.AIServices
{
    public class RandomDailyMenuService : IAIDailyMenuService
    {
        public List<MenuSuggestionDto> GenerateDailyMenus()
        {
            var cuisines = new List<MenuSuggestionDto>
            {
                new MenuSuggestionDto
                {
                    Cuisine="Türk Mutfağı",
                    CountryCode="TR",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto{Name="Mercimek Çorbası",Description="Geleneksel mercimek çorbası",Price=90},
                        new MenuItemDto{Name="Adana Kebap",Description="Közlenmiş biber ile",Price=350},
                        new MenuItemDto{Name="Pilav",Description="Tereyağlı pirinç pilavı",Price=80},
                        new MenuItemDto{Name="Baklava",Description="Fıstıklı baklava",Price=170}
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="İtalyan Mutfağı",
                    CountryCode="IT",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto{Name="Minestrone",Description="Sebze çorbası",Price=100},
                        new MenuItemDto{Name="Pizza Margherita",Description="Mozzarella ve fesleğenli",Price=320},
                        new MenuItemDto{Name="Spaghetti Carbonara",Description="Kremalı makarna",Price=280},
                        new MenuItemDto{Name="Tiramisu",Description="İtalyan tatlısı",Price=160}
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="Çin Mutfağı",
                    CountryCode="CN",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto{Name="Wonton Çorbası",Description="Sebzeli",Price=110},
                        new MenuItemDto{Name="Kung Pao Chicken",Description="Acılı tavuk",Price=310},
                        new MenuItemDto{Name="Fried Rice",Description="Sebzeli pilav",Price=180},
                        new MenuItemDto{Name="Fortune Cookie",Description="Şans kurabiyesi",Price=60}
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="Japon Mutfağı",
                    CountryCode="JP",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto{Name="Miso Çorbası",Description="Soya bazlı çorba",Price=120},
                        new MenuItemDto{Name="Sushi",Description="Karışık sushi tabağı",Price=420},
                        new MenuItemDto{Name="Ramen",Description="Tavuklu ramen",Price=290},
                        new MenuItemDto{Name="Mochi",Description="Pirinç tatlısı",Price=140}
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="Meksika Mutfağı",
                    CountryCode="MX",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto{Name="Nachos",Description="Cheddar soslu",Price=140},
                        new MenuItemDto{Name="Taco",Description="Etli taco",Price=260},
                        new MenuItemDto{Name="Burrito",Description="Tavuklu burrito",Price=280},
                        new MenuItemDto{Name="Churros",Description="Tarçınlı tatlı",Price=130}
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="Hint Mutfağı",
                    CountryCode="IN",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto{Name="Mercimek Çorbası",Description="Hint usulü",Price=95},
                        new MenuItemDto{Name="Butter Chicken",Description="Köri soslu",Price=340},
                        new MenuItemDto{Name="Basmati Pilavı",Description="Baharatlı",Price=120},
                        new MenuItemDto{Name="Gulab Jamun",Description="Şerbetli tatlı",Price=110}
                    }
                }
            };


            // Günün tarihini seed olarak kullan
            var random = new Random(DateTime.Today.DayOfYear);

            return cuisines
                .OrderBy(x => random.Next())
                .Take(4)
                .ToList();
        }
    }
}