namespace Program;

class Program
{
  static int paddingX = 10;
  static int paddingY = 2;
  static int offset = 40;

  static int myCursorX = 0;
  static int myCursorY = 0;

  static int opponentCursorX = 0;
  static int opponentCursorY = 0;

  static void AddX(int k)
  {
    if (myCursorX + k >= 0 && myCursorX + k < 10) myCursorX += k;
  }

  static void AddY(int k)
  {
    if (myCursorY + k >= 0 && myCursorY + k < 10) myCursorY += k;
  }

  static void DrawCell(int x, int y, int padX, int padY, bool cursorOn,
    FieldWithShips shipField, string mode)
  {
    Console.SetCursorPosition(x, y);

    int fX = (x - padX) / 2;
    int fY = y - padY;
    shipField.WriteOneChar(fX, fY, cursorOn, mode);
  }

  static void DrawAxis(int x, int y, char symb)
  {
    Console.ForegroundColor = ConsoleColor.White;
    Console.SetCursorPosition(x, y);
    Console.Write(symb);
  }

  static bool IsOnField(int x, int y, int padX, int padY)
  {
    if (x % 2 == 1) return false;
    if (x < padX) return false;
    if (x >= padX + 2 * 10) return false;
    if (y < padY) return false;
    if (y >= padY + 10) return false;
    return true;
  }

  static char OnAxis(int x, int y, int padX, int padY)
  {
    if (y == padY - 1)
    {
      if (x % 2 == 0 && x >= padX && x <= padX + 18)
        return (Char)((x - padX) / 2 % 10 + 65);
      else return '\0';
    }
    if (x == padX - 2)
    {
      if (y >= padY && y < padY + 10) return (Char)((y - 1) % 10 + '0');
      else return '\0';
    }
    if (x == padX - 3 && y == padY + 9) return '1';
    return '\0';
  }

  static void DrawShipField(FieldWithShips shipField, int padX, int padY, bool showCursor, string mode)
  {
    if (padX < 3) padX = 3;
    for (int x = padX - 3; x < padX + 10 * 2; ++x)
    {
      for (int y = padY - 1; y < padY + 10; ++y)
      {
        if (IsOnField(x, y, padX, padY))
        {
          bool cursonOn = showCursor && x == myCursorX * 2 + padX && y == myCursorY + padY;
          DrawCell(x, y, padX, padY, cursonOn, shipField, mode);
        }
        else
        {
          Char symb = OnAxis(x, y, padX, padY);
          if (symb != '\0') DrawAxis(x, y, symb);
        }
      }
    }
  }

  static void RedrawArea(int x1, int y1, int x2, int y2, int padX, int padY,
    FieldWithShips shipField, string mode)
  {
    if (x1 < 0) x1 = 0;
    if (y1 < 0) y1 = 0;
    if (x2 > 10) x2 = 10;
    if (y2 > 10) y2 = 10;

    for (int x = 2 * x1 + padX; x < 2 * x2 + padX; x += 2)
    {
      for (int y = y1 + paddingY; y < y2 + paddingY; ++y)
      {
        DrawCell(x, y, padX, padY, false, shipField, mode);
      }
    }
  }

  static IEnumerable<Ship> GenerateShip()
  {
    for (int w = 4; w > 0; --w)
    {
      for (int j = w; j < 5; ++j)
      {
        yield return new Ship(0, 0, w, 1);
      }
    }
  }

  static bool runningShipPlacement = true;
  static int frequency = 10;

  static void ShipPlacement(FieldWithShips shipField, string message)
  {
    runningShipPlacement = true;

    IEnumerator<Ship> enumerator = GenerateShip().GetEnumerator();
    enumerator.MoveNext();
    Ship ship = enumerator.Current;

    Console.Clear();

    Console.ForegroundColor = ConsoleColor.White;
    Console.SetCursorPosition(0, 0);
    Console.Write(message);

    Console.SetCursorPosition(24, 0);
    Console.Write($"Placed: {shipField.shipsCnt}/10", 1);

    DrawShipField(shipField, paddingX, paddingY, false, "placement");
    ship.DrawDecks(paddingX, paddingY);

    while (runningShipPlacement)
    {
      if (Console.KeyAvailable)
      {
        RedrawArea(ship.fX, ship.fY, ship.fX + ship.width,
          ship.fY + ship.height, paddingX, paddingY, shipField, "placement");
        var key = Console.ReadKey(true);
        switch (key.Key)
        {
          case ConsoleKey.UpArrow: ship.AddY(-1); break;
          case ConsoleKey.DownArrow: ship.AddY(1); break;
          case ConsoleKey.LeftArrow: ship.AddX(-1); break;
          case ConsoleKey.RightArrow: ship.AddX(1); break;
          case ConsoleKey.Enter:
            {
              if (!shipField.AddShip(ship)) break;
              RedrawArea(ship.fX, ship.fY, ship.fX + ship.width,
                ship.fY + ship.height, paddingX, paddingY, shipField, "placement");

              Console.ForegroundColor = ConsoleColor.White;
              Console.SetCursorPosition(24, 0);
              Console.Write($"Placed: {shipField.shipsCnt}/10", 1);

              if (enumerator.MoveNext())
              {
                ship = enumerator.Current;
              }
              else runningShipPlacement = false;
              break;
            }
          case ConsoleKey.Spacebar: runningShipPlacement = false; break;
          case ConsoleKey.Escape: runningShipPlacement = false; running = false; break;
          case ConsoleKey.R: ship.change_orientation(); break;
        }
        ship.DrawDecks(paddingX, paddingY);
      }
    }
    if (shipField.shipsCnt == 10) Thread.Sleep(500);
    Console.Clear();
  }

