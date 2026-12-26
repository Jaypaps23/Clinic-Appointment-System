using System.Collections.Generic;
using NUnit.Framework;

namespace Quvantic.PlaywrightTests.Utils;

public static class LoginTestData
{
    public static IEnumerable<TestCaseData> InvalidLoginCases()
    {
        yield return new TestCaseData(
            "locked_out_user", TestConfig.Password, "locked out");

        yield return new TestCaseData(
            "", TestConfig.Password, "Username is required");

        yield return new TestCaseData(
            TestConfig.StandardUser, "", "Password is required");

        yield return new TestCaseData(
            "bad_user", "bad_pass", "do not match");
    }
}
