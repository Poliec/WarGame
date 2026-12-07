namespace WarGame.ConsoleApp;

// Расы персонажей. Пассивный навык зависит от расы:
// Human - быстрее передвигается (2 клетки за ход)
// Ork   - восстанавливает 5% максимума HP после каждого своего действия
// Tau   - дальность атаки выше
public enum Race { Human, Ork, Tau }

public class Figure
{
    public Race Race { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public bool IsPlayer { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Range { get; set; }
    public int Damage { get; set; }
    public int Speed { get; set; } // сколько клеток проходит за один ход
    public char Symbol { get; set; }
    public ConsoleColor Color { get; set; }

    // Временные усиления с подборок на поле. Снимаются при смерти и в конце раунда
    public bool AttackBuff { get; set; } // +50% к урону
    public bool ArmorBuff { get; set; }  // +50% к броне (входящий урон режется вдвое)

    public Figure(Race race, int x, int y, bool isPlayer)
    {
        X = x;
        Y = y;
        Race = race;
        IsPlayer = isPlayer;
        // оба бойца чёрные - расы отличаются только формой фигуры,
        // чтобы цвета не путались с цветными подборками на поле
        Color = ConsoleColor.Black;
        switch (race)
        {
            case Race.Human:
                Symbol = '◆';
                MaxHP = 100;
                Damage = 20;
                Range = 2;
                Speed = 2; // пассивка: быстрое передвижение
                break;
            case Race.Ork:
                Symbol = '▲';
                MaxHP = 100;
                Damage = 20;
                Range = 2;
                Speed = 1; // пассивка: регенерация 5% макс HP за ход
                break;
            case Race.Tau:
                Symbol = '■';
                MaxHP = 100;
                Damage = 20;
                Range = 4; // пассивка: повышенная дальность атаки
                Speed = 1;
                break;
        }
        HP = MaxHP;
    }

    public string RaceName()
    {
        switch (Race)
        {
            case Race.Human: return "Человек";
            case Race.Ork: return "Орк";
            case Race.Tau: return "Тау";
            default: return "?";
        }
    }

    public bool IsAlive()
    {
        return HP > 0;
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0)
        {
            HP = 0;
        }
    }

    // Урон с учётом синего усиления (+50%)
    public int EffectiveDamage()
    {
        if (AttackBuff)
        {
            return Damage * 3 / 2;
        }
        return Damage;
    }

    // Броня в процентах: розовое усиление даёт +50%
    public int ArmorPercent()
    {
        if (ArmorBuff)
        {
            return 50;
        }
        return 0;
    }

    // Входящий урон с учётом розовой брони (+50% брони = урон режется вдвое)
    public void ReceiveAttack(int damage)
    {
        if (ArmorBuff)
        {
            damage /= 2;
        }
        TakeDamage(damage);
    }

    // Зелёная хилка: +50 HP, но не больше максимума
    public void Heal(int amount)
    {
        HP += amount;
        if (HP > MaxHP)
        {
            HP = MaxHP;
        }
    }

    // Пассивка орка: после каждого своего действия восстанавливает 5% максимума HP
    public void Regenerate()
    {
        if (Race == Race.Ork && IsAlive())
        {
            Heal(MaxHP * 5 / 100);
        }
    }

    // Полный сброс при возрождении: HP до максимума, усиления сняты
    public void Respawn()
    {
        HP = MaxHP;
        AttackBuff = false;
        ArmorBuff = false;
    }
}
