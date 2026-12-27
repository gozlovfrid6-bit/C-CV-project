using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public static class NotificationService
    {
        public static void Send(User user, string message)
        {
            Notification notification = new Notification();
            notification.Message = message;
            notification.Date = DateTime.Now;
            user.Notifications.Add(notification);
            LogService.Write("Bildiris gonderildi: " + user.Username);
        }

        public static void Show(Database db, User user)
        {
            LogService.Write(user.Username + " bildirislere baxdi");

            if (user.Notifications.Count == 0)
            {
                Console.WriteLine("Bildiris yoxdur.");
                return;
            }

            for (int i = 0; i < user.Notifications.Count; i++)
            {
                Notification n = user.Notifications[i];
                string status = n.IsRead ? "" : "[YENI] ";
                Console.WriteLine($"{status}{n.Date:dd.MM.yyyy HH:mm} - {n.Message}");
                n.IsRead = true;
            }

            FileService.Save(db);
        }
    }
}
