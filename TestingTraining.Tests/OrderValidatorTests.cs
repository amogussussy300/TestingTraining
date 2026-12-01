using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestingTraining.Domain;

namespace TestingTraining.Tests
{

    public class OrderValidatorTests
    {

        public static TheoryData<int, decimal, bool> IsValidCases => new()
        {
            { 1, 100, true },
            { 0, 100, false },
            { -1, 100, false },
            { 1, 0, false },
            { 1, -5, false }
        };

        [Theory]
        [MemberData(nameof(IsValidCases))]
        public void IsValid_RejectsInvalidQuantityAndPrice(int quantity, decimal price, bool expected) => Assert.Equal(expected, OrderValidator.IsValid(quantity, price));

    }
}
