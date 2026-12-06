namespace WarGame.ConsoleApp;

public enum FigureType {Blue, Green, Magenta}
public class Figure
{
    public FigureType Type {get; set;}
    public int X {get; set;}
    public int Y {get; set;}
    public bool IsPlayer {get; set;}
    public int HP {get; set;}
    public int Range {get; set;}
    public int Damage {get; set;}
    public char Symbol {get; set;}
    public ConsoleColor Color {get; set;}

    public Figure(FigureType type, int x, int y, bool isPlayer)
    {
        X = x;
        Y = y;
        Type = type;
        IsPlayer = isPlayer;
        switch (type)
        {
            case FigureType.Blue:
                Color = ConsoleColor.Blue;
                Symbol = '\u25A0';
                HP = 60;
                Damage = 20;
                Range = 3;
                break;
            case FigureType.Green:
                Color = ConsoleColor.Green;
                Symbol = '\u25B2';
                HP = 100;
                Damage = 15;
                Range = 1;
                break;
            case FigureType.Magenta:
                Color = ConsoleColor.Magenta;
                Symbol = '\u25C6';
                HP = 80;
                Damage = 30;
                Range = 1;
                break;
        }
    }

    public bool IsAlive()
    {
        if (HP > 0)
        {
            return true;
        }
        return false;
    }
    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0)
        {
            HP = 0;
            return;
        }
    }
}

