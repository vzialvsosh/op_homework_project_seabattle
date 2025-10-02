using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Program;

class Ship
{
  public int fX = 0;
  public int fY = 0;
  public int decks_cnt = 1;
  public int width = 1;
  public int height = 1;
  public int status = -1;

  public void DrawDecks(int paddingX, int paddingY)
  {
    int x = 2 * fX + paddingX;
    int y = fY + paddingY;
    if (status == -1) Console.ForegroundColor = ConsoleColor.DarkBlue;
    else if (status == decks_cnt) Console.ForegroundColor = ConsoleColor.DarkGreen;
    else if (status == 0) Console.ForegroundColor = ConsoleColor.DarkRed;
    else Console.ForegroundColor = ConsoleColor.DarkYellow;
    for (int i = 0; i < width; ++i)
    {
      for (int j = 0; j < height; ++j)
      {
        Console.SetCursorPosition(x + 2 * i, y + j);
        Console.Write("■");
      }
    }
  }

  public void AddX(int k)
  {
    if (k > 0 && fX + k + width > 10) return;
    if (k < 0 && fX + k < 0) return;
    fX += k;
  }

  public void AddY(int k)
  {
    if (k > 0 && fY + k + height > 10) return;
    if (k < 0 && fY + k < 0) return;
    fY += k;
  }

  public void change_orientation()
  {
    if (width > 1)
    {
      if (fY + decks_cnt > 10) return;
      width = 1;
      height = decks_cnt;
    }
    else
    {
      if (fX + decks_cnt > 10) return;
      height = 1;
      width = decks_cnt;
    }
  }

  public Ship(int fX, int fY, int width, int height)
  {
    this.decks_cnt = width * height;
    this.status = -1;
    this.width = width;
    this.height = height;
  }
}
