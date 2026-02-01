using NotificationSystemSOLID.application.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.services.@interface
{
    public interface INotificationSenderServices
    {
        void SendNotificationToUser(int userId, Message messag);
    }
}
