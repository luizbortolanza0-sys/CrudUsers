using App.Data;
using App.DTO;
using App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
  private readonly DataContext context;

  public UserController(DataContext _context)
  {
    context = _context;
  }
  [HttpPost]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<ActionResult<string>> Add(UserDTO user)
  {
    var existingUser = await context.Users
      .AnyAsync(u => u.Username == user.nome);

    if (existingUser)
    {
      return BadRequest("Usuario existente!");
    }  
    context.Users.Add(UserModel.Create(user.nome, user.password));
    await context.SaveChangesAsync();
    return Ok("Criado com sucesso!");
  }
  [HttpGet]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<List<UserModel>>> GetAll(string? name)
  {
    if (name == null)
    {
      return Ok(await context.Users.ToListAsync());
    }
    var user = await context.Users.Where(u=> u.Username == name).ToListAsync();
    if(user.Count == 0)
    {
      return NotFound("user nao encontrado!");
    }
    
    return Ok(user);
  }

  [HttpDelete ("{id}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult> Delete(Guid id)
  {
    var user = await context.Users.FindAsync(id);
    if(user == null)
    {
      return NotFound("Usuario nao foi encontrado!");
    }
    context.Users.Remove(user);
    await context.SaveChangesAsync();

    return Ok("Usuario deletado com sucesso!");
  }
}