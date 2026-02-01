using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.domain
{
    public class Sms
    {
        public string PhoneNumber { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
    }
}
