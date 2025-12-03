using Microsoft.AspNetCore.SignalR;

namespace SimpleSignalRServer.Hubs
{
    public class ContentHub : Hub
    {
        public async Task SendHtmlContent(string htmlContent)
        {
            await Clients.All.SendAsync("UpdateSupportContent", htmlContent);
        }
    }
}


