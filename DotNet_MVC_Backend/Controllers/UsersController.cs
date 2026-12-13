using DemoApp.Models;
using DemoApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService users;

    public UsersController(IUserService users)
    {
        this.users = users;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var rows = await users.GetAllAsync();
            return Ok(new { database = rows });
        }
        catch(Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserInput input)
    {
        try
        {
            var user = await users.CreateAsync(input ?? new UserInput());
            return StatusCode(201, new { dataset = "user added", user });
        }
        catch(Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{userid:int}")]
    public async Task<IActionResult> Update(int userid, [FromBody] UserInput input)
    {
        try
        {
            var user = await users.UpdateAsync(userid, input ?? new UserInput());
            if(user == null)
                return NotFound(new { message = "User not found" });

            return Ok(new { message = "user Updated", user });
        }
        catch(Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("{userid:int}")]
    public async Task<IActionResult> Delete(int userid)
    {
        try
        {
            var user = await users.DeleteAsync(userid);
            if(user == null)
                return NotFound(new { message = "User not found" });

            return Ok(new { message = "user Deleted", user });
        }
        catch(Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
