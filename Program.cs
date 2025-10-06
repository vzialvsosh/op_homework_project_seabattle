using System;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;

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

  static void DrawPixel(int x, int y, ConsoleColor color)
  {
    Console.ForegroundColor = color;
    Console.SetCursorPosition(x, y);
    Console.Write(" ");
  }

  static void DrawCell(int x, int y, int padX, bool cursorOn,
    FieldWithShips shipField, bool isPlacement)
  {
    int fX = (x - padX) / 2;
    int fY = y - paddingY;
    Console.SetCursorPosition(x, y);

    shipField.WriteOneChar(fX, fY, cursorOn, isPlacement);
  }

  static void DrawAxis(int x, int y, ConsoleColor color, char symb)
  {
    Console.ForegroundColor = color;
    Console.SetCursorPosition(x, y);
    Console.Write(symb);
  }

  static bool IsOnField(int x, int y)
  {
    if (x % 2 == 1) return false;
    if (x < paddingX) return false;
    if (x >= paddingX + 2 * 10) return false;
    if (y < paddingY) return false;
    if (y >= paddingY + 10) return false;
    return true;
  }

  static char OnAxis(int x, int y, int extraPadding)
  {
    if (y == paddingY - 1)
    {
      if (x % 2 == 0 && x >= paddingX + extraPadding && x <= paddingX + extraPadding + 18)
        return (Char)((x - paddingX - extraPadding) / 2 % 10 + 65);
      // else if (x == paddingX + 18) return 1;
      // else if (x == paddingX + 19) return 0;
      else return '\0';
    }
    if (x == paddingX + extraPadding - 2)
    {
      if (y >= paddingY && y < paddingY + 10) return (Char)((y - 1) % 10 + '0');
      else return '\0';
    }
    if (x == 7 + extraPadding && y == 11) return (Char)(1 + '0');
    return '\0';
  }

  static void DrawScreenPlacement(FieldWithShips shipField)
  {
    for (int x = 0; x < Console.WindowWidth; x++)
    {
      for (int y = 1; y < Console.WindowHeight; y++)
      {
        ConsoleColor color = ConsoleColor.White;

        if (IsOnField(x, y))
        {
          // int fX = (x - paddingX) / 2;
          // int fY = y - paddingY;
          DrawCell(x, y, paddingX, false, shipField, true);
          continue;
        }
        Char symb = OnAxis(x, y, 0);
        if (symb != '\0') DrawAxis(x, y, color, symb);
      }
    }
  }

  static IEnumerable<Ship> GenerateShip()
  {
    for (int w = 4; w > 0; --w)
    {
      for (int j = 0; j < 5 - w; ++j)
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

    bool redrawn = true;
    Console.Clear();

    while (runningShipPlacement)
    {
      if (Console.KeyAvailable)
      {
        redrawn = true;
        var key = Console.ReadKey();
        switch (key.Key)
        {
          case ConsoleKey.UpArrow: ship.AddY(-1); break;
          case ConsoleKey.DownArrow: ship.AddY(1); break;
          case ConsoleKey.LeftArrow: ship.AddX(-1); break;
          case ConsoleKey.RightArrow: ship.AddX(1); break;
          case ConsoleKey.Enter:
            {
              if (!shipField.AddShip(ship)) break;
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
      }
      if (redrawn)
      {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.White;
        
        Console.SetCursorPosition(0, 0);
        Console.Write(message);
        
        Console.SetCursorPosition(24, 0);
        Console.Write($"Placed: {shipField.shipsCnt}/10", 1);

        DrawScreenPlacement(shipField);
        ship.DrawDecks(paddingX, paddingY);
        redrawn = false;
      }
      Thread.Sleep(1000 / frequency);
    }
    // Thread.Sleep(1000);
    Console.Clear();
  }

  static FieldWithShips firstField = new FieldWithShips();
  static FieldWithShips secondField = new FieldWithShips();

  static void DrawMove(FieldWithShips playerShipField, FieldWithShips opponentShipField,
    bool isFirstsMove)
  {
    Console.SetCursorPosition(1, 0);
    Console.Write("First player");
    
    Console.SetCursorPosition(23, 0);
    Console.Write($"Drowned: {playerShipField.shipsCnt - playerShipField.fieldStatus}/{playerShipField.shipsCnt}");

    Console.SetCursorPosition(1 + offset, 0);
    Console.Write("Second player");
      
    Console.SetCursorPosition(23 + offset, 0);
    Console.Write($"Drowned: {opponentShipField.shipsCnt - opponentShipField.fieldStatus}/{opponentShipField.shipsCnt}");

    for (int x = 0; x < Console.WindowWidth; x++)
    {
      for (int y = 1; y < Console.WindowHeight; y++)
      {
        ConsoleColor color = ConsoleColor.White;

        if (IsOnField(x, y))
        {
          int fX = (x - paddingX) / 2;
          int fY = y - paddingY;
          bool cursorOn = !isFirstsMove && fX == myCursorX && fY == myCursorY;
          DrawCell(x, y, paddingX, cursorOn, playerShipField, false);
          continue;
        }

        Char symb = OnAxis(x, y, 0);
        if (symb != '\0') { DrawAxis(x, y, color, symb); continue; }

        int shiftedX = x - offset;
        if (IsOnField(shiftedX, y))
        {
          int fX = (shiftedX - paddingX) / 2;
          int fY = y - paddingY;
          bool cursorOn = isFirstsMove && fX == myCursorX && fY == myCursorY;
          DrawCell(x, y, paddingX + 40, cursorOn, opponentShipField, false);
          continue;
        }
        symb = OnAxis(x, y, offset);
        if (symb != '\0') DrawAxis(x, y, color, symb);
        // digit = OnAxis(shiftedX, y);
        // if (digit != -1) DrawAxis(x, y, color, digit);
        else DrawPixel(x, y, color);
      }
    }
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
  static bool runningMove = true;
  static void RunGame()
  {
    bool isFirstsMove = true;
    int winner = 0;
    while (running)
    {
      runningMove = true;
      bool redrawn = true;
      myCursorX = 0;
      myCursorY = 0;
      opponentCursorX = 0;
      opponentCursorY = 0;


      while (runningMove)
      {
        if (Console.KeyAvailable)
        {
          redrawn = true;
          var key = Console.ReadKey();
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
                  ChangeCursor();
                  isFirstsMove ^= true;
                }
                else if (shot == 2)
                {
                  winner = 1 + Convert.ToInt32(!isFirstsMove);
                  runningMove = false;
                  running = false;
                }
                break;
              }
            case ConsoleKey.Escape: runningMove = false; running = false; break;
          }
        }
        if (redrawn)
        {
          Console.Clear();
          Console.ForegroundColor = ConsoleColor.White;
          // Console.WriteLine(message);
          DrawMove(firstField, secondField, isFirstsMove);
          redrawn = false;
        }
        Thread.Sleep(1000 / frequency);
      }
      if (winner != 0) endGame(winner);
      Console.Clear();
    }
  }

  static void endGame(int winner)
  {
    int messageY = 4;
    if (winner == 1)
    {
      Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 3, messageY);
      Console.Write("First");
    }
    else
    {
      Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 3, messageY);
      Console.Write("Second");
    }
    Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 3, messageY + 1);
    Console.Write("player");

    Console.SetCursorPosition(paddingX + 20 / 2 + offset / 2 - 2, messageY + 2);
    Console.Write("won!");

    Thread.Sleep(5000);
    Console.Clear();
  }


  static void Main()
  {
    Console.CursorVisible = false;

    ShipPlacement(firstField, "First player:");
    if (running) ShipPlacement(secondField, "Second player:");

    RunGame();

    Console.CursorVisible = true;
  }
}
