namespace Cms.WebApi.Models
{
    public class WebsocketClient
    {
        public string? ClientId { get; set; }
        public System.Net.WebSockets.WebSocket? WSocket { get; set; }

        public string? RoomNo { get; set; }
    }
}
