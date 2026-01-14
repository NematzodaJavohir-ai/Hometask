using System;

namespace Hometask;

public class Country
{
    public string Name;
    public string Capital;
    public int Population;
     public string OfficialLanguage;
     public Country()
    {
        
    }
    public Country(string name,string capital)
    {
        Name=name;
        Capital=capital;
    }
     public Country(string name,string capital,int population)
    {
        Name=name;
        Capital=capital;
        Population=population;
    }
    
    
     public Country(string name,string capital,int population,string officiallanguage)
    {
        Name=name;
        Capital=capital;
        Population=population;
        OfficialLanguage=officiallanguage;
    }
    public void SetCapital(string capital)
    {
        Capital=capital;

    }
    public string GetCapital()
    {
        return Capital;
    }
     public void Setpopulation(int population)
    {
        Population=population;

    }
    public int GetPopulation()
    {
        return Population;
    }
    public void SetOfficialLanguage(string officiallanguage)
    {
         OfficialLanguage=officiallanguage;

    }
    public string GetOfficialLanguage()
    {
        return OfficialLanguage;
    }
    public string Info()
    {
        string result=$"Country Name : {Name}\n";
        result+=$"Capital : {Capital}\n";
        result+=$"Population: {Population}\n";
        result+=$"Official Language : {OfficialLanguage}";
        return result;
    }

}
