namespace DagestanRoguelike.Game;

public class GameEngine
{
    public GameScreen Screen { get; private set; } = GameScreen.Title;
    public int Stage { get; private set; } = 1;
    public int MaxStage => 10;

    public int PlayerMaxHp { get; private set; } = 65;
    public int PlayerHp { get; private set; } = 65;
    public int PlayerBlock { get; private set; }
    public int MaxEnergy { get; private set; } = 3;
    public int Energy { get; private set; } = 3;
    public int Silver { get; private set; } = 25;
    public int AttackBonus { get; private set; }
    public int DefenseBonus { get; private set; }
    public int KhinkalCount { get; private set; } = 1;
    public int TeaCount { get; private set; } = 1;

    public List<Skill> Skills { get; private set; } = new();
    public List<Relic> Relics { get; private set; } = new();
    public Enemy? CurrentEnemy { get; private set; }
    public List<PathOption> PathOptions { get; private set; } = new();
    public GameEvent? CurrentEvent { get; private set; }
    public string? EventOutcome { get; private set; }
    public List<ShopItem> ShopItems { get; private set; } = new();
    public List<string> Log { get; private set; } = new();

    public string RegionName => GameData.GetRegionName(Stage);
    public bool HasRelic(string id) => Relics.Any(r => r.Id == id);

    public void StartNewRun()
    {
        Stage = 1;
        PlayerMaxHp = 65;
        PlayerHp = 65;
        PlayerBlock = 0;
        MaxEnergy = 3;
        Energy = 3;
        Silver = 25;
        AttackBonus = 0;
        DefenseBonus = 0;
        KhinkalCount = 1;
        TeaCount = 1;
        Skills = GameData.CreateStarterSkills();
        Relics.Clear();
        Log.Clear();
        CurrentEnemy = null;
        EventOutcome = null;

        AddLog("Твой путь начинается у древних стен Дербента.");
        GeneratePathOptions();
        Screen = GameScreen.MapChoice;
    }

    public void GeneratePathOptions()
    {
        PathOptions.Clear();

        if (Stage == 5 || Stage == MaxStage)
        {
            PathOptions.Add(new PathOption
            {
                Type = NodeType.Boss,
                Icon = "👹",
                Title = Stage == 5 ? "Босс Сулакского каньона" : "Вершина Шалбуздага (Финал)",
                Description = "Решающая схватка этапа. Гарантированная реликвия за победу."
            });
            return;
        }

        PathOptions.Add(new PathOption
        {
            Type = NodeType.Combat,
            Icon = "⚔️",
            Title = "Опасная тропа",
            Description = "Схватка с противником. Награда: серебро и шанс найти реликвию."
        });

        var extras = new List<PathOption>
        {
            new()
            {
                Type = NodeType.Event,
                Icon = "❓",
                Title = "Незнакомый перевал",
                Description = "Случайная встреча в горах. Может принести удачу или испытание."
            },
            new()
            {
                Type = NodeType.Camp,
                Icon = "🏕️",
                Title = "Привал в ауле",
                Description = "Восстановить силы у очага или заточить клинок."
            },
            new()
            {
                Type = NodeType.Shop,
                Icon = "🏺",
                Title = "Кубачинский базар",
                Description = "Потратить серебро на припасы, улучшения и реликвии."
            }
        };

        // Берём 2 случайных дополнительных пути
        var picked = extras.OrderBy(_ => Random.Shared.Next()).Take(2);
        PathOptions.AddRange(picked);
    }

    public void ChoosePath(PathOption option)
    {
        Log.Clear();
        switch (option.Type)
        {
            case NodeType.Combat:
                StartCombat(false);
                break;
            case NodeType.Boss:
                StartCombat(true);
                break;
            case NodeType.Camp:
                Screen = GameScreen.Camp;
                break;
            case NodeType.Shop:
                OpenShop();
                break;
            case NodeType.Event:
                CurrentEvent = GameData.GetRandomEvent();
                EventOutcome = null;
                Screen = GameScreen.Event;
                break;
        }
    }

