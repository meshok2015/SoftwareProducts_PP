using shoping;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace UnitTest
{
    [TestClass]
    public class OrderValidatorTests
    {
        [TestMethod]
        public void CheckCustomerId_ValidId_ReturnsTrue()
        {
            // Arrange
            OrderValidator validator = new OrderValidator();
            int validId = 101; // Пример валидного ID клиента
                               // Act
            bool result = validator.CheckCustomerId(validId);
            // Assert
            Assert.IsTrue(result, $"CustomerId {validId} должен быть валидным.");
        }
        [TestMethod]
        public void CheckCustomerId_InvalidId_ReturnsFalse()
        {
            // Arrange
            OrderValidator validator = new OrderValidator();
            int invalidId = 999; // Пример невалидного ID клиента
                                 // Act
            bool result = validator.CheckCustomerId(invalidId);
            // Assert
            Assert.IsFalse(result, $"CustomerId {invalidId} не должен быть валидным.");
        }

        [TestMethod]
        public void IsOrderValid_NullOrder_ReturnsFalse()
        {
            var validator = new OrderValidator();
            Assert.IsFalse(validator.IsOrderValid(null));
        }

        [TestMethod]
        public void IsOrderValid_OrderWithoutItems_ReturnsFalse()
        {
            var validator = new OrderValidator();
            var order = new Order { CustomerId = 101, Items = new List<OrderItem>() };
            Assert.IsFalse(validator.IsOrderValid(order));
        }

        [TestMethod]
        public void IsOrderValid_OrderWithNegativePrice_ReturnsFalse()
        {
            var validator = new OrderValidator();
            var order = new Order
            {
                CustomerId = 101,
                Items = new List<OrderItem> { new OrderItem { ProductId = 1, Quantity = 1, UnitPrice = -5 } },
                TotalAmount = -5
            };
            Assert.IsFalse(validator.IsOrderValid(order));
        }

        [TestMethod]
        public void IsOrderValid_ValidOrder_ReturnsTrue()
        {
            var validator = new OrderValidator();
            var order = new Order
            {
                CustomerId = 101,
                Items = new List<OrderItem> { new OrderItem { ProductId = 1, Quantity = 2, UnitPrice = 50 } },
                TotalAmount = 100
            };
            Assert.IsTrue(validator.IsOrderValid(order));
        }
    }
}