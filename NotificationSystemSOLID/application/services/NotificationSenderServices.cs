using NotificationSystemSOLID.application.domain;
using NotificationSystemSOLID.application.repositories.@interface;
using NotificationSystemSOLID.application.senders.@interface;
using NotificationSystemSOLID.application.services.@interface;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Object;

namespace NotificationSystemSOLID.application.services
{
    public class NotificationSenderServices : INotificationSenderServices
    {
        INotificationSender _notificationSender;
        public NotificationSenderServices(INotificationSender notificationSender) 
        { 
            _notificationSender = notificationSender;

        }
        public void SendNotificationToUser(int userId, Message message)
        {
            _notificationSender.SendNotification( userId, message);
        }
    }
}
