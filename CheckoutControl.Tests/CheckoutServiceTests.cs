using CheckoutControl.Core;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.
    // 1) [TestCase] за 99, 100 и 101
    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_ShouldReturnExpectedResult(
    decimal amount, bool expectedResult)
    {
        var service = new CheckoutService(null!);
        bool result = service.IsFreeDelivery(amount);
        Assert.That(result, Is.EqualTo(expectedResult));
    }

   


    // 2) Assert.Throws при отрицателна сума
    [Test]
    public void IsFreeDelivery_NegativeAmount_ShouldThrowArgumentOutOfRangeException()
    {
        var service = new CheckoutService(null!);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.IsFreeDelivery(-1m));
    }
    // 3) Setup / Returns + Assert.That за промокод SAVE10
    
    [Test]
    public void CalculateFinalPrice_Returns70()
    {
        var mock = new Mock<IDiscountService>();

        mock.Setup(x => x.GetDiscount("SAVE10"))
            .Returns(10m);

        var service = new CheckoutService(mock.Object);

        decimal result = service.CalculateFinalPrice(80m, "SAVE10");

        Assert.That(result, Is.EqualTo(70m));
        mock.Verify(x => x.GetDiscount("SAVE10"), Times.Once());
    }
    // 4) Verify / Times.Once за SAVE10
    // 5) Verify / Times.Never за празен промокод

    [Test]
    public void CalculateFinalPrice_EmptyPromoCode_ReturnsFullPrice()
    {

        var mock = new Mock<IDiscountService>();

        var service = new CheckoutService(mock.Object);
        decimal result = service.CalculateFinalPrice(80m, "");

        Assert.That(result, Is.EqualTo(80m));
        mock.Verify(x => x.GetDiscount(It.IsAny<string>()), Times.Never());
    }
}
