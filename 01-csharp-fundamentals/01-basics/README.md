# C# Basics: Variables, Types, and Operators

## Learning Objectives

- Understand C# data types (value types and reference types)
- Learn about variables and constants
- Master operators (arithmetic, comparison, logical)
- Understand type conversion and casting
- Learn about nullable types

## Key Concepts

### Data Types

**Value Types:**
- `int`, `long`, `short`, `byte`
- `float`, `double`, `decimal`
- `bool`, `char`
- `struct`, `enum`

**Reference Types:**
- `string`
- `object`
- `class`, `interface`, `delegate`, `array`

### Variables and Constants

```csharp
// Variable declaration
int age = 25;
string name = "John";

// Constant
const double Pi = 3.14159;

// Implicit typing with var
var count = 10; // Compiler infers int
```

### Operators

- **Arithmetic**: `+`, `-`, `*`, `/`, `%`, `++`, `--`
- **Comparison**: `==`, `!=`, `<`, `>`, `<=`, `>=`
- **Logical**: `&&`, `||`, `!`
- **Assignment**: `=`, `+=`, `-=`, `*=`, `/=`, `%=`
- **Null-coalescing**: `??`, `??=`

### Type Conversion

```csharp
// Implicit conversion (safe)
int i = 10;
long l = i;

// Explicit conversion (cast)
double d = 3.14;
int i = (int)d;

// Using Convert class
string str = "123";
int num = Convert.ToInt32(str);
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder. Try solving them before looking at solutions.

## Further Reading

- [C# Types](https://docs.microsoft.com/dotnet/csharp/language-reference/builtin-types/built-in-types)
- [C# Operators](https://docs.microsoft.com/dotnet/csharp/language-reference/operators/)
