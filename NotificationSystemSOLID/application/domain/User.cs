using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.domain
{
    public class User
    {
        private int id;
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public User( int Id , string name, string email, string phoneNumber)
        {
            id = Id;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}
