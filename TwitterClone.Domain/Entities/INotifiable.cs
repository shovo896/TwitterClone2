namespace TwitterClone.Coursework.Domain.Entities;

using TwitterClone.Coursework.Domain.Notifications;

public interface INotifiable
{
    void AddNotification(Notification notification);
    void ReadNotification(Notification notification);
}
