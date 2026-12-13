using System.Text.Json;
using DemoApp.Grpc;
using DemoApp.Models;
using Grpc.Core;

namespace DemoApp.Services;

public class UserGrpcService : UserGrpc.UserGrpcBase
{
    private readonly IUserService users;

    public UserGrpcService(IUserService users)
    {
        this.users = users;
    }

    public override async Task<UserListReply> GetAll(Empty request, ServerCallContext context)
    {
        var rows = await users.GetAllAsync();
        var reply = new UserListReply();
        foreach(var user in rows)
        {
            reply.Database.Add(ToProto(user));
        }
        return reply;
    }

    public override async Task<UserReply> Create(CreateUserRequest request, ServerCallContext context)
    {
        var input = new UserInput
        {
            Name = string.IsNullOrEmpty(request.Name) ? null : request.Name,
            Age = request.Age == 0 ? null : request.Age,
            Place = string.IsNullOrEmpty(request.Place) ? null : request.Place,
            Technologies = request.Technologies.ToArray(),
            Info = ParseInfo(request.InfoJson)
        };

        var created = await users.CreateAsync(input);
        return new UserReply { Message = "user added", User = ToProto(created) };
    }

    public override async Task<UserReply> Update(UpdateUserRequest request, ServerCallContext context)
    {
        var input = new UserInput
        {
            Name = request.HasName ? request.Name : null,
            Age = request.HasAge ? request.Age : null,
            Place = request.HasPlace ? request.Place : null,
            Technologies = request.Technologies.Count > 0 ? request.Technologies.ToArray() : null,
            Info = request.HasInfoJson ? ParseInfo(request.InfoJson) : null
        };

        var updated = await users.UpdateAsync(request.Userid, input);
        if(updated == null)
            throw new RpcException(new Status(StatusCode.NotFound, "User not found"));

        return new UserReply { Message = "user Updated", User = ToProto(updated) };
    }

    public override async Task<UserReply> Delete(UserIdRequest request, ServerCallContext context)
    {
        var deleted = await users.DeleteAsync(request.Userid);
        if(deleted == null)
            throw new RpcException(new Status(StatusCode.NotFound, "User not found"));

        return new UserReply { Message = "user Deleted", User = ToProto(deleted) };
    }

    private static UserMessage ToProto(User user)
    {
        var msg = new UserMessage
        {
            Id = user.Id,
            Name = user.Name ?? "",
            Age = user.Age ?? 0,
            Place = user.Place ?? "",
            InfoJson = user.Info.GetRawText()
        };
        msg.Technologies.AddRange(user.Technologies);
        return msg;
    }

    private static JsonElement? ParseInfo(string infoJson)
    {
        if(string.IsNullOrWhiteSpace(infoJson))
            return null;

        return JsonDocument.Parse(infoJson).RootElement.Clone();
    }
}
