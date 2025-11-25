using BlazorSignalRApp.Dbcontext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BlazorSignalRApp;

[Authorize]
public class ChatHub : Hub
{
    private readonly UserIdentityDbcontext dbcontext;

    public ChatHub(UserIdentityDbcontext dbcontext)
    {
        this.dbcontext = dbcontext;
    }
    public async Task SendMessage(string userName, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", userName, message);
    }
}
