using FlowerStore.Models;
using Microsoft.AspNetCore.SignalR;

namespace FlowerStore.Hubs;

public class ChatHub : Hub
{
    public async Task SendMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return;

        string senderIdentity = Context.User?.Identity?.Name ?? "Guest";

        ChatStore.AddMessage(senderIdentity, message);

        await Clients.All.SendAsync("ReceiveMessage", senderIdentity, message);
    }
}
