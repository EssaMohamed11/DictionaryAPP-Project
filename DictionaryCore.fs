namespace DictionaryApp

open System

module DictionaryCore =

    /// Immutable dictionary type mapping each word (key) to its definition (value).
    type Dictionary = Map<string, string>

    /// Empty dictionary instance.
    let empty : Dictionary = Map.empty

    /// Starter dictionary populated with 8 programming and F# terms.
    let sampleDictionary : Dictionary =
        [
            "F#", "A concise, type-safe, functional-first programming language on .NET."
            "Immutability", "A functional programming principle where data cannot be modified after creation; updates return a new value."
            "Map", "An immutable F# key-value collection backed by a balanced binary tree."
            "Pattern Matching", "An F# control-flow construct for inspecting data structures and binding values safely."
            "Higher-Order Function", "A function that accepts another function as an argument or returns a function."
            "Option", "An F# discriminated union (Some | None) representing an optional value without using null."
            "Result", "An F# discriminated union (Ok | Error) used for explicit, type-safe error handling."
            "Pipeline Operator", "The |> operator in F# that passes the result of one expression as the final argument to the next."
        ]
        |> Map.ofList
