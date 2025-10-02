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

  static void DrawCell(int x, int y, int padX, ConsoleColor color, bool[,] flags, bool IsLeftField)
  {
    int fX = (x - padX) / 2;
    int fY = y - paddingY;
    Console.ForegroundColor = color;
    Console.SetCursorPosition(x, y);

    if (IsLeftField)
    {
      if (flags[fX, fY]) Console.Write("■");
      else Console.Write("□");
    }
    else
    {
      if (flags[fX, fY]) Console.Write(".");
      else Console.Write("□");
    }
  }

  static void DrawAxis(int x, int y, ConsoleColor color, int digit)
  {
    Console.ForegroundColor = color;
    Console.SetCursorPosition(x, y);
    Console.Write($"{digit}");
  }

  static bool OnField(int x, int y)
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

  static void DrawScreenPlacement(bool[,] ships)
  {
    for (int x = 0; x < Console.WindowWidth; x++)
    {
      for (int y = 1; y < Console.WindowHeight; y++)
      {
        ConsoleColor color = ConsoleColor.White;

        if (OnField(x, y))
        {
          int fX = (x - paddingX) / 2;
          int fY = y - paddingY;
          // if (fX == myCursorX && fY == myCursorY) color = ConsoleColor.DarkRed;
          DrawCell(x, y, paddingX, color, ships, true);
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

  static void ShipPlacement(bool[,] ships, string message)
  {
    runningShipPlacement = true;
    Ship ship = new Ship(0, 0, 3, "Horizontal");
    while (runningShipPlacement)
    {
      Console.Clear();
      Console.ForegroundColor = ConsoleColor.White;
      Console.WriteLine(message);
      if (Console.KeyAvailable)
      {
        var key = Console.ReadKey();
        switch (key.Key)
        {
          case ConsoleKey.UpArrow: ship.AddY(-1); break;
          case ConsoleKey.DownArrow: ship.AddY(1); break;
          case ConsoleKey.LeftArrow: ship.AddX(-1); break;
          case ConsoleKey.RightArrow: ship.AddX(1); break;
          case ConsoleKey.Enter: ships[myCursorX, myCursorY] ^= true; break;
          case ConsoleKey.Spacebar: runningShipPlacement = false; break;
          case ConsoleKey.Escape: runningShipPlacement = false; running = false; break;
          case ConsoleKey.R: ship.change_orientation(); break;
        }
      }
      DrawScreenPlacement(ships);
      ship.DrawDecks(paddingX, paddingY);
      Thread.Sleep(1000 / framesPerSecond);
    }
    Console.Clear();
  }

  static bool[,] ships1 = new bool[10, 10];
  static bool[,] ships2 = new bool[10, 10];
  static bool[,] hitted1 = new bool[10, 10];
  static bool[,] hitted2 = new bool[10, 10];

  static void DrawMove(bool[,] playerShips, bool[,] opponentHitted)
  {
    for (int x = 0; x < Console.WindowWidth; x++)
    {
      for (int y = 1; y < Console.WindowHeight; y++)
      {
        ConsoleColor color = ConsoleColor.White;

        if (OnField(x, y))
        {
          int fX = (x - paddingX) / 2;
          int fY = y - paddingY;
          DrawCell(x, y, paddingX, color, playerShips, true);
          continue;
        }

        int digit = OnAxis(x, y);
        if (digit != -1) { DrawAxis(x, y, color, digit); continue; }

        int shiftedX = x - offset;
        if (OnField(shiftedX, y))
        {
          int fX = (shiftedX - paddingX) / 2;
          int fY = y - paddingY;
          if (fX == myCursorX && fY == myCursorY) color = ConsoleColor.DarkRed;
          DrawCell(x, y, paddingX + 40, color, opponentHitted, false);
          continue;
        }

        digit = OnAxis(shiftedX, y);
        if (digit != -1) DrawAxis(x, y, color, digit);
        else DrawPixel(x, y, color);
      }
    }
  }

  static bool runningMove = true;

  static void Move(bool[,] playerShips, bool[,] opponentShips,
    bool[,] pleyerHitted, bool[,] opponentHitted, string message)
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
      DrawMove(playerShips, opponentHitted);
      Thread.Sleep(1000 / framesPerSecond);
    }
    Console.Clear();
  }

  static bool running = true;
  static void RunGame()
  {
    while (running)
    {
      Move(ships1, ships2, hitted1, hitted2, "First player:");
      if (running) Move(ships2, ships1, hitted2, hitted1, "Second player:");
    }
  }
  static void Main()
  {
    Console.CursorVisible = false;

    ShipPlacement(ships1, "First player:");
    if(running) ShipPlacement(ships2, "Second player:");

    RunGame();

    Console.CursorVisible = true;
  }
}
