namespace DictionaryApp

open System

module DictionaryCore =

    type DictionaryEntry =
        { Word: string
          Definition: string }

    type DictionaryMap = Map<string, string>

    type SearchMatchKind =
        | Unfiltered = 0
        | ExactWord = 1
        | WordPrefix = 2
        | WordSubstring = 3
        | DefinitionKeyword = 4

    type SearchResult =
        { Entry: DictionaryEntry
          MatchKind: SearchMatchKind }

    let private normalize (value: string) : string =
        if isNull value then "" else value.Trim()

    let private containsIgnoreCase (source: string) (target: string) : bool =
        source.IndexOf(target, StringComparison.OrdinalIgnoreCase) >= 0

    let private classifyMatch
        (query: string)
        (includeDefinitions: bool)
        (word: string)
        (definition: string)
        : SearchMatchKind option =
        if String.Equals(word, query, StringComparison.OrdinalIgnoreCase) then
            Some SearchMatchKind.ExactWord
        elif word.StartsWith(query, StringComparison.OrdinalIgnoreCase) then
            Some SearchMatchKind.WordPrefix
        elif containsIgnoreCase word query then
            Some SearchMatchKind.WordSubstring
        elif includeDefinitions && containsIgnoreCase definition query then
            Some SearchMatchKind.DefinitionKeyword
        else
            None

    /// Case-insensitive search by word or partial keyword (and optionally definition),
    /// ranked by match relevance and alphabetical order.
    let search (query: string) (includeDefinitions: bool) (dict: DictionaryMap) : SearchResult list =
        let cleanQuery = normalize query

        dict
        |> Map.toSeq
        |> Seq.choose (fun (rawWord, rawDef) ->
            let word = normalize rawWord
            let def = normalize rawDef

            if String.IsNullOrEmpty word then
                None
            elif String.IsNullOrEmpty cleanQuery then
                Some
                    { Entry = { Word = word; Definition = def }
                      MatchKind = SearchMatchKind.Unfiltered }
            else
                classifyMatch cleanQuery includeDefinitions word def
                |> Option.map (fun kind ->
                    { Entry = { Word = word; Definition = def }
                      MatchKind = kind }))
        |> Seq.sortWith (fun a b ->
            let tierCmp = compare a.MatchKind b.MatchKind

            if tierCmp <> 0 then
                tierCmp
            else
                String.Compare(a.Entry.Word, b.Entry.Word, StringComparison.OrdinalIgnoreCase))
        |> Seq.toList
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
