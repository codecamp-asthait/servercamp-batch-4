using Microsoft.AspNetCore.SignalR;

public class ChatHub : Hub
{
    public async Task RegisterUser(string userName)
    {
        Context.Items["UserName"] = userName;

        await Groups.AddToGroupAsync(Context.ConnectionId, userName);
        Console.WriteLine($"User {userName} registered with connection ID: {Context.ConnectionId}");
        await Clients.Caller.SendAsync("ReceiveMessage", "System", $"User {userName} registered successfully.");
    }

    public async Task SendMessage(string receiver, string message)
    {
        var sender = Context.Items["UserName"]?.ToString();
        if(!IsFriend(sender, receiver)) 
        {
            await Clients.Caller.SendAsync("ReceiveMessage", "System", $"You are not friends with {receiver}. Message not sent.");
            return;
        }

        if(sender == null)
        {
            await Clients.Caller.SendAsync("ReceiveMessage", "System", "You must register before sending messages.");
            return;
        }

        Console.WriteLine($"Sender: {sender}, Receiver: {receiver}, Message: {message}");
        await Clients.Group(receiver).SendAsync("ReceiveMessage", sender, message);
    }

    private bool IsFriend(string? sender, string receiver)
    {
        // Implement your logic to check if the sender and receiver are friends
        // For example, you can check a database or an in-memory collection
        // Here, we'll just return true for demonstration purposes
        return true;
    }
}