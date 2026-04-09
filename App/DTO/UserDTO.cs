namespace App.DTO;

public class UserDTO
{
  public string Name {get; set;}
  public string Password {get; set;}
  
  public UserDTO(string name, string password)
  {
    Name = name;
    Password = password;
  }

}