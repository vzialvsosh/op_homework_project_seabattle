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

  static void DrawCell(int x, int y, int padX, ConsoleColor color,
    FieldWithShips shipField, bool IsLeftField)
  {
    int fX = (x - padX) / 2;
    int fY = y - paddingY;
    Console.ForegroundColor = color;
    Console.SetCursorPosition(x, y);

    if (IsLeftField)
    {
      if (!shipField.IsFree(fX, fY)) Console.Write("■");
      else Console.Write("□");
    }
    else
    {
      if (!shipField.IsFree(fX, fY)) Console.Write(".");
      else Console.Write("□");
    }
  }

  static void DrawAxis(int x, int y, ConsoleColor color, int digit)
  {
    Console.ForegroundColor = color;
    Console.SetCursorPosition(x, y);
    Console.Write($"{digit}");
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

  static int OnAxis(int x, int y)
  {
    if (y == paddingY - 1)
    {
      if (x % 2 == 0 && x >= paddingX && x < paddingX + 18) return (x - paddingX + 2) / 2 % 10;
      else if (x == paddingX + 18) return 1;
      else if (x == paddingX + 19) return 0;
      else return -1;
    }
    if (x == paddingX - 2)
    {
      if (y >= paddingY && y < paddingY + 10) return (y - 1) % 10;
      else return -1;
    }
    if (x == 7 && y == 11) return 1;
    return -1;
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
          int fX = (x - paddingX) / 2;
          int fY = y - paddingY;
          // if (fX == myCursorX && fY == myCursorY) color = ConsoleColor.DarkRed;
          DrawCell(x, y, paddingX, color, shipField, true);
          continue;
        }

        int digit = OnAxis(x, y);
        if (digit != -1) DrawAxis(x, y, color, digit);
        else DrawPixel(x, y, color);
      }
    }
  }

  static bool runningShipPlacement = true;
  static int framesPerSecond = 10;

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
        Console.WriteLine(message);
        DrawScreenPlacement(shipField);
        ship.DrawDecks(paddingX, paddingY);
        redrawn = false;
      }
      Thread.Sleep(1000 / framesPerSecond);
    }
    Console.Clear();
  }

  static FieldWithShips firstField = new FieldWithShips();
  static FieldWithShips secondField = new FieldWithShips();

  static void DrawMove(FieldWithShips playerShipField, FieldWithShips opponentShipField)
  {
    for (int x = 0; x < Console.WindowWidth; x++)
    {
      for (int y = 1; y < Console.WindowHeight; y++)
      {
        ConsoleColor color = ConsoleColor.White;

        if (IsOnField(x, y))
        {
          int fX = (x - paddingX) / 2;
          int fY = y - paddingY;
          DrawCell(x, y, paddingX, color, playerShipField, true);
          continue;
        }

        int digit = OnAxis(x, y);
        if (digit != -1) { DrawAxis(x, y, color, digit); continue; }

        int shiftedX = x - offset;
        if (IsOnField(shiftedX, y))
        {
          int fX = (shiftedX - paddingX) / 2;
          int fY = y - paddingY;
          if (fX == myCursorX && fY == myCursorY) color = ConsoleColor.DarkRed;
          DrawCell(x, y, paddingX + 40, color, opponentShipField, false);
          continue;
        }

        digit = OnAxis(shiftedX, y);
        if (digit != -1) DrawAxis(x, y, color, digit);
        else DrawPixel(x, y, color);
      }
    }
  }

  static bool runningMove = true;

  static void Move(FieldWithShips playerShipField, FieldWithShips opponentShipField,
    string message)
  {
    runningMove = true;
    while (runningMove)
    {
      Console.Clear();
      Console.WriteLine(message);
      if (Console.KeyAvailable)
      {
        var key = Console.ReadKey();
        switch (key.Key)
        {
          case ConsoleKey.UpArrow: AddY(-1); break;
          case ConsoleKey.DownArrow: AddY(1); break;
          case ConsoleKey.LeftArrow: AddX(-1); break;
          case ConsoleKey.RightArrow: AddX(1); break;
          case ConsoleKey.Spacebar: runningMove = false; break;
          case ConsoleKey.Escape: runningMove = false; running = false; break;
        }
      }
      DrawMove(playerShipField, opponentShipField);
      Thread.Sleep(1000 / framesPerSecond);
    }
    Console.Clear();
  }

  static bool running = true;
  static void RunGame()
  {
    while (running)
    {
      Move(firstField, secondField, "First player:");
      if (running) Move(secondField, firstField, "Second player:");
    }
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
