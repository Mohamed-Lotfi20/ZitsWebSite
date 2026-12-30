using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace companyZITS.Api.Hubs
{
    [Authorize]
    public class DeliveryOrdersHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var driverIdClaim = Context.User?.FindFirst("driverId")?.Value;
            var companyIdClaim = Context.User?.FindFirst("deliveryCompanyId")?.Value;

            if (int.TryParse(driverIdClaim, out int driverId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Driver_{driverId}");
            }
            else if (int.TryParse(companyIdClaim, out int companyId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Company_{companyId}");
            }

            await base.OnConnectedAsync();
        }
    }
}
