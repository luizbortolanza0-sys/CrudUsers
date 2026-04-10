using App.DTO;
using App.Models;
using App.Service;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
  private readonly UserService _userService;
  public UserController(UserService userService)
  {
    _userService = userService;
  }

  [HttpPost]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<ActionResult<string>> Add(UserDTO user)
  {
    try
    {
      await _userService.Add(user);
      return Ok("usuario criado com sucesso!");
    }
    catch (ArgumentException e)
    {
      return BadRequest(e.Message);
    }

  }

  [HttpGet]
  [ProducesResponseType(StatusCodes.Status200OK)]
  public async Task<ActionResult<List<UserModel>>> GetAll()
  {
    return Ok(await _userService.GetAll());
  }

  [HttpGet("{name}")]
  public async Task<ActionResult<UserModel>> GetByName(string name)
  {
    var user = await _userService.GetByName(name);
    return user == null ? NotFound("Usuario nao encontrado!") : Ok(user);
  }

  [HttpPut("{id}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<UserModel>> Upate(UserDTO updatedUser, Guid id)
  {

    try
    {
      var user = await _userService.Update(updatedUser, id);
      return Ok(user);
    }
    catch (ArgumentException e)
    {
      return BadRequest(e.Message);
    }
    catch (Exception e)
    {
      return NotFound(e.Message);
    }

  }

  [HttpDelete("{id}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult> Delete(Guid id)
  {
    try
    {
      await _userService.Delete(id);
      return Ok("User deletado com sucesso!");
    }
    catch (Exception e)
    {
      return NotFound(e.Message);
    }
  }
}