using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TiffinService.Api.Hubs;

[Authorize]
public class DeliveryHub : Hub
{
    public async Task JoinStudentGroup(string studentId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Student_{studentId}");
    }

    public async Task JoinSchoolGroup(string schoolCode)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"School_{schoolCode}");
    }

    public async Task JoinOperationsGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "Operations");
    }
}
