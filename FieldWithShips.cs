namespace Program;

class FieldWithShips
{
  public int fieldStatus = 0;
  private int[,] field = new int[10, 10];
  private bool[,] shots = new bool[10, 10];
  private Ship[] ships = new Ship[10];
  public int shipsCnt = 0;

  public int Shoot(int fX, int fY)
  {
    if (fieldStatus == 0) return 2;
    if (shots[fX, fY]) return 1;
    if (!IsFree(fX, fY))
    {
      ships[field[fX, fY]].status -= 1;
      if (ships[field[fX, fY]].status == 0) ShipDrowned(ships[field[fX, fY]]);

      if (ships[field[fX, fY]].status == 0) --fieldStatus;

      shots[fX, fY] = true;

      if (fieldStatus == 0) return 2;
      return 1;
    }
    shots[fX, fY] = true;
    return 0;
  }

  private void ShipDrowned(Ship ship)
  {
    for (int x = ship.fX - 1; x < ship.fX + ship.width + 1; ++x)
    {
      for (int y = ship.fY - 1; y < ship.fY + ship.height + 1; ++y)
      {
        if (IsOnThisField(x, y)) shots[x, y] = true;
      }
    }
  }

  public void WriteOneChar(int fX, int fY, bool cursorOn, string mode)
  {
    if (mode == "placement")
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
      Console.ForegroundColor = ConsoleColor.DarkYellow;
      Console.Write("■");
      return;
    }
    else if (mode == "move" || mode == "endgame")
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
      else if (mode == "move")
      {
        if (cursorOn) Console.ForegroundColor = ConsoleColor.DarkBlue;
        else Console.ForegroundColor = ConsoleColor.White;
        Console.Write("□");
      }
      else if (mode == "endgame")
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
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write("■");
        return;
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
    ++fieldStatus;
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
