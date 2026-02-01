using NotificationSystemSOLID.application.domain;
using NotificationSystemSOLID.application.repositories.@interface;
using NotificationSystemSOLID.application.senders.@interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.senders
{
    public class SmsSender : INotificationSender
    {
        IReadUserRepositories _userRepository;
        public SmsSender(IReadUserRepositories readUserRepositories) 
        {
            _userRepository = readUserRepositories;
        }
        public void SendNotification(int userId, Message message)
        {
            var user = _userRepository.GetUserById(userId);
            Console.WriteLine($"Sending SMS to {user.PhoneNumber} with Title: {message.Title} and Body: {message.Body}");
        }
    }
}
