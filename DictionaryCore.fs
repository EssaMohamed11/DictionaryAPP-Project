namespace DictionaryApp

open System
open System.IO
open System.Text.Json

module DictionaryCore =

    type DictionaryEntry =
        { Word: string
          Definition: string }

    type DictionaryMap = Map<string, string>
    type Dictionary = DictionaryMap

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

    let searchWords (keyword: string) (dict: Dictionary) : (string * string) list =
        search keyword true dict
        |> List.map (fun r -> r.Entry.Word, r.Entry.Definition)

    let empty : Dictionary = Map.empty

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

    let private tryFindKeyCaseInsensitive (word: string) (dict: DictionaryMap) : string option =
        let target = word.Trim()
        dict
        |> Map.tryPick (fun key _ ->
            if String.Equals(key, target, StringComparison.OrdinalIgnoreCase)
            then Some key
            else None)

    let addWord (word: string) (definition: string) (dict: DictionaryMap) : Result<DictionaryMap, string> =
        if String.IsNullOrWhiteSpace word then
            Error "Word cannot be empty."
        elif String.IsNullOrWhiteSpace definition then
            Error "Definition cannot be empty."
        else
            let trimmedWord = word.Trim()
            let trimmedDef = definition.Trim()
            match tryFindKeyCaseInsensitive trimmedWord dict with
            | Some existingKey ->
                Error (sprintf "The word '%s' already exists." existingKey)
            | None ->
                Ok (Map.add trimmedWord trimmedDef dict)

    let updateWord (word: string) (newDefinition: string) (dict: DictionaryMap) : Result<DictionaryMap, string> =
        if String.IsNullOrWhiteSpace word then
            Error "Word cannot be empty."
        elif String.IsNullOrWhiteSpace newDefinition then
            Error "Definition cannot be empty."
        else
            let trimmedDef = newDefinition.Trim()
            match tryFindKeyCaseInsensitive word dict with
            | Some existingKey ->
                Ok (Map.add existingKey trimmedDef dict)
            | None ->
                Error (sprintf "The word '%s' was not found." (word.Trim()))

    let deleteWord (word: string) (dict: DictionaryMap) : Result<DictionaryMap, string> =
        if String.IsNullOrWhiteSpace word then
            Error "Word cannot be empty."
        else
            match tryFindKeyCaseInsensitive word dict with
            | Some existingKey ->
                Ok (Map.remove existingKey dict)
            | None ->
                Error (sprintf "The word '%s' was not found." (word.Trim()))

    let private tryFindKeyCaseInsensitive (word: string) (dict: DictionaryMap) : string option =
        let target = word.Trim()
        dict
        |> Map.tryPick (fun key _ ->
            if String.Equals(key, target, StringComparison.OrdinalIgnoreCase)
            then Some key
            else None)

    let addWord (word: string) (definition: string) (dict: DictionaryMap) : Result<DictionaryMap, string> =
        if String.IsNullOrWhiteSpace word then
            Error "Word cannot be empty."
        elif String.IsNullOrWhiteSpace definition then
            Error "Definition cannot be empty."
        else
            let trimmedWord = word.Trim()
            let trimmedDef = definition.Trim()
            match tryFindKeyCaseInsensitive trimmedWord dict with
            | Some existingKey ->
                Error (sprintf "The word '%s' already exists." existingKey)
            | None ->
                Ok (Map.add trimmedWord trimmedDef dict)

    let updateWord (word: string) (newDefinition: string) (dict: DictionaryMap) : Result<DictionaryMap, string> =
        if String.IsNullOrWhiteSpace word then
            Error "Word cannot be empty."
        elif String.IsNullOrWhiteSpace newDefinition then
            Error "Definition cannot be empty."
        else
            let trimmedDef = newDefinition.Trim()
            match tryFindKeyCaseInsensitive word dict with
            | Some existingKey ->
                Ok (Map.add existingKey trimmedDef dict)
            | None ->
                Error (sprintf "The word '%s' was not found." (word.Trim()))

    let deleteWord (word: string) (dict: DictionaryMap) : Result<DictionaryMap, string> =
        if String.IsNullOrWhiteSpace word then
            Error "Word cannot be empty."
        else
            match tryFindKeyCaseInsensitive word dict with
            | Some existingKey ->
                Ok (Map.remove existingKey dict)
            | None ->
                Error (sprintf "The word '%s' was not found." (word.Trim()))

    let defaultFilePath = "dictionary.json"

    let private toPlainDictionary (dict: DictionaryMap) : Collections.Generic.Dictionary<string, string> =
        let plain = Collections.Generic.Dictionary<string, string>()
        dict |> Map.iter (fun word definition -> plain.[word] <- definition)
        plain

    let saveToFile (filePath: string) (dict: DictionaryMap) : Result<unit, string> =
        try
            let options = JsonSerializerOptions(WriteIndented = true)
            let json = JsonSerializer.Serialize(toPlainDictionary dict, options)
            File.WriteAllText(filePath, json)
            Ok ()
        with ex ->
            Error $"Could not save dictionary to '{filePath}': {ex.Message}"
    let loadFromFile (filePath: string) : Result<DictionaryMap, string> =
        if not (File.Exists filePath) then
            Ok empty
        else
            try
                let json = File.ReadAllText(filePath)
                let plain = JsonSerializer.Deserialize<Collections.Generic.Dictionary<string, string>>(json)

                if isNull (box plain) then
                    Ok empty
                else
                    plain
                    |> Seq.map (fun kvp -> normalize kvp.Key, normalize kvp.Value)
                    |> Map.ofSeq
                    |> Ok
            with ex ->
                Error $"Could not load dictionary from '{filePath}': {ex.Message}"
