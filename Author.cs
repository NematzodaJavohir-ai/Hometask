using System;

namespace Hometask;

public class Author
{
  private string Name;
  private int Age;
  private string Nationality;

  public Author()
    {
        
    }
     public Author(string name,int age)
    {
        Name=name;
        Age=age;
    }
     public Author(string name,int age,string nationality)
    {
        Name=name;
        Age=age;
        Nationality=nationality;
    }
  public string name
    {
        get
        {
            return Name;
        }
        set
        {
            Name=value;
        }
    }
    public int age
    {
        get
        {
            return Age;
        }
        set
        {
            Age=value;
        }
    }
    public string nationality
    {
        get
        {
            return Nationality;
        }
        set
        {
            Nationality=value;
        }
    }
    public void Introduce()
    {
        Console.WriteLine($"Номи ман {Name}.Ман {Age} сола  хастам. Ман аз {Nationality} хастам ");
    }
    public void CelebrateBirthday()
    {
        Age++;
    }

}
