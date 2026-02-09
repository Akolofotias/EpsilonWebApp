using EpsilonWebApp.Models;
using EpsilonWebApp.Services;
using Xunit;

namespace EpsilonWebApp.Tests
{
    public class NamePrinterTests
    {
        [Fact]
        public void PrintName_WithEmployee_PrintsName()
        {
            var printer = new NamePrinter();
            var employee = new Employee { Name = "Makis Papageorgiou" };

            var result = printer.PrintName(employee);

            Assert.Equal("Makis Papageorgiou", result);
        }

        [Fact]
        public void PrintName_WithManager_PrintsName()
        {
            var printer = new NamePrinter();
            var manager = new Manager { Name = "Giorgos oikonomou" };

            var result = printer.PrintName(manager);

            Assert.Equal("Giorgos oikonomou", result);
        }
    }
}