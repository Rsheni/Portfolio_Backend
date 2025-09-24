using Application.Interfaces;

namespace Infrastructure.Services
{
    public class PingService : IPingService
    {
        public string GetPong()
        {
            // This message proves the call reached the Infrastructure layer
            return "Pong! Response from the Infrastructure layer.";
        }
    }
}