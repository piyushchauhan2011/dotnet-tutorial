module PatternMatching.Examples

open System

// Discriminated Union
type Shape =
    | Circle of radius: float
    | Rectangle of width: float * height: float
    | Square of side: float

// Pattern matching with discriminated unions
let area shape =
    match shape with
    | Circle r -> System.Math.PI * r * r
    | Rectangle (w, h) -> w * h
    | Square s -> s * s

// Pattern matching with values
let describeNumber n =
    match n with
    | 0 -> "Zero"
    | 1 -> "One"
    | 2 -> "Two"
    | n when n < 0 -> "Negative"
    | n when n > 100 -> "Large"
    | _ -> "Other"

// Pattern matching with lists
let describeList list =
    match list with
    | [] -> "Empty"
    | [x] -> $"Single element: {x}"
    | [x; y] -> $"Two elements: {x}, {y}"
    | head::tail -> $"Head: {head}, Tail length: {List.length tail}"

// Option type pattern matching
let safeDivide x y =
    if y = 0.0 then None
    else Some (x / y)

let printResult result =
    match result with
    | Some value -> printfn "Result: %.2f" value
    | None -> printfn "Cannot divide by zero"

[<EntryPoint>]
let main argv =
    printfn "=== Pattern Matching Examples ===\n"
    
    printfn "1. Discriminated Unions:"
    let circle = Circle 5.0
    let rectangle = Rectangle (4.0, 6.0)
    let square = Square 3.0
    
    printfn "   Circle area: %.2f" (area circle)
    printfn "   Rectangle area: %.2f" (area rectangle)
    printfn "   Square area: %.2f" (area square)
    
    printfn "\n2. Value Pattern Matching:"
    printfn "   describeNumber 0: %s" (describeNumber 0)
    printfn "   describeNumber 5: %s" (describeNumber 5)
    printfn "   describeNumber -5: %s" (describeNumber -5)
    
    printfn "\n3. List Pattern Matching:"
    printfn "   %s" (describeList [])
    printfn "   %s" (describeList [1])
    printfn "   %s" (describeList [1; 2])
    printfn "   %s" (describeList [1; 2; 3; 4])
    
    printfn "\n4. Option Pattern Matching:"
    printResult (safeDivide 10.0 2.0)
    printResult (safeDivide 10.0 0.0)
    
    0
