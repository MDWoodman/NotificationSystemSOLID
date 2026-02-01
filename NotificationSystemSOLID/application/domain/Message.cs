using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.domain
{
    public class Message
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public Message(string title, string body)
        {
            Title = title;
            Body = body;
        }

        public void SetTitle(string title)
        {
            Title = title;
        }
        public void SetBody(string body)
        {
            Body = body;
        }

        public Message Clone()
        {
            return (Message)this.MemberwiseClone();
        }
    }
}
