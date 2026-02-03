module FunctionalProgramming.Examples

open System

// Pure functions
let square x = x * x
let add x y = x + y

// Function composition
let addOne x = x + 1
let multiplyByTwo x = x * 2
let composed = addOne >> multiplyByTwo  // (x + 1) * 2

// Higher-order functions
let apply f x = f x
let twice f x = f (f x)

// Currying and partial application
let addThree = add 3  // Partially applied function
let multiply x y = x * y
let double = multiply 2  // Partially applied

// Recursive functions
let rec factorial n =
    if n <= 1 then 1
    else n * factorial (n - 1)

let rec fibonacci n =
    match n with
    | 0 -> 0
    | 1 -> 1
    | _ -> fibonacci (n - 1) + fibonacci (n - 2)

[<EntryPoint>]
let main argv =
    printfn "=== Functional Programming Examples ===\n"
    
    printfn "1. Pure Functions:"
    printfn "   square 5 = %d" (square 5)
    printfn "   add 3 4 = %d" (add 3 4)
    
    printfn "\n2. Function Composition:"
    printfn "   composed 5 = %d" (composed 5)  // (5 + 1) * 2 = 12
    
    printfn "\n3. Higher-Order Functions:"
    printfn "   apply square 4 = %d" (apply square 4)
    printfn "   twice addOne 5 = %d" (twice addOne 5)
    
    printfn "\n4. Partial Application:"
    printfn "   addThree 7 = %d" (addThree 7)  // 3 + 7 = 10
    printfn "   double 8 = %d" (double 8)  // 2 * 8 = 16
    
    printfn "\n5. Recursion:"
    printfn "   factorial 5 = %d" (factorial 5)
    printfn "   fibonacci 7 = %d" (fibonacci 7)
    
    0
