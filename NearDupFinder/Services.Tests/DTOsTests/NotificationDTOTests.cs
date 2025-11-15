using Domain;
using Services.DTOs;

namespace ServicesTests.DTOsTests
{
    [TestClass]
    public class NotificationDtoTests
    {
        [TestMethod]
        public void ToDto_ShouldMapAllFieldsAndCreateMessage()
        {
            // Arrange
            var user = new User();
            var item = new Item { Title = "Monitor 24\"" };
            var notif = new Notification(user, item)
            {
                Id = 5,
                IsRead = false
            };

            // Act
            var dto = NotificationDto.ToDto(notif);

            // Assert
            Assert.AreEqual(notif.Id, dto.Id);
            Assert.AreEqual(notif.Date, dto.Date);
            Assert.AreEqual(notif.IsRead, dto.IsRead);
            Assert.AreEqual("Monitor 24\"", dto.ItemTitle);
            Assert.IsTrue(dto.Message.Contains("Monitor 24\""));
        }
        
        [TestMethod]
        public void GetAllNotificationDto_ShouldMapListCorrectly()
        {
            var user = new User();
            var list = new List<Notification>
            {
                new Notification(user, new Item { Title = "Item 1" }),
                new Notification(user, new Item { Title = "Item 2" })
            };

            var dtos = NotificationDto.GetAllNotificationDto(list);

            Assert.AreEqual(2, dtos.Count);
            Assert.AreEqual("Item 1", dtos[0].ItemTitle);
            Assert.AreEqual("Item 2", dtos[1].ItemTitle);
        }

    }
}