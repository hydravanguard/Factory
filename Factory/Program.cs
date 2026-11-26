
using System;

// Спільний інтерфейс для сповіщень
interface INotification
{
    void Send(string message);
}

// Сповіщення електронною поштою
class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("Email: " + message);
    }
}

// Сповіщення через SMS
class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("SMS: " + message);
    }
}

// Базовий клас-творець
abstract class NotificationCreator
{
    public abstract INotification CreateNotification();
}

// Творець Email-сповіщень
class EmailCreator : NotificationCreator
{
    public override INotification CreateNotification()
    {
        return new EmailNotification();
    }
}

// Творець SMS-сповіщень
class SmsCreator : NotificationCreator
{
    public override INotification CreateNotification()
    {
        return new SmsNotification();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== ФАБРИЧНИЙ МЕТОД ===");
        Console.WriteLine("1. Email");
        Console.WriteLine("2. SMS");

        Console.Write("Оберіть тип сповіщення: ");
        string choice = Console.ReadLine();

        NotificationCreator creator;

        switch (choice)
        {
            case "1":
                creator = new EmailCreator();
                break;

            case "2":
                creator = new SmsCreator();
                break;

            default:
                Console.WriteLine("Невірний вибір!");
                return;
        }

        Console.Write("Введіть текст повідомлення: ");
        string message = Console.ReadLine();

        INotification notification =
            creator.CreateNotification();

        notification.Send(message);
    }
}
