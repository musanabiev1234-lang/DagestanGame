namespace DagestanRoguelike.Game;

public static class GameData
{
    public static string GetRegionName(int stage) => stage switch
    {
        <= 3 => "Дербент и стены Нарын-Калы",
        <= 6 => "Сулакский каньон",
        <= 9 => "Туманный аул Гамсутль",
        _ => "Вершина Шалбуздага"
    };

    public static List<Skill> CreateStarterSkills() => new()
    {
        new Skill
        {
            Id = "dagger",
            Name = "Кинжальный выпад",
            Icon = "🗡️",
            Description = "Наносит 8 урона",
            Cost = 1,
            Cooldown = 0
        },
        new Skill
        {
            Id = "burka",
            Name = "Укрыться буркой",
            Icon = "🛡️",
            Description = "Даёт 8 защиты на ход",
            Cost = 1,
            Cooldown = 0
        },
        new Skill
        {
            Id = "wrestle",
            Name = "Бросок борьбы",
            Icon = "🤼",
            Description = "11 урона и оглушение на 1 ход",
            Cost = 2,
            Cooldown = 3
        },
        new Skill
        {
            Id = "rush",
            Name = "Горный натиск",
            Icon = "⚡",
            Description = "Два быстрых удара по 6 урона",
            Cost = 2,
            Cooldown = 1
        },
        new Skill
        {
            Id = "spirit",
            Name = "Дух предков",
            Icon = "⛰️",
            Description = "Лечит 6 HP и даёт 5 защиты",
            Cost = 1,
            Cooldown = 2
        }
    };

    public static List<Relic> AllRelics() => new()
    {
        new Relic
        {
            Id = "kubachi_blade",
            Name = "Кубачинский клинок",
            Icon = "⚔️",
            Description = "+3 к урону всех атак"
        },
        new Relic
        {
            Id = "papakha",
            Name = "Папаха аксакала",
            Icon = "👑",
            Description = "+15 к макс. здоровью"
        },
        new Relic
        {
            Id = "tabasaran_amulet",
            Name = "Табасаранский оберег",
            Icon = "🧶",
            Description = "+4 защиты в начале каждого хода"
        },
        new Relic
        {
            Id = "untsukul_staff",
            Name = "Унцукульская трость",
            Icon = "🦯",
            Description = "+1 выносливости на первый ход боя"
        },
        new Relic
        {
            Id = "balkhar_jug",
            Name = "Балхарский кувшин",
            Icon = "🏺",
            Description = "+6 HP после каждой победы"
        },
        new Relic
        {
            Id = "eagle_claw",
            Name = "Коготь беркута",
            Icon = "🦅",
            Description = "25% шанс критического удара (x1.5)"
        }
    };

    public static Enemy CreateEnemy(int stage, bool isBoss)
    {
        if (isBoss && stage == 5)
        {
            return new Enemy
            {
                Name = "Каменный Тур Сулака",
                Title = "Босс каньона",
                Icon = "🐐",
                MaxHp = 78,
                Hp = 78,
                BaseDamage = 11,
                IsBoss = true
            };
        }

        if (isBoss)
        {
            return new Enemy
            {
                Name = "Древний Нарт Шалбуздага",
                Title = "Хранитель вершины",
                Icon = "🗿",
                MaxHp = 125,
                Hp = 125,
                BaseDamage = 15,
                IsBoss = true
            };
        }

        Enemy[] pool = stage switch
        {
            <= 3 => new[]
            {
                new Enemy { Name = "Степной волк", Title = "Ночной охотник", Icon = "🐺", MaxHp = 32, BaseDamage = 7 },
                new Enemy { Name = "Беркут-страж", Title = "Хозяин скал", Icon = "🦅", MaxHp = 28, BaseDamage = 8 },
                new Enemy { Name = "Беглый наёмник", Title = "Разбойник тракта", Icon = "🥷", MaxHp = 36, BaseDamage = 7 }
            },
            <= 6 => new[]
            {
                new Enemy { Name = "Горный кабан", Title = "Ярость ущелья", Icon = "🐗", MaxHp = 48, BaseDamage = 10 },
                new Enemy { Name = "Каменный голем", Title = "Обвал каньона", Icon = "🪨", MaxHp = 54, BaseDamage = 9 },
                new Enemy { Name = "Дикий рысь", Title = "Тень скал", Icon = "🐆", MaxHp = 44, BaseDamage = 11 }
            },
            _ => new[]
            {
                new Enemy { Name = "Дух башни Гамсутля", Title = "Эхо веков", Icon = "👻", MaxHp = 64, BaseDamage = 13 },
                new Enemy { Name = "Снежный барс", Title = "Призрак хребта", Icon = "❄️", MaxHp = 60, BaseDamage = 14 },
                new Enemy { Name = "Железный страж", Title = "Воин древнего аула", Icon = "🛡️", MaxHp = 72, BaseDamage = 12 }
            }
        };

        var template = pool[Random.Shared.Next(pool.Length)];
        template.Hp = template.MaxHp;
        return template;
    }

