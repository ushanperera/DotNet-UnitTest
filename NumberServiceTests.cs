using Moq;
using Xunit;
using System.Collections.Generic;

namespace MyApp.Tests
{
    public class NumberServiceTests
    {
        [Fact]
        public void SumFirstTwoNumbers_ReturnsSumOfFirstTwoNumbers()
        {
            // Arrange
            var mockRepo = new Mock<INumberRepository>();

            // Mock returns a list of numbers
            mockRepo.Setup(r => r.GetNumbers()).Returns(new List<int> { 10, 20, 30 });

            var service = new NumberService(mockRepo.Object);

            // Act
            int result = service.SumFirstTwoNumbers();

            // Assert
            Assert.Equal(30, result); // 10 + 20 = 30

            // Verify GetNumbers() was called exactly once
            //mockRepo.Verify(r => r.GetNumbers(), Times.Once);
        }

        [Fact]
        public void SumFirstTwoNumbers_ReturnsZero_WhenLessThanTwoNumbers()
        {
            // Arrange
            var mockRepo = new Mock<INumberRepository>();
            mockRepo.Setup(r => r.GetNumbers()).Returns(new List<int> { 5 }); // only 1 number

            var service = new NumberService(mockRepo.Object);

            // Act
            int result = service.SumFirstTwoNumbers();

            // Assert
            Assert.Equal(0, result);
        }
    }
}
