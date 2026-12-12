using DemoApp.Models;
using DemoApp.Services;

namespace DemoApp.Endpoints;

public class Users
{
    public static async Task GetAll(HttpResponse response, IUserService users)
    {
        try
        {
            var rows = await users.GetAllAsync();
            response.StatusCode = 200;
            await response.WriteAsJsonAsync(new { database = rows });
        }
        catch(Exception ex)
        {
            response.StatusCode = 500;
            await response.WriteAsJsonAsync(new { message = ex.Message });
        }
    }

    public static async Task Create(HttpRequest request, HttpResponse response, IUserService users)
    {
        try
        {
            var input = await request.ReadFromJsonAsync<UserInput>() ?? new UserInput();
            var user = await users.CreateAsync(input);
            response.StatusCode = 201;
            await response.WriteAsJsonAsync(new { dataset = "user added", user });
        }
        catch(Exception ex)
        {
            response.StatusCode = 400;
            await response.WriteAsJsonAsync(new { error = ex.Message });
        }
    }

    public static async Task Update(int userid, HttpRequest request, HttpResponse response, IUserService users)
    {
        try
        {
            var input = await request.ReadFromJsonAsync<UserInput>() ?? new UserInput();
            var user = await users.UpdateAsync(userid, input);
            if(user == null)
            {
                response.StatusCode = 404;
                await response.WriteAsJsonAsync(new { message = "User not found" });
                return;
            }

            response.StatusCode = 200;
            await response.WriteAsJsonAsync(new { message = "user Updated", user });
        }
        catch(Exception ex)
        {
            response.StatusCode = 500;
            await response.WriteAsJsonAsync(new { error = ex.Message });
        }
    }

    public static async Task Delete(int userid, HttpResponse response, IUserService users)
    {
        try
        {
            var user = await users.DeleteAsync(userid);
            if(user == null)
            {
                response.StatusCode = 404;
                await response.WriteAsJsonAsync(new { message = "User not found" });
                return;
            }

            response.StatusCode = 200;
            await response.WriteAsJsonAsync(new { message = "user Deleted", user });
        }
        catch(Exception ex)
        {
            response.StatusCode = 500;
            await response.WriteAsJsonAsync(new { error = ex.Message });
        }
    }
}
