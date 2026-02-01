using NotificationSystemSOLID.application.domain;
using NotificationSystemSOLID.application.repositories.@interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.repositories.@interface
{
    public class ReadUserRepositories : IReadUserRepositories
    {
        public User GetUserById(int id)
        {
           var db = new DataBase();
           return db.GetDBDictionary()[id];
        }

        public User GetUserByName(string name)
        {
           var db = new DataBase();
           var users = db.GetDBDictionary().Values;
           foreach (var user in users)
           {
               if (user.Name == name)
               {
                   return user;
               }
           }
           return null;
        }
    }
}
