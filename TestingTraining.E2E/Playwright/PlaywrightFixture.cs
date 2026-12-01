using Microsoft.Playwright;
using Xunit.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingTraining.E2E.Playwright
{
    public class PlaywrightFixture : IAsyncLifetime
    {
        public IPlaywright? Playwright { get; private set; }
        public IBrowser? Browser { get; private set; }

        public IBrowserContext? BrowserContext { get; private set; }
        async Task IAsyncLifetime.InitializeAsync()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            BrowserContext = await Browser.NewContextAsync();
            await BrowserContext.Tracing.StartAsync(new()
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
        }

        async Task IAsyncLifetime.DisposeAsync()
        {

            await BrowserContext.Tracing.StopAsync(new()
            {
                Path = "trace.zip"
            });

            await BrowserContext.CloseAsync();

            if (Browser != null) await Browser.DisposeAsync();
            Playwright?.Dispose();

            await Browser.CloseAsync();

        }
    }
}
