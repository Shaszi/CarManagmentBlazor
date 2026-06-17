using Microsoft.AspNetCore.SignalR;

namespace BlazorApp1.Hubs
{
    public class CarHub : Hub
    {
        // Klienci łączą się z hubem i nasłuchują na zdarzenie "CarsChanged".
        // Serwer wysyła to zdarzenie przez IHubContext<CarHub> po każdej operacji CRUD.
    }
}
