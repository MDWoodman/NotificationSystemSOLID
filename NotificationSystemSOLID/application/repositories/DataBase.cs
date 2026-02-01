using NotificationSystemSOLID.application.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.repositories
{
    public class DataBase
    {
        Dictionary<int, User> _data = new Dictionary<int, User>();
        // Simulating a database connection
        public DataBase() 
        {
        _data.Add(1, new User(1,  "Alice", "alic@gmail.com" ,"1234567890"));
        _data.Add(2, new User(2, "Bob",  "Bob@gmail.com" , "0987654321"));
        }
        public Dictionary<int, User> GetDBDictionary()
        {
            return _data;
        }

    }
}
