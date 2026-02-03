# Testing in .NET

## Learning Objectives

- Write unit tests with xUnit
- Understand test organization and naming
- Master mocking with Moq
- Learn about test-driven development (TDD)
- Understand integration testing
- Learn about code coverage

## Key Concepts

### xUnit Framework

```csharp
[Fact]
public void TestMethod()
{
    // Arrange
    var calculator = new Calculator();
    
    // Act
    int result = calculator.Add(2, 3);
    
    // Assert
    Assert.Equal(5, result);
}
```

### Test Attributes

- `[Fact]` - Single test
- `[Theory]` - Parameterized test
- `[InlineData]` - Test data

### Mocking with Moq

```csharp
var mock = new Mock<IRepository>();
mock.Setup(r => r.Get(1)).Returns(new Product());
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [xUnit Documentation](https://xunit.net/)
- [Moq Documentation](https://github.com/moq/moq4)
