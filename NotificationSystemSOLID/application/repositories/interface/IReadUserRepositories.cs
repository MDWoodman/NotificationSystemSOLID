using NotificationSystemSOLID.application.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationSystemSOLID.application.repositories.@interface
{
    public interface IReadUserRepositories
    {
        User GetUserById(int id);
        User GetUserByName(string name);
    }
}
