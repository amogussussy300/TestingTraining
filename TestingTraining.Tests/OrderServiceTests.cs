using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestingTraining.Domain;
using Moq;
using Xunit;



namespace TestingTraining.Tests
{
    public class OrderServiceTests
    {
        public static IEnumerable<object[]> TestCases => new List<object[]>
            {
                new object[] {"0", 10, 100},
                new object[] {"0", 0, 0 },
                new object[] {"-1", 10, 20},
                new object[] {"1", 100, 1000},
                new object[] {"2", 0, 10},
                new object[] {"2", 1, 100}
            };

        [Theory]
        [InlineData("1", 1, 1)]
        public void OrderPlaceTimesOnceTest(string orderId, int quantity, decimal price)
        {
            var mockRepo = new Mock<IOrderRepository>();
            var OrderService = new OrderService(mockRepo.Object);

            OrderService.Place(orderId, quantity, price);

            mockRepo.Verify
            (
                x => x.Save(orderId), Times.Once
            );
        }

    }
}
