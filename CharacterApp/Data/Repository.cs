using System.Collections.Generic;
using CharacterApp.Models;

namespace CharacterApp.Data;

public class Repository
{
    public List<Character> GetHeroes()
    {
        return new List<Character>()
        {
            new Character
            {
                Id = 1,
                Name = "Арагорн",
                Age = 87,
                Class = "Следопыт",
                Description = "Потомок древних королей, мастер клинка и охоты. Ведёт отряд через самые опасные земли."
            },
            new Character
            {
                Id = 2,
                Name = "Гэндальф",
                Age = 2019,
                Class = "Маг",
                Description = "Странствующий волшебник с посохом и острым умом. Его огонь способен испепелить целую армию."
            },
            new Character
            {
                Id = 3,
                Name = "Леголас",
                Age = 2931,
                Class = "Лучник",
                Description = "Эльф-снайпер с безупречным глазом. Не знает промаха даже на бегу."
            },
            new Character
            {
                Id = 4,
                Name = "Гимли",
                Age = 139,
                Class = "Воин",
                Description = "Суровый гном с боевым топором. Не отступает ни перед кем, кроме эля."
            },
            new Character
            {
                Id = 5,
                Name = "Галадриэль",
                Age = 8372,
                Class = "Жрица",
                Description = "Владычица света, хранительница древней магии. Её зеркало видит прошлое и будущее."
            },
            new Character
            {
                Id = 6,
                Name = "Фродо",
                Age = 	50,
                Class = "Разведчик",
                Description = "Хоббит, которому выпала ноша тяжелее меча. Смел не силой, а упорством."
            }
        };
    }


    public List<Character> GetVillains()
    {
        return new List<Character>()
        {
            new Character {
            Id = 7,
            Name = "Саурон",
            Class = "Тёмный властелин",
            Age = 5400,
            Description = "Повелитель Мордора.Его воля подчиняет слабых и ломает сильных."
            },
            
            
            new Character
            {
                Id = 8,
                Name = "Назгул",
                Class = "Призрак",
                Age = 4200,
                Description = "Бесплотный всадник в чёрном плаще.Его крик вселяет ужас в сердца живых."
            },

            new Character{
            Id = 9,
            Name = "Голлум",
            Class = "Вор",
            Age = 589,
            Description = "Хитрый и жалкий, но опасный.Ради кольца готов на всё."
             },

            new Character
            {
                Id = 10,
                Name = "Шелоб",
                Class =  "Чудовище",
                Age = 3100,
                Description =   "Древняя паучиха из глубин.Прядёт сети, из которых нет выхода."
            },

            new Character
            {
                Id = 11,
                Name = "Саруман",
                Class = "Тёмный маг",
                Age = 2018,
                Description =  "Павший волшебник.Променял мудрость на власть и предал своих."
            },

            new Character
            {
                Id = 12,
                Name = "Орк-вождь",
                Class = "Воин",
                Age = 34,
                Description =  "Громила с ржавым тесаком.Груб, жесток и всегда голоден."
            }
        };
    }
}