using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Amiasea.Tannin.Core.Test;

[Collection(ApplicationTestCollection.Name)]
public sealed class HomePageTests : PageTest,
    IClassFixture<CoreApplicationTestFixture>
{
    private readonly CoreApplicationTestFixture _fixture;

    public HomePageTests(CoreApplicationTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task HomePage_ShouldRender()
    {
        await Page.GotoAsync($"{_fixture.Output.Ui}/core");


        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Core Capability Home"
            }))
            .ToBeVisibleAsync();
    }
}