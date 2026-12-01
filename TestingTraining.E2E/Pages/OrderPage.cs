using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingTraining.E2E.Pages
{
    public class OrderPage
    {

        private readonly IPage _page;
        private readonly ILocator _quantityInput;
        private readonly ILocator _priceInput;
        private readonly ILocator _submitButton;
        private readonly ILocator _result;
        private readonly string _url;

        public OrderPage(IPage page, string url)
        {
            _page = page;
            _url = url;
            _quantityInput = _page.Locator("id=quantity");
            _priceInput = _page.Locator("id=price");
            _submitButton = _page.Locator("id=submit");
            _result = _page.Locator("id=result");
        }

        public async Task OpenAsync()
        {
            await _page.GotoAsync(_url);
        }

        public async Task<string> SubmitOrder(string quantity, string price)
        {
            await _quantityInput.FillAsync(quantity);
            await _priceInput.FillAsync(price);
            await _submitButton.ClickAsync();

            return await _result.InnerTextAsync();
        }
    }
}
