using Microsoft.AspNetCore.SignalR;

namespace Friends.ChatService;

public class ChatHub:Hub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }   
}
