using System.ComponentModel;
using System.Linq.Expressions;

namespace Program;

class FieldWithShips
{
  private int[,] field = new int[10, 10];
  private bool[,] shots = new bool[10, 10];
  private Ship[] ships = new Ship[10];
  private int shipsCnt = 0;

  public void Shoot(int fX, int fY)
  {
    if (shots[fX, fY]) return;
    if (!IsFree(fX, fY)) ships[field[fX, fY]].status -= 1;
    shots[fX, fY] = true;
  }

  public void WriteOneChar(int fX, int fY, bool cursorOn, bool IsLeftField)
  {
    if (IsLeftField)
    {
      if (IsFree(fX, fY))
      {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("□");
        return;
      }
      int ind = field[fX, fY];
      if (ships[ind].status == ships[ind].decks_cnt)
      {
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.Write("■");
        return;
      }
      if (shots[fX, fY])
      {
        if (ships[ind].status == 0)
        {
          Console.ForegroundColor = ConsoleColor.DarkRed;
          Console.Write("x");
          return;
        }
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("x");
        return;
      }
      Console.ForegroundColor = ConsoleColor.DarkYellow;
      Console.Write("■");
      return;
    }
    else
    {
      if (shots[fX, fY])
      {
        if (IsFree(fX, fY))
        {
          if (cursorOn) Console.ForegroundColor = ConsoleColor.DarkBlue;
          else Console.ForegroundColor = ConsoleColor.White;
          Console.Write("x");
          return;
        }
        
        if (cursorOn) Console.ForegroundColor = ConsoleColor.Magenta;
        int ind = field[fX, fY];
        if (ships[ind].status == 0)
        {
          if (!cursorOn) Console.ForegroundColor = ConsoleColor.DarkRed;
          Console.Write("x");
          return;
        }
        if (!cursorOn) Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("x");
        return;
      }
      else
      {
        if (cursorOn) Console.ForegroundColor = ConsoleColor.DarkBlue;
        else Console.ForegroundColor = ConsoleColor.White;
        Console.Write("□");
      }
    }
  }

  public bool IsFree(int fX, int fY)
  {
    return field[fX, fY] == -1;
  }

  private bool IsOnThisField(int fX, int fY)
  {
    if (fX < 0) return false;
    if (fX >= 10) return false;
    if (fY < 0) return false;
    if (fY >= 10) return false;
    return true;
  }

  private bool IsPossibleToAdd(Ship ship)
  {
    for (int x = ship.fX - 1; x < ship.fX + ship.width + 1; ++x)
    {
      for (int y = ship.fY - 1; y <= ship.fY + 1; ++y)
      {
        if (!IsOnThisField(x, y)) continue;
        if (field[x, y] != -1) return false;
      }
    }
    return true;
  }

  public bool AddShip(Ship ship)
  {
    if (!IsPossibleToAdd(ship)) return false;
    for (int i = 0; i < ship.width; ++i)
    {
      for (int j = 0; j < ship.height; ++j)
      {
        field[ship.fX + i, ship.fY + j] = shipsCnt;
        ship.status = ship.decks_cnt;
        ships[shipsCnt] = ship;
      }
    }
    ++shipsCnt;
    return true;
  }

  public FieldWithShips()
  {
    for (int x = 0; x < 10; ++x)
    {
      for (int y = 0; y < 10; ++y)
      {
        field[x, y] = -1;
      }
    }
  }
}
