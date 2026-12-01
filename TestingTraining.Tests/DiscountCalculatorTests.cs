using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestingTraining.Domain;

namespace TestingTraining.Tests
{
    public class DiscountCalculatorTests
    {
        public static IEnumerable<object[]> BoundaryCases => new List<object[]>
        {
            new object[] { 0m, 0m },
            new object[] { 999.99m, 0m },
            new object[] { 1000m, 100m },
            new object[] { 1000.01m, 100.001m }
        };

        [Fact]
        public void AssertNoDiscountBelow() // должен фейлить ибо в коде вообще возвращается 0 когда скидки нет, хотя по факту должен быть value
        {
            decimal value = 999m;

            decimal result = DiscountCalculator.Calculate(value);

            Assert.Equal(0, result);
        }

        [Fact]
        public void AssertDiscountEqual() // должен фейлить ибо в коде невключительно
        {
            decimal value = 1000m;

            decimal result = DiscountCalculator.Calculate(value);

            Assert.Equal(value / 10, result);
        }

        [Fact]
        public void AssertDiscountAbove() // должен пройти ибо сумма больше лимита в коде
        {
            decimal value = 10000m;
            decimal result = DiscountCalculator.Calculate(value);
            Assert.Equal(value / 10, result);
        }

        [Theory]
        [MemberData(nameof(BoundaryCases))]
        public void Calculate_AppliesDiscount_AtBoundaries(decimal total, decimal expected) => Assert.Equal(expected, DiscountCalculator.Calculate(total));
    }
}
