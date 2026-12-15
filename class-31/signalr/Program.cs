var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:6970");
builder.Services.AddSignalR();

var app = builder.Build();
app.UseWebSockets();

app.MapHub<ChatHub>("/chat");

app.Run();