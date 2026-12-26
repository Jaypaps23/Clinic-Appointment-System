using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using Quvantic.PlaywrightTests.Utils;

namespace Quvantic.PlaywrightTests.Tests.Auth;

[TestFixture]
[Category("smoke")]
[Parallelizable(ParallelScope.Self)]
public class LoginTests : BaseTest
{
    [SetUp]
    public async Task NavigateToLogin()
    {
        await LoginPage.Navigate();
    }


    // Inline rows: two cases, each supplying three method arguments.
    [TestCase("", "example_password", "Username is required")]
    [TestCase("standard_user", "", "Password is required")]
    public async Task InvalidLogin_InlineCases_ShowsError(
        string username, string password, string expectedError)
    {
        await LoginPage.Login(username, password);
        var error = await LoginPage.GetErrorMessage();
        error.Should().Contain(expectedError);
    }

    // External source: four cases supplied by Utils/LoginTestData.cs.
    [TestCaseSource(typeof(LoginTestData), nameof(LoginTestData.InvalidLoginCases))]
    public async Task InvalidLogin_SourceCases_ShowsError(
        string username, string password, string expectedError)
    {
        await LoginPage.Login(username, password);
        var error = await LoginPage.GetErrorMessage();
        error.Should().Contain(expectedError);
    }

    [Test]
    [Description("Standard user can log in successfully")]
    public async Task ValidLogin_NavigatesToInventory()
    {
        await LoginPage.Login(TestConfig.StandardUser, TestConfig.Password);
        var url = await LoginPage.GetCurrentUrl();
        url.Should().Contain("inventory");
    }
}
