module FSharpBasics.Examples

open System

// Basic let bindings
let name = "Alice"
let age = 25
let height = 5.9

// Functions
let greet name = $"Hello, {name}!"
let add x y = x + y
let multiply x y = x * y

// Type annotations (optional)
let divide (x: float) (y: float) : float = x / y

// Main function
[<EntryPoint>]
let main argv =
    printfn "=== F# Basics Examples ===\n"
    
    // Print values
    printfn "1. Basic Values:"
    printfn "   Name: %s" name
    printfn "   Age: %d" age
    printfn "   Height: %.1f" height
    
    // Function calls
    printfn "\n2. Functions:"
    printfn "   %s" (greet "World")
    printfn "   Add 5 + 3 = %d" (add 5 3)
    printfn "   Multiply 4 * 7 = %d" (multiply 4 7)
    printfn "   Divide 10.0 / 2.0 = %.2f" (divide 10.0 2.0)
    
    // Type inference
    printfn "\n3. Type Inference:"
    let inferredInt = 42
    let inferredString = "Hello"
    let inferredFloat = 3.14
    printfn "   inferredInt: %A" inferredInt
    printfn "   inferredString: %A" inferredString
    printfn "   inferredFloat: %A" inferredFloat
    
    0 // Exit code
