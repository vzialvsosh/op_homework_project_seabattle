using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace Program;

class Ship
{
  private int fX = 0;
  private int fY = 0;
  private int decks_cnt = 1;
  private int status = -1;
  private string orientation = "Horizontal";

  public void DrawDecks(int paddingX, int paddingY)
  {
    int x = 2 * fX + paddingX;
    int y = fY + paddingY;
    if (status == -1) Console.ForegroundColor = ConsoleColor.DarkBlue;
    else if (status == decks_cnt) Console.ForegroundColor = ConsoleColor.DarkGreen;
    else if (status == 0) Console.ForegroundColor = ConsoleColor.DarkRed;
    else Console.ForegroundColor = ConsoleColor.DarkYellow;
    for (int i = 0; i < decks_cnt; ++i)
    {
      if (orientation == "Horizontal") Console.SetCursorPosition(x + 2 * i, y);
      else Console.SetCursorPosition(x, y + i);

      Console.Write("■");
    }
  }

  public void AddX(int delta)
  {
    if (delta > 0 && fX + delta + decks_cnt > 10) return;
    fX += delta;
  }

  public void AddY(int delta)
  {
    if (delta > 0 && fY + delta + decks_cnt > 10) return;
    fY += delta;
  }

  public Ship(int fX, int fY, int decks_cnt, string orientation)
  {
    this.orientation = orientation;
    this.decks_cnt = decks_cnt;
    this.status = -1;
  }
}
