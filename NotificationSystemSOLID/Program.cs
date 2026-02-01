// See https://aka.ms/new-console-template for more information
using NotificationSystemSOLID.application.domain;
using NotificationSystemSOLID.application.repositories.@interface;
using NotificationSystemSOLID.application.senders;
using NotificationSystemSOLID.application.services;

Console.WriteLine("Hello, World!");

var readUserRepositories = new ReadUserRepositories();
var emailsender = new EmailSender(readUserRepositories);
var smsSender = new SmsSender(readUserRepositories);
var message = new Message("Welcome", "Hello! This is a notification message.");

var notificationService = new NotificationSenderServices(emailsender);