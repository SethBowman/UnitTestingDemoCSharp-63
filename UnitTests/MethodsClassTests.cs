using MainProject;

namespace UnitTests;

public class MethodsClassTests
{
    [Theory]
    [InlineData("Seth", "Hello, Seth!")]
    [InlineData("John", "Hello, John!")]
    [InlineData("", "Hello!")]
    [InlineData(null, "Hello!")]
    public void GreetTest(string name, string expected)
    {
        //Arrange
        var methodsClass = new MethodsClass();
        //Act
        var actual = methodsClass.Greet(name);
        //Assert
        Assert.Equal(expected, actual);
    }
}