using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestingTraining.E2E.Pages;
using TestingTraining.E2E.Playwright;

namespace TestingTraining.E2E.Tests
{
    public class OrderPageTests : IClassFixture<PlaywrightFixture>
    {

        private readonly PlaywrightFixture _fixture;
        private readonly string url;

        public OrderPageTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
            url = "http://localhost:5000";
        }

        [Fact]
        public async Task TestEndToEnd()
        {
            await using IPage page = await _fixture.BrowserContext.NewPageAsync();
            OrderPage PlaywrightInstance = new OrderPage(page, url);
            await PlaywrightInstance.OpenAsync();

            string quantity = "10";
            string price = "100";
            var order = await PlaywrightInstance.SubmitOrder(quantity, price);
            string stringOrder = order.ToString();

            Assert.Contains("900", stringOrder);
        }

        [Fact]

        public async Task TestEmptyFieldsEndToEnd()
        {
            await using IPage page = await _fixture.BrowserContext.NewPageAsync();
            OrderPage PlaywrightInstance = new OrderPage(page, url);
            await PlaywrightInstance.OpenAsync();

            string quantity = "";
            string price = "";
            var order = await PlaywrightInstance.SubmitOrder(quantity, price);
            string stringOrder = order.ToString();

            Assert.Contains("Введите", stringOrder);
        }
    }
}
