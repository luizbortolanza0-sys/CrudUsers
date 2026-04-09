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
    try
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
    } catch (ArgumentException e)
    {
      return BadRequest(e.Message);
    }
      
  }
  [HttpGet]
  [ProducesResponseType(StatusCodes.Status200OK)]
  public async Task<ActionResult<List<UserModel>>> GetAll()
  {
    return Ok(await context.Users.ToListAsync());    
  }

  [HttpGet("{name}")]
  public async Task<ActionResult<UserModel>> GetByName(string name)
  {
    var user = await context.Users.FirstOrDefaultAsync(u=> u.Username == name);
    return user == null ? NotFound("Usuario nao encontrado!") : Ok(user);
  }

  [HttpPut("{id}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<UserModel>> Upate(UserDTO updatedUser, Guid id)
  {
    var user = await context.Users.FindAsync(id);
    if (user == null)
    {
      return NotFound("Usuario nao encontrado!");
    }
    try
    {
      user.UpdateUser(updatedUser.nome, updatedUser.password);
    }catch (ArgumentException e)
    {
      return BadRequest(e.Message);
    }

    await context.SaveChangesAsync();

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