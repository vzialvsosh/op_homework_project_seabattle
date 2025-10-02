using System.Runtime.CompilerServices;
using System.Security.Cryptography;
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

  public void AddX(int k)
  {
    if (k > 0 && fX + k >= 10) return;
    if (orientation == "Horizontal" && k > 0 && fX + k + decks_cnt > 10) return;
    if (k < 0 && fX + k < 0) return;
    fX += k;
  }

  public void AddY(int k)
  {
    if (k > 0 && fY + k >= 10) return;
    if (orientation == "Vertical" && k > 0 && fY + k + decks_cnt > 10) return;
    if (k < 0 && fY + k < 0) return;
    fY += k;
  }

  public void change_orientation()
  {
    if (orientation == "Horizontal")
    {
      if (fY + decks_cnt > 10) return;
      orientation = "Vertical";
    }
    else
    {
      if (fX + decks_cnt > 10) return;
      orientation = "Horizontal";
    }
  }

  public Ship(int fX, int fY, int decks_cnt, string orientation)
  {
    this.orientation = orientation;
    this.decks_cnt = decks_cnt;
    this.status = -1;
  }
}
