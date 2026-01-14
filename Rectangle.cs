using System;
using System.Drawing;

namespace Hometask;

public class Rectangle
{
   public int width;
   public int height;
   public string Color="Red";
   public int GetArea()
    {
        return width*height;
    }
    public int GetPerimeter()
    {
        return 2*(width+height);
    }
}
