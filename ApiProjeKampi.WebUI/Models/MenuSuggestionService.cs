using ApiProjeKampi.WebUI.Dtos.AISuggestionDtos;

namespace ApiProjeKampi.WebUI.Models
{
    public class MenuSuggestionService
    {
        public List<MenuSuggestionDto> GetDailyMenus()
        {
            return new List<MenuSuggestionDto>
            {
                new MenuSuggestionDto
                {
                    Cuisine="Türk Mutfağı",
                    CountryCode="TR",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto
                        {
                            Name="Mercimek Çorbası",
                            Description="Geleneksel kırmızı mercimek çorbası",
                            Price=90
                        },
                        new MenuItemDto
                        {
                            Name="İskender Kebap",
                            Description="Yoğurt ve tereyağ sosuyla servis edilir",
                            Price=420
                        },
                        new MenuItemDto
                        {
                            Name="Pirinç Pilavı",
                            Description="Tereyağlı pilav",
                            Price=75
                        },
                        new MenuItemDto
                        {
                            Name="Baklava",
                            Description="Antep fıstıklı baklava",
                            Price=160
                        }
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="İtalyan Mutfağı",
                    CountryCode="IT",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto
                        {
                            Name="Minestrone",
                            Description="Sebze çorbası",
                            Price=110
                        },
                        new MenuItemDto
                        {
                            Name="Pizza Margherita",
                            Description="Mozzarella ve fesleğenli",
                            Price=350
                        },
                        new MenuItemDto
                        {
                            Name="Spaghetti Carbonara",
                            Description="Kremalı Carbonara",
                            Price=320
                        },
                        new MenuItemDto
                        {
                            Name="Tiramisu",
                            Description="İtalyan tatlısı",
                            Price=170
                        }
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="Çin Mutfağı",
                    CountryCode="CN",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto
                        {
                            Name="Hot Sour Soup",
                            Description="Acılı ekşili çorba",
                            Price=100
                        },
                        new MenuItemDto
                        {
                            Name="Sweet Sour Chicken",
                            Description="Tatlı ekşi tavuk",
                            Price=310
                        },
                        new MenuItemDto
                        {
                            Name="Fried Rice",
                            Description="Sebzeli kızarmış pilav",
                            Price=160
                        },
                        new MenuItemDto
                        {
                            Name="Spring Roll",
                            Description="Çıtır sebzeli börek",
                            Price=120
                        }
                    }
                },

                new MenuSuggestionDto
                {
                    Cuisine="Japon Mutfağı",
                    CountryCode="JP",
                    MenuTitle="Günün Menüsü",
                    Items=new List<MenuItemDto>
                    {
                        new MenuItemDto
                        {
                            Name="Miso Soup",
                            Description="Geleneksel Japon çorbası",
                            Price=95
                        },
                        new MenuItemDto
                        {
                            Name="Sushi",
                            Description="Somonlu sushi",
                            Price=390
                        },
                        new MenuItemDto
                        {
                            Name="Ramen",
                            Description="Tavuklu ramen",
                            Price=280
                        },
                        new MenuItemDto
                        {
                            Name="Mochi",
                            Description="Japon tatlısı",
                            Price=150
                        }
                    }
                }
            };
        }
    }
}