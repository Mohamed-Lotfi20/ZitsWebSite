using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.EF.Helpers
{
    public class SignalRHelpr : Hub
    {
        public async Task SendNotification(string title, string message, object data)
        {
            await Clients.All.SendAsync("ReceiveNotification", title, message, data);
        }
        public async Task JoinDeliveryCompanyGroup(int deliveryCompanyId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"DeliveryCompany_{deliveryCompanyId}");
        }

        public async Task LeaveDeliveryCompanyGroup(int deliveryCompanyId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"DeliveryCompany_{deliveryCompanyId}");
        }

        public override async Task OnConnectedAsync()
        {
            var deliveryCompanyId = Context.User?.FindFirst("DeliveryCompanyId")?.Value;
            if (!string.IsNullOrEmpty(deliveryCompanyId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"DeliveryCompany_{deliveryCompanyId}");
            }

            await base.OnConnectedAsync();
        }
    }
}