  static FieldWithShips firstField = new FieldWithShips();
  static FieldWithShips secondField = new FieldWithShips();

  static void DrawBattle(FieldWithShips playerShipField, FieldWithShips opponentShipField,
    bool isFirstsMove, string mode)
  {
    Console.ForegroundColor = ConsoleColor.White;
    Console.SetCursorPosition(1, 0);
    Console.Write("First player");

    Console.SetCursorPosition(23, 0);
    Console.Write($"Drowned: {playerShipField.shipsCnt - playerShipField.fieldStatus}/{playerShipField.shipsCnt}");

    Console.SetCursorPosition(1 + offset, 0);
    Console.Write("Second player");

    Console.SetCursorPosition(23 + offset, 0);
    Console.Write($"Drowned: {opponentShipField.shipsCnt - opponentShipField.fieldStatus}/{opponentShipField.shipsCnt}");

    DrawShipField(firstField, paddingX, paddingY, !isFirstsMove, mode);
    DrawShipField(secondField, paddingX + offset, paddingY, isFirstsMove, mode);
  }

  static void RedrawDrownedShip(FieldWithShips shipField, int padX, int padY)
  {
    Ship ship = shipField.ships[shipField.field[myCursorX, myCursorY]];
    if (ship.status > 0) return;
    RedrawArea(ship.fX - 1, ship.fY - 1, ship.fX + ship.width + 1, ship.fY + ship.height + 1,
      padX, padY, shipField, "move");
  }

  static void RedrawCursor(bool isFirstsMove, bool cursorOn)
  {
    if (isFirstsMove) DrawCell(2 * myCursorX + paddingX + offset, myCursorY + paddingY,
      paddingX + offset, paddingY, cursorOn, secondField, "move");
    else DrawCell(2 * myCursorX + paddingX, myCursorY + paddingY,
      paddingX, paddingY, cursorOn, firstField, "move");
  }

  static void ChangeCursor()
  {
    int tmp = opponentCursorX;
    opponentCursorX = myCursorX;
    myCursorX = tmp;

    tmp = opponentCursorY;
    opponentCursorY = myCursorY;
    myCursorY = tmp;
  }

  static bool running = true;

  static void RunGame()
  {
    bool isFirstsMove = true;
    int winner = 0;

    myCursorX = 0;
    myCursorY = 0;
    opponentCursorX = 0;
    opponentCursorY = 0;

    Console.Clear();
    DrawBattle(firstField, secondField, isFirstsMove, "move");

    while (running)
    {
      if (Console.KeyAvailable)
      {
        RedrawCursor(isFirstsMove, false);
        var key = Console.ReadKey(true);
        switch (key.Key)
        {
          case ConsoleKey.UpArrow: AddY(-1); break;
          case ConsoleKey.DownArrow: AddY(1); break;
          case ConsoleKey.LeftArrow: AddX(-1); break;
          case ConsoleKey.RightArrow: AddX(1); break;
          case ConsoleKey.Enter:
            {
              int shot;
              if (isFirstsMove) shot = secondField.Shoot(myCursorX, myCursorY);
              else shot = firstField.Shoot(myCursorX, myCursorY);
              if (shot == 0)
              {
                RedrawCursor(isFirstsMove, false);
                ChangeCursor();
                isFirstsMove ^= true;
              }
              else if (shot == 1)
              {
                if (isFirstsMove)
                {
                  Console.SetCursorPosition(23 + offset, 0);
                  Console.Write($"Drowned: {secondField.shipsCnt - secondField.fieldStatus}/{secondField.shipsCnt}");
                  RedrawDrownedShip(secondField, paddingX + offset, paddingY);
                }
                else
                {
                  Console.SetCursorPosition(23, 0);
                  Console.Write($"Drowned: {firstField.shipsCnt - firstField.fieldStatus}/{firstField.shipsCnt}");
                  RedrawDrownedShip(firstField, paddingX, paddingY);
                }
              }
              else if (shot == 2)
              {
                winner = 1 + Convert.ToInt32(!isFirstsMove);
                running = false;
              }
              break;
            }
          case ConsoleKey.Escape: running = false; break;
        }
        RedrawCursor(isFirstsMove, true);
      }
    }
    if (winner != 0) EndGame(winner);
    Console.Clear();
  }

  static void EndGame(int winner)
  {
    DrawBattle(firstField, secondField, winner == 1, "endgame");

    int messageY = 4;

    Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 4, messageY);
    if (winner == 1) Console.Write("First");
    else Console.Write("Second");

    Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 4, messageY + 1);
    Console.Write("player");

    Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 3, messageY + 2);
    Console.Write("won!");

    Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 7, paddingY + 10);
    Console.WriteLine("Press 'Esc'");

    while (Console.ReadKey(true).Key != ConsoleKey.Escape) Thread.Sleep(1000 / frequency);
  }

  static void Main()
  {
    Console.CursorVisible = false;

    ShipPlacement(firstField, "First player:");
    if (running) ShipPlacement(secondField, "Second player:");

    if (running) RunGame();

    Console.CursorVisible = true;
  }
}
