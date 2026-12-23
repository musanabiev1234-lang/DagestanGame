namespace DagestanRoguelike.Game;

public enum GameScreen
{
    Title,
    MapChoice,
    Combat,
    Camp,
    Shop,
    Event,
    Victory,
    GameOver
}

public enum NodeType
{
    Combat,
    Camp,
    Shop,
    Event,
    Boss
}

public enum EnemyIntentType
{
    Attack,
    HeavyAttack,
    Defend,
    Buff
}

public enum EffectType
{
    Click,
    Slash,
    CritSlash,
    Slam,
    Block,
    PlayerDamage,
    EnemyDefend,
    EnemyBuff,
    Heal,
    Buff,
    Coin,
    Victory,
    GameOver
}

public enum EffectTarget
{
    None,
    Enemy,
    Player
}

public class GameEffect
{
    public EffectType Type { get; set; }
    public EffectTarget Target { get; set; } = EffectTarget.None;
    public string? PopupText { get; set; }
}

public class Skill
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public int Cost { get; set; }
    public int Cooldown { get; set; }
    public int CurrentCooldown { get; set; }
}

public class Relic
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
}

public class Enemy
{
    public string Name { get; set; } = "";
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
    public int MaxHp { get; set; }
    public int Hp { get; set; }
    public int Block { get; set; }
    public int BaseDamage { get; set; }
    public int BonusDamage { get; set; }
    public bool IsBoss { get; set; }
    public bool Stunned { get; set; }
    public EnemyIntentType IntentType { get; set; }
    public int IntentValue { get; set; }
}

public class PathOption
{
    public NodeType Type { get; set; }
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
}

public class EventOption
{
    public string Text { get; set; } = "";
    public string ResultLog { get; set; } = "";
    public int HpDelta { get; set; }
    public int MaxHpDelta { get; set; }
    public int SilverDelta { get; set; }
    public int AttackDelta { get; set; }
    public bool GiveRelic { get; set; }
    public bool GiveKhinkal { get; set; }
    public bool GiveTea { get; set; }
}

public class GameEvent
{
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public List<EventOption> Options { get; set; } = new();
}

public class ShopItem
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public int Price { get; set; }
    public bool Sold { get; set; }
}
