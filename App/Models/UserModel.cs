namespace App.Models;

public class UserModel
{
  public Guid Id {get; private set;}
  public string Username {get; private set;}
  public string PasswordHash {get; private set;}

  private UserModel(string username, string passwordHash)
  {
    Id = Guid.NewGuid();
    Username = username;
    PasswordHash = passwordHash;
  }

  public static UserModel Create (string username, string password)
  {
    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
    {
     throw new ArgumentException("A senha e o username nao podem vazias!"); 
    }
    return new UserModel(username, password);
  }

  public void UpdateUser(string name, string password)
  {
    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
    {
     throw new ArgumentException("A nova senha e o novo username nao podem vazias!"); 
    }
    Username = name;
    PasswordHash = password;
  }
}