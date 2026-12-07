namespace WarGame.ConsoleApp;

// Подборки на поле: появляются в случайном месте в случайный момент матча
public enum PickupType
{
    Heal,        // зелёный кружок: +50 HP
    AttackBoost, // синий кружок: +50% к урону активной атаки
    ArmorBoost   // розовый кружок: +50% к броне
}

public class Pickup
{
    public int X { get; set; }
    public int Y { get; set; }
    public PickupType Type { get; set; }

    public Pickup(PickupType type, int x, int y)
    {
        Type = type;
        X = x;
        Y = y;
    }

    public char Symbol()
    {
        return '●';
    }

    public ConsoleColor Color()
    {
        switch (Type)
        {
            case PickupType.Heal: return ConsoleColor.Green;
            case PickupType.AttackBoost: return ConsoleColor.Blue;
            case PickupType.ArmorBoost: return ConsoleColor.Magenta;
            default: return ConsoleColor.White;
        }
    }

    // Применить эффект подборки к фигуре, которая на него наступила
    public void Apply(Figure f)
    {
        switch (Type)
        {
            case PickupType.Heal:
                f.Heal(50);
                break;
            case PickupType.AttackBoost:
                f.AttackBuff = true;
                break;
            case PickupType.ArmorBoost:
                f.ArmorBuff = true;
                break;
        }
    }
}
