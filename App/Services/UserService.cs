using App.Data;
using App.DTO;
using App.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Service;

public class UserService
{
  private readonly DataContext _context;

  public UserService(DataContext context)
  {
    _context = context;
  }

  public async Task Add(UserDTO user)
  {
    var existingUser = await _context.Users
        .AnyAsync(u => u.Username == user.Name);

    if (existingUser)
    {
      throw new ArgumentException("Usuario ja existe!");
    }
    _context.Users.Add(UserModel.Create(user.Name, user.Password));
    await _context.SaveChangesAsync();
  }
  public async Task<List<UserModel>> GetAll()
  {
    return await _context.Users.ToListAsync();
  }
  public async Task<UserModel?> GetByName(string name)
  {
    return await _context.Users.FirstOrDefaultAsync(u => u.Username == name);
  }
  public async Task<UserModel> Update(UserDTO updatedUser, Guid id)
  {
    var user = await _context.Users.FindAsync(id) ?? throw new Exception("Usuario nao encontrado!");

    user.UpdateUser(updatedUser.Name, updatedUser.Password);
    await _context.SaveChangesAsync();

    return user;
  }
  public async Task Delete(Guid id)
  {
    var user = await _context.Users.FindAsync(id) ?? throw new Exception("Usuario nao encontrado!");
    _context.Users.Remove(user);
    await _context.SaveChangesAsync();
  }

}