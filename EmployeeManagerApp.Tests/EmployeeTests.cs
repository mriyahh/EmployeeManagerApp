using NUnit.Framework;
using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_WithValidSalary_ReturnsCorrectBonus()
        {
            // Arrange
            Employee employee = new Employee
            {
                Salary = 50000m
            };

            decimal expectedBonus = 5000m;

            // Act
            decimal actualBonus = employee.CalculateAnnualBonus();

            // Assert
            Assert.That(actualBonus, Is.EqualTo(expectedBonus));
        }

        [Test]
        public void CalculateAnnualBonus_WithZeroSalary_ReturnsZero()
        {
            // Arrange
            Employee employee = new Employee
            {
                Salary = 0m
            };

            decimal expectedBonus = 0m;

            // Act
            decimal actualBonus = employee.CalculateAnnualBonus();

            // Assert
            Assert.That(actualBonus, Is.EqualTo(expectedBonus));
        }
    }
}