    private void StartCombat(bool isBoss)
    {
        CurrentEnemy = GameData.CreateEnemy(Stage, isBoss);
        foreach (var s in Skills) s.CurrentCooldown = 0;

        PlayerBlock = HasRelic("tabasaran_amulet") ? 4 : 0;
        Energy = MaxEnergy + (HasRelic("untsukul_staff") ? 1 : 0);

        RollEnemyIntent();
        AddLog($"На тропе появился враг: {CurrentEnemy.Name}!");
        if (HasRelic("untsukul_staff"))
            AddLog("Унцукульская трость даёт +1 выносливости на первый ход!");

        Screen = GameScreen.Combat;
    }

    private void RollEnemyIntent()
    {
        if (CurrentEnemy is null) return;

        int roll = Random.Shared.Next(100);
        int dmg = CurrentEnemy.BaseDamage + CurrentEnemy.BonusDamage;

        if (roll < 50)
        {
            CurrentEnemy.IntentType = EnemyIntentType.Attack;
            CurrentEnemy.IntentValue = dmg;
        }
        else if (roll < 72)
        {
            CurrentEnemy.IntentType = EnemyIntentType.HeavyAttack;
            CurrentEnemy.IntentValue = (int)(dmg * 1.45);
        }
        else if (roll < 88)
        {
            CurrentEnemy.IntentType = EnemyIntentType.Defend;
            CurrentEnemy.IntentValue = 8 + Stage;
        }
        else
        {
            CurrentEnemy.IntentType = EnemyIntentType.Buff;
            CurrentEnemy.IntentValue = 2;
        }
    }

    public void UseSkill(Skill skill)
    {
        if (Screen != GameScreen.Combat || CurrentEnemy is null) return;
        if (Energy < skill.Cost || skill.CurrentCooldown > 0) return;

        Energy -= skill.Cost;
        skill.CurrentCooldown = skill.Cooldown;

        int bonusAtk = AttackBonus + (HasRelic("kubachi_blade") ? 3 : 0);

        switch (skill.Id)
        {
            case "dagger":
                DealDamageToEnemy(8 + bonusAtk, "Кинжальный выпад");
                break;

            case "burka":
                int blk = 8 + DefenseBonus;
                PlayerBlock += blk;
                AddLog($"Ты укрылся буркой: +{blk} защиты.");
                break;

            case "wrestle":
                DealDamageToEnemy(11 + bonusAtk, "Бросок вольной борьбы");
                if (CurrentEnemy.Hp > 0)
                {
                    CurrentEnemy.Stunned = true;
                    AddLog($"💫 {CurrentEnemy.Name} оглушён и пропустит следующий ход!");
                }
                break;

            case "rush":
                DealDamageToEnemy(6 + bonusAtk, "Горный натиск (удар 1)");
                if (CurrentEnemy.Hp > 0)
                    DealDamageToEnemy(6 + bonusAtk, "Горный натиск (удар 2)");
                break;

            case "spirit":
                HealPlayer(6);
                int spBlock = 5 + DefenseBonus;
                PlayerBlock += spBlock;
                AddLog($"Дух предков: +6 HP и +{spBlock} защиты.");
                break;
        }

        if (CurrentEnemy.Hp <= 0)
        {
            WinCombat();
        }
    }

    private void DealDamageToEnemy(int rawDamage, string source)
    {
        if (CurrentEnemy is null) return;

        bool isCrit = HasRelic("eagle_claw") && Random.Shared.Next(100) < 25;
        int dmg = isCrit ? (int)(rawDamage * 1.5) : rawDamage;

        int absorbed = Math.Min(CurrentEnemy.Block, dmg);
        CurrentEnemy.Block -= absorbed;
        int hpDmg = dmg - absorbed;
        CurrentEnemy.Hp = Math.Max(0, CurrentEnemy.Hp - hpDmg);

        string critText = isCrit ? " 💥КРИТ!" : "";
        AddLog($"{source}: -{hpDmg} HP врагу{critText}" + (absorbed > 0 ? $" (заблокировано {absorbed})" : ""));
    }