    public static GameEvent GetRandomEvent()
    {
        var events = new List<GameEvent>
        {
            new()
            {
                Title = "Старик у горного родника",
                Icon = "⛲",
                Description = "У ледяного источника сидит аксакал и предлагает разделить с ним дорогу и беседу.",
                Options = new()
                {
                    new EventOption
                    {
                        Text = "Помочь донести кувшин до аула (-8 HP, получить реликвию)",
                        ResultLog = "В благодарность старик вручил тебе семейный оберег!",
                        HpDelta = -8,
                        GiveRelic = true
                    },
                    new EventOption
                    {
                        Text = "Выпить родниковой воды (+14 HP и +1 чай)",
                        ResultLog = "Холодная вода мгновенно вернула силы.",
                        HpDelta = 14,
                        GiveTea = true
                    }
                }
            },
            new()
            {
                Title = "Заброшенная башня в Гамсутле",
                Icon = "🏰",
                Description = "Среди пустых каменных стен виднеется полузасыпанный сундук мастеров прошлого.",
                Options = new()
                {
                    new EventOption
                    {
                        Text = "Разобрать завал (-10 HP, +35 серебра и +2 к атаке)",
                        ResultLog = "Ты поранил руки о камни, но нашёл серебро и отличный оселок!",
                        HpDelta = -10,
                        SilverDelta = 35,
                        AttackDelta = 2
                    },
                    new EventOption
                    {
                        Text = "Осторожно осмотреть вход (+15 серебра)",
                        ResultLog = "Без лишнего риска удалось собрать немного старинных монет.",
                        SilverDelta = 15
                    }
                }
            },
            new()
            {
                Title = "Гостеприимный дом на перевале",
                Icon = "🍲",
                Description = "Из сакли на краю скалы тянет ароматом горячего хинкала и свежего чуду.",
                Options = new()
                {
                    new EventOption
                    {
                        Text = "Принять приглашение к столу (+20 HP и +1 хинкал в дорогу)",
                        ResultLog = "Хозяева накормили досыта и собрали узелок в дорогу!",
                        HpDelta = 20,
                        GiveKhinkal = true
                    },
                    new EventOption
                    {
                        Text = "Потренироваться во дворе с местными (+10 макс. HP)",
                        ResultLog = "Дружеский спарринг закалил твоё тело!",
                        MaxHpDelta = 10,
                        HpDelta = 10
                    }
                }
            },
            new()
            {
                Title = "Караван с Дербентского базара",
                Icon = "🐫",
                Description = "Купцы остановились переждать горный туман и предлагают обмен.",
                Options = new()
                {
                    new EventOption
                    {
                        Text = "Помочь починить повозку (+25 серебра и +1 чай)",
                        ResultLog = "Купцы щедро отблагодарили тебя за помощь.",
                        SilverDelta = 25,
                        GiveTea = true
                    },
                    new EventOption
                    {
                        Text = "Выменять древний артефакт (если рискнёшь, -20 серебра, реликвия)",
                        ResultLog = "Сделка удалась — необычная реликвия теперь твоя!",
                        SilverDelta = -20,
                        GiveRelic = true
                    }
                }
            }
        };

        return events[Random.Shared.Next(events.Count)];
    }
}
