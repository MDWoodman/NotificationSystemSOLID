using NotificationSystemSOLID.application.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.senders.@interface
{
    public interface INotificationSender
    {
        void SendNotification(int userId,Message message);
    }
}
