using Lectern.App;
using Microsoft.Extensions.Configuration;

namespace Lectern.Tests;

public class SettingsTests
{
    [Fact]
    public void The_delivered_settings_are_the_rules_of_the_town()
    {
        Settings settings = Assert.IsType<Settings>(Settings.Read(Delivered().Build()).Value);
        Assert.Equal(new Policy(), settings.Policy);
        Assert.Equal((new Uri("https://openlibrary.org/"), TimeSpan.FromSeconds(1), 4), (settings.Address, settings.Distance, settings.Workers));
    }

    [Fact]
    public void One_number_can_be_changed()
    {
        Settings settings = Assert.IsType<Settings>(Read("Policy:BookDays=28", "Service:Address=http://localhost:5000").Value);
        Assert.Equal(new Policy(BookDays: 28), settings.Policy);
        Assert.Equal(new Uri("http://localhost:5000/"), settings.Address);      // the slash at the end is added
    }

    [Theory]
    [InlineData("Policy:BookDays=0", "Policy:BookDays: '0' is not a whole number from 1 to 365")]
    [InlineData("Policy:AdultLimit=five", "Policy:AdultLimit: 'five' is not a whole number from 0 to 1000")]
    [InlineData("Policy:FeePerDay=0.125", "Policy:FeePerDay: '0.125' is not an amount from 0 to 10000 with at most two decimals")]
    [InlineData("Policy:FeePerDay=-1", "Policy:FeePerDay: '-1' is not an amount from 0 to 10000 with at most two decimals")]
    [InlineData("Policy:BookDay=28", "Policy:BookDay: there is no such setting")]
    [InlineData("Policy:GameDays", "Policy:GameDays: the value is missing")]
    [InlineData("Policy=28", "Policy: '28' stands where a group of settings belongs")]
    [InlineData("Foldr=books", "Foldr: there is no such setting")]
    [InlineData("Folder= ", "Folder: ' ' is not the name of a folder")]
    [InlineData("Service:Address=openlibrary.org", "Service:Address: 'openlibrary.org' is not an address that begins with https://")]
    [InlineData("Service:Address=http://openlibrary.org/", "Service:Address: 'http://openlibrary.org/' is not an address that begins with https://")]
    [InlineData("Service:SecondsBetween=NaN", "Service:SecondsBetween: 'NaN' is not a number from 0 to 60")]
    [InlineData("Service:Workers=0", "Service:Workers: '0' is not a whole number from 1 to 16")]
    [InlineData("Logging:LogLevel:Default=Loud", "Logging:LogLevel:Default: 'Loud' is not a level of the log")]
    [InlineData("Logging:LogLevel:Default=99", "Logging:LogLevel:Default: '99' is not a level of the log")]
    [InlineData("Logging:LogLevl=Debug", "Logging:LogLevl: there is no such setting")]
    public void A_wrong_value_is_a_problem(string setting, string expected) =>
        Assert.Equal(expected, Assert.Single(Assert.IsType<WrongSettings>(Read(setting).Value).Problems).Message);

    [Fact]
    public void All_the_problems_are_reported_at_once() =>
        Assert.Equal(
            ["Foldr", "Policy:AdultLimit", "Policy:BookDay", "Policy:BookDays", "Policy:ChildLimit", "Service:Workers"],
            Assert.IsType<WrongSettings>(
                Read("Policy:BookDays=0", "Policy:AdultLimit=five", "Policy:ChildLimit=six", "Policy:BookDay=28", "Service:Workers=99", "Foldr=books").Value)
                .Problems.Select(problem => problem.Message.Split(": ")[0]));

    private static SettingsResult Read(params string[] settings) => Settings.Read(Delivered()
        .AddInMemoryCollection(settings.Select(setting => setting.Split('=')).Select(pair => KeyValuePair.Create(pair[0], pair.ElementAtOrDefault(1)))).Build());

    // The file that lies next to the program
    private static IConfigurationBuilder Delivered() => new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json");
}