    public void UseKhinkal()
    {
        if (KhinkalCount <= 0 || PlayerHp >= PlayerMaxHp) return;
        KhinkalCount--;
        HealPlayer(25);
        AddLog("🍲 Горячий хинкал восстановил 25 HP!");
    }

    public void UseTea()
    {
        if (TeaCount <= 0 || Screen != GameScreen.Combat) return;
        TeaCount--;
        Energy += 2;
        AddLog("🍵 Чай с чабрецом дал +2 выносливости!");
    }

    public void EndTurn()
    {
        if (Screen != GameScreen.Combat || CurrentEnemy is null) return;

        CurrentEnemy.Block = 0;

        if (CurrentEnemy.Stunned)
        {
            CurrentEnemy.Stunned = false;
            AddLog($"💫 {CurrentEnemy.Name} приходит в себя после броска и пропускает ход.");
        }
        else
        {
            switch (CurrentEnemy.IntentType)
            {
                case EnemyIntentType.Attack:
                case EnemyIntentType.HeavyAttack:
                    DamagePlayer(CurrentEnemy.IntentValue);
                    break;
                case EnemyIntentType.Defend:
                    CurrentEnemy.Block += CurrentEnemy.IntentValue;
                    AddLog($"🛡️ {CurrentEnemy.Name} укрепляет защиту (+{CurrentEnemy.IntentValue}).");
                    break;
                case EnemyIntentType.Buff:
                    CurrentEnemy.BonusDamage += CurrentEnemy.IntentValue;
                    AddLog($"💪 {CurrentEnemy.Name} впадает в ярость (+{CurrentEnemy.IntentValue} к атаке)!");
                    break;
            }
        }

        if (PlayerHp <= 0)
        {
            Screen = GameScreen.GameOver;
            return;
        }

        // Новый ход игрока
        PlayerBlock = HasRelic("tabasaran_amulet") ? 4 : 0;
        Energy = MaxEnergy;
        foreach (var s in Skills)
        {
            if (s.CurrentCooldown > 0) s.CurrentCooldown--;
        }

        RollEnemyIntent();
    }

    private void DamagePlayer(int dmg)
    {
        int absorbed = Math.Min(PlayerBlock, dmg);
        PlayerBlock -= absorbed;
        int hpDmg = dmg - absorbed;
        PlayerHp = Math.Max(0, PlayerHp - hpDmg);

        AddLog($"💥 Враг бьёт на {dmg}: потеряно {hpDmg} HP" + (absorbed > 0 ? $" (бурка сняла {absorbed})" : ""));
    }

    private void WinCombat()
    {
        if (CurrentEnemy is null) return;

        int rewardSilver = CurrentEnemy.IsBoss ? 45 : 18 + Stage * 2;
        Silver += rewardSilver;
        AddLog($"🏆 Победа над {CurrentEnemy.Name}! Получено +{rewardSilver} серебра.");

        if (HasRelic("balkhar_jug"))
        {
            HealPlayer(6);
            AddLog("🏺 Балхарский кувшин восстановил 6 HP.");
        }

        if (CurrentEnemy.IsBoss || Random.Shared.Next(100) < 35)
        {
            GrantRandomRelic();
        }

        if (Stage >= MaxStage)
        {
            Screen = GameScreen.Victory;
            return;
        }

        AdvanceStage();
    }

    public void CampRest()
    {
        int heal = (int)(PlayerMaxHp * 0.4);
        HealPlayer(heal);
        AddLog($"🏕️ Отдых у очага восстановил {heal} HP.");
        AdvanceStage();
    }

