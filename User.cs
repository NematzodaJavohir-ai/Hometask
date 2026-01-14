using System;

namespace Home;

public class User
{
    public string FirstName {get;set;}
    public string LastName {get;set;}
    public string Username {get;set;}
    public string Password {get;set;}
    public bool IsLoggedIn {get;set;}
    public User(string firstname,string lastname,string username,string password)
    {
        FirstName=firstname;
        LastName=lastname;
        Username=username;
        Password=password;
    }
    public void Login(string username, string password)
    {
        if(Username==username && Password == password)
        {
            Console.WriteLine("Пользователь успешно зарегистрирован");
            IsLoggedIn=true;
        }
        else
        {
            Console.WriteLine("Ваш пароль или имя не верны!!");
        }
    }
    public void Logout()
    {
        IsLoggedIn=false;
    }
    public string GetFullInfo()
    {
        return $"{FirstName} {LastName}-{IsLoggedIn}";
     ;
    }
}
