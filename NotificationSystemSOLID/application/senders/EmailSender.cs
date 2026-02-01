using NotificationSystemSOLID.application.domain;
using NotificationSystemSOLID.application.repositories.@interface;
using NotificationSystemSOLID.application.senders.@interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.senders
{
    public class EmailSender : INotificationSender
    {
        IReadUserRepositories _userRepository;     
        public EmailSender(IReadUserRepositories userRepository)
        { 
            _userRepository = userRepository;
        }
        public void SendNotification(int userId, Message message)
        {
            var user = _userRepository.GetUserById(userId);
            Console.WriteLine($"Sending Email to {user.Email} with Title: {message.Title} and Body: {message.Body}");
        }
    }
}