    public void CampSharpen()
    {
        AttackBonus += 2;
        AddLog("🔥 Клинок заточен: +2 ко всем атакам навсегда!");
        AdvanceStage();
    }

    public void CampBrewTea()
    {
        TeaCount++;
        KhinkalCount++;
        AddLog("🍵 Хозяева собрали в дорогу хинкал и травяной чай.");
        AdvanceStage();
    }

    private void OpenShop()
    {
        ShopItems = new List<ShopItem>
        {
            new() { Id = "khinkal", Name = "Порция хинкала", Icon = "🍲", Description = "Восстанавливает 25 HP", Price = 18 },
            new() { Id = "tea", Name = "Чай с чабрецом", Icon = "🍵", Description = "+2 выносливости в бою", Price = 15 },
            new() { Id = "atk", Name = "Кубачинская заточка", Icon = "⚔️", Description = "+2 к атаке навсегда", Price = 30 },
            new() { Id = "def", Name = "Войлочная подкладка", Icon = "🛡️", Description = "+2 к защите навсегда", Price = 28 },
            new() { Id = "relic", Name = "Сундук с реликвией", Icon = "🎁", Description = "Случайный артефакт гор", Price = 45 }
        };
        Screen = GameScreen.Shop;
    }

    public void BuyShopItem(ShopItem item)
    {
        if (item.Sold || Silver < item.Price) return;

        Silver -= item.Price;
        item.Sold = true;

        switch (item.Id)
        {
            case "khinkal": KhinkalCount++; break;
            case "tea": TeaCount++; break;
            case "atk": AttackBonus += 2; break;
            case "def": DefenseBonus += 2; break;
            case "relic": GrantRandomRelic(); break;
        }
    }

    public void LeaveShop() => AdvanceStage();

    public void ResolveEventOption(EventOption option)
    {
        if (option.SilverDelta < 0 && Silver < Math.Abs(option.SilverDelta))
        {
            EventOutcome = "Недостаточно серебра для этой сделки.";
            return;
        }

        Silver += option.SilverDelta;
        PlayerMaxHp += option.MaxHpDelta;
        AttackBonus += option.AttackDelta;

        if (option.HpDelta > 0) HealPlayer(option.HpDelta);
        else if (option.HpDelta < 0) PlayerHp = Math.Max(1, PlayerHp + option.HpDelta);

        if (option.GiveKhinkal) KhinkalCount++;
        if (option.GiveTea) TeaCount++;

        EventOutcome = option.ResultLog;

        if (option.GiveRelic)
        {
            string relicMsg = GrantRandomRelic();
            EventOutcome += " " + relicMsg;
        }
    }

    public void FinishEvent() => AdvanceStage();

    private void AdvanceStage()
    {
        Stage++;
        GeneratePathOptions();
        Screen = GameScreen.MapChoice;
    }

    private string GrantRandomRelic()
    {
        var owned = Relics.Select(r => r.Id).ToHashSet();
        var pool = GameData.AllRelics().Where(r => !owned.Contains(r.Id)).ToList();

        if (pool.Count == 0)
        {
            Silver += 25;
            string msg = "Все реликвии уже собраны! Вместо этого найдено +25 серебра.";
            AddLog(msg);
            return msg;
        }

        var relic = pool[Random.Shared.Next(pool.Count)];
        Relics.Add(relic);

        if (relic.Id == "papakha")
        {
            PlayerMaxHp += 15;
            PlayerHp += 15;
        }

        string text = $"✨ Получена реликвия: {relic.Icon} {relic.Name} ({relic.Description})!";
        AddLog(text);
        return text;
    }

    private void HealPlayer(int amount)
    {
        PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + amount);
    }

    private void AddLog(string message)
    {
        Log.Insert(0, message);
        if (Log.Count > 5) Log.RemoveAt(Log.Count - 1);
    }
}
