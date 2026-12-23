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

    public bool CombatWon { get; private set; }
    public string VictorySummary { get; private set; } = "";

    public List<Skill> Skills { get; private set; } = new();
    public List<Relic> Relics { get; private set; } = new();
    public Enemy? CurrentEnemy { get; private set; }
    public List<PathOption> PathOptions { get; private set; } = new();
    public GameEvent? CurrentEvent { get; private set; }
    public string? EventOutcome { get; private set; }
    public List<ShopItem> ShopItems { get; private set; } = new();
    public List<string> Log { get; private set; } = new();

    private readonly List<GameEffect> _pendingEffects = new();

    public string RegionName => GameData.GetRegionName(Stage);
    public bool HasRelic(string id) => Relics.Any(r => r.Id == id);
    public int TotalAttackBonus => AttackBonus + (HasRelic("kubachi_blade") ? 3 : 0);

    public List<GameEffect> ConsumeEffects()
    {
        var copy = new List<GameEffect>(_pendingEffects);
        _pendingEffects.Clear();
        return copy;
    }

    private void Emit(EffectType type, EffectTarget target = EffectTarget.None, string? popup = null)
    {
        _pendingEffects.Add(new GameEffect { Type = type, Target = target, PopupText = popup });
    }

    public string GetSkillDescription(Skill skill)
    {
        int atk = TotalAttackBonus;
        int def = DefenseBonus;
        return skill.Id switch
        {
            "dagger" => $"Наносит {8 + atk} урона",
            "burka" => $"Даёт {8 + def} защиты на ход",
            "wrestle" => $"{11 + atk} урона и оглушение (КД: {skill.Cooldown})",
            "rush" => $"Два удара по {6 + atk} урона",
            "spirit" => $"Лечит 6 HP и +{5 + def} защиты",
            _ => skill.Description
        };
    }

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
        CombatWon = false;
        VictorySummary = "";
        Skills = GameData.CreateStarterSkills();
        Relics.Clear();
        Log.Clear();
        CurrentEnemy = null;
        EventOutcome = null;

        Emit(EffectType.Buff);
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

        PathOptions.AddRange(extras.OrderBy(_ => Random.Shared.Next()).Take(2));
    }

    public void ChoosePath(PathOption option)
    {
        Log.Clear();
        Emit(EffectType.Click);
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
        CombatWon = false;
        VictorySummary = "";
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
        if (Screen != GameScreen.Combat || CurrentEnemy is null || CombatWon) return;
        if (Energy < skill.Cost || skill.CurrentCooldown > 0) return;

        Energy -= skill.Cost;
        skill.CurrentCooldown = skill.Cooldown;

        int bonusAtk = TotalAttackBonus;

        switch (skill.Id)
        {
            case "dagger":
                DealDamageToEnemy(8 + bonusAtk, "Кинжальный выпад", isSlam: false);
                break;

            case "burka":
                int blk = 8 + DefenseBonus;
                PlayerBlock += blk;
                Emit(EffectType.Block, EffectTarget.Player, $"+{blk} 🛡️");
                AddLog($"Ты укрылся буркой: +{blk} защиты.");
                break;

            case "wrestle":
                DealDamageToEnemy(11 + bonusAtk, "Бросок борьбы", isSlam: true);
                if (CurrentEnemy.Hp > 0)
                {
                    CurrentEnemy.Stunned = true;
                    Emit(EffectType.Slam, EffectTarget.Enemy, "💫 ОГЛУШЁН");
                    AddLog($"💫 {CurrentEnemy.Name} оглушён и пропустит следующий ход!");
                }
                break;

            case "rush":
                DealDamageToEnemy(6 + bonusAtk, "Горный натиск (1)", isSlam: false);
                if (CurrentEnemy.Hp > 0)
                    DealDamageToEnemy(6 + bonusAtk, "Горный натиск (2)", isSlam: false);
                break;

            case "spirit":
                HealPlayer(6);
                int spBlock = 5 + DefenseBonus;
                PlayerBlock += spBlock;
                Emit(EffectType.Heal, EffectTarget.Player, $"+6 ❤️ +{spBlock} 🛡️");
                AddLog($"Дух предков: +6 HP и +{spBlock} защиты.");
                break;
        }

        if (CurrentEnemy.Hp <= 0)
        {
            WinCombat();
        }
    }

    private void DealDamageToEnemy(int rawDamage, string source, bool isSlam)
    {
        if (CurrentEnemy is null) return;

        bool isCrit = HasRelic("eagle_claw") && Random.Shared.Next(100) < 25;
        int dmg = isCrit ? (int)(rawDamage * 1.5) : rawDamage;

        int absorbed = Math.Min(CurrentEnemy.Block, dmg);
        CurrentEnemy.Block -= absorbed;
        int hpDmg = dmg - absorbed;
        CurrentEnemy.Hp = Math.Max(0, CurrentEnemy.Hp - hpDmg);

        var fxType = isCrit ? EffectType.CritSlash : (isSlam ? EffectType.Slam : EffectType.Slash);
        string popup = isCrit ? $"💥 -{hpDmg} КРИТ!" : (hpDmg > 0 ? $"-{hpDmg}" : "БЛОК");
        Emit(fxType, EffectTarget.Enemy, popup);

        string critText = isCrit ? " 💥КРИТ!" : "";
        AddLog($"{source}: -{hpDmg} HP врагу{critText}" + (absorbed > 0 ? $" (блок {absorbed})" : ""));
    }

    public void UseKhinkal()
    {
        if (KhinkalCount <= 0 || PlayerHp >= PlayerMaxHp) return;
        KhinkalCount--;
        HealPlayer(25);
        Emit(EffectType.Heal, EffectTarget.Player, "+25 ❤️");
        AddLog("🍲 Горячий хинкал восстановил 25 HP!");
    }

    public void UseTea()
    {
        if (TeaCount <= 0 || Screen != GameScreen.Combat || CombatWon) return;
        TeaCount--;
        Energy += 2;
        Emit(EffectType.Buff, EffectTarget.Player, "+2 ⚡");
        AddLog("🍵 Чай с чабрецом дал +2 выносливости!");
    }

    public void EndTurn()
    {
        if (Screen != GameScreen.Combat || CurrentEnemy is null || CombatWon) return;

        CurrentEnemy.Block = 0;

        if (CurrentEnemy.Stunned)
        {
            CurrentEnemy.Stunned = false;
            Emit(EffectType.Click, EffectTarget.Enemy, "Очухался");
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
                    Emit(EffectType.EnemyDefend, EffectTarget.Enemy, $"+{CurrentEnemy.IntentValue} 🛡️");
                    AddLog($"🛡️ {CurrentEnemy.Name} укрепляет защиту (+{CurrentEnemy.IntentValue}).");
                    break;
                case EnemyIntentType.Buff:
                    CurrentEnemy.BonusDamage += CurrentEnemy.IntentValue;
                    Emit(EffectType.EnemyBuff, EffectTarget.Enemy, $"+{CurrentEnemy.IntentValue} ⚔️");
                    AddLog($"💪 {CurrentEnemy.Name} впадает в ярость (+{CurrentEnemy.IntentValue} к атаке)!");
                    break;
            }
        }

        if (PlayerHp <= 0)
        {
            Emit(EffectType.GameOver);
            Screen = GameScreen.GameOver;
            return;
        }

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

        if (hpDmg > 0)
            Emit(EffectType.PlayerDamage, EffectTarget.Player, $"-{hpDmg} ❤️");
        else
            Emit(EffectType.Block, EffectTarget.Player, "ОТБИТО 🛡️");

        AddLog($"💥 Враг бьёт на {dmg}: потеряно {hpDmg} HP" + (absorbed > 0 ? $" (бурка сняла {absorbed})" : ""));
    }

    private void WinCombat()
    {
        if (CurrentEnemy is null) return;

        CombatWon = true;
        int rewardSilver = CurrentEnemy.IsBoss ? 45 : 18 + Stage * 2;
        Silver += rewardSilver;
        var summaryParts = new List<string> { $"+{rewardSilver} серебра" };

        if (HasRelic("balkhar_jug"))
        {
            HealPlayer(6);
            summaryParts.Add("+6 HP (Балхарский кувшин)");
        }

        if (CurrentEnemy.IsBoss || Random.Shared.Next(100) < 35)
        {
            string relicMsg = GrantRandomRelic();
            summaryParts.Add(relicMsg);
        }

        VictorySummary = string.Join(" • ", summaryParts);
        AddLog($"🏆 Победа над {CurrentEnemy.Name}! {VictorySummary}");
        Emit(EffectType.Victory);
    }

    public void ClaimCombatReward()
    {
        if (!CombatWon) return;
        Emit(EffectType.Coin);
        CombatWon = false;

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
        Emit(EffectType.Heal);
        AddLog($"🏕️ Отдых у очага восстановил {heal} HP.");
        AdvanceStage();
    }

    public void CampSharpen()
    {
        AttackBonus += 2;
        Emit(EffectType.Buff);
        AddLog("🔥 Клинок заточен: +2 ко всем атакам навсегда!");
        AdvanceStage();
    }

    public void CampBrewTea()
    {
        TeaCount++;
        KhinkalCount++;
        Emit(EffectType.Coin);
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
        Emit(EffectType.Coin);

        switch (item.Id)
        {
            case "khinkal": KhinkalCount++; break;
            case "tea": TeaCount++; break;
            case "atk": AttackBonus += 2; break;
            case "def": DefenseBonus += 2; break;
            case "relic": GrantRandomRelic(); break;
        }
    }

    public void LeaveShop()
    {
        Emit(EffectType.Click);
        AdvanceStage();
    }

    public void ResolveEventOption(EventOption option)
    {
        if (option.SilverDelta < 0 && Silver < Math.Abs(option.SilverDelta))
        {
            EventOutcome = "Недостаточно серебра для этой сделки.";
            Emit(EffectType.Click);
            return;
        }

        Silver += option.SilverDelta;
        PlayerMaxHp += option.MaxHpDelta;
        AttackBonus += option.AttackDelta;

        if (option.HpDelta > 0)
        {
            HealPlayer(option.HpDelta);
            Emit(EffectType.Heal);
        }
        else if (option.HpDelta < 0)
        {
            PlayerHp = Math.Max(1, PlayerHp + option.HpDelta);
            Emit(EffectType.PlayerDamage);
        }
        else
        {
            Emit(EffectType.Coin);
        }

        if (option.GiveKhinkal) KhinkalCount++;
        if (option.GiveTea) TeaCount++;

        EventOutcome = option.ResultLog;

        if (option.GiveRelic)
        {
            string relicMsg = GrantRandomRelic();
            EventOutcome += " " + relicMsg;
        }
    }

    public void FinishEvent()
    {
        Emit(EffectType.Click);
        AdvanceStage();
    }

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
            string msg = "Все реликвии собраны (+25 серебра)";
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

        string text = $"✨ {relic.Icon} {relic.Name}";
        AddLog($"Получена реликвия: {relic.Icon} {relic.Name} ({relic.Description})!");
        return text;
    }

    private void HealPlayer(int amount)
    {
        PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + amount);
    }

    private void AddLog(string message)
    {
        Log.Insert(0, message);
        if (Log.Count > 4) Log.RemoveAt(Log.Count - 1);
    }
}
