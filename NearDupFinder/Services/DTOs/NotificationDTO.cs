using Domain;

namespace Services.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }

        // Mensaje generado dinámicamente
        public string Message { get; set; } = null!;

        public bool IsRead { get; set; }

        public DateTime Date { get; set; }

        public string ItemTitle { get; set; } = null!;

        // ------------------- MAPEO: DOMAIN → DTO -------------------
        public static NotificationDto ToDto(Notification n)
        {
            return new NotificationDto
            {
                Id = n.Id,
                Date = n.Date,
                IsRead = n.IsRead,
                ItemTitle = n.Item.Title,
                Message = CreateMessage(n)
            };
        }
        
        private static string CreateMessage(Notification n)
        {
            return $"El item '{n.Item.Title}' tiene el stock por debajo del umbral.";
        }
        
        public static List<NotificationDto> GetAllNotificationDto(List<Notification> notifications)
        {
            return notifications.Select(ToDto).ToList();
        }
    }
}