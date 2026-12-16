namespace DictionaryApp

open System
open System.IO
open System.Text.Encodings.Web
open System.Text.Json

module DictionaryCore =

    type Dictionary = Map<string, string>

    let private normalize (value: string) : string =
        if isNull value then "" else value.Trim()

    let private containsIgnoreCase (source: string) (target: string) : bool =
        source.IndexOf(target, StringComparison.OrdinalIgnoreCase) >= 0

    let private matchPriority (query: string) (word: string) (definition: string) : int option =
        if String.Equals(word, query, StringComparison.OrdinalIgnoreCase) then
            Some 1
        elif word.StartsWith(query, StringComparison.OrdinalIgnoreCase) then
            Some 2
        elif containsIgnoreCase word query then
            Some 3
        elif containsIgnoreCase definition query then
            Some 4
        else
            None

    let searchWords (keyword: string) (dict: Dictionary) : (string * string) list =
        let cleanQuery = normalize keyword

        dict
        |> Map.toSeq
        |> Seq.choose (fun (rawWord, rawDef) ->
            let word = normalize rawWord
            let def = normalize rawDef

            if String.IsNullOrEmpty word then
                None
            elif String.IsNullOrEmpty cleanQuery then
                Some(0, word, def)
            else
                matchPriority cleanQuery word def
                |> Option.map (fun priority -> priority, word, def))
        |> Seq.sortWith (fun (p1, w1, _) (p2, w2, _) ->
            let priorityCmp = compare p1 p2

            if priorityCmp <> 0 then
                priorityCmp
            else
                String.Compare(w1, w2, StringComparison.OrdinalIgnoreCase))
        |> Seq.map (fun (_, word, def) -> word, def)
        |> Seq.toList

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

    let private tryFindKeyCaseInsensitive (word: string) (dict: Dictionary) : string option =
        let target = word.Trim()
        dict
        |> Map.tryPick (fun key _ ->
            if String.Equals(key, target, StringComparison.OrdinalIgnoreCase)
            then Some key
            else None)

    let addWord (word: string) (definition: string) (dict: Dictionary) : Result<Dictionary, string> =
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

    let updateWord (word: string) (newDefinition: string) (dict: Dictionary) : Result<Dictionary, string> =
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

    let deleteWord (word: string) (dict: Dictionary) : Result<Dictionary, string> =
        if String.IsNullOrWhiteSpace word then
            Error "Word cannot be empty."
        else
            match tryFindKeyCaseInsensitive word dict with
            | Some existingKey ->
                Ok (Map.remove existingKey dict)
            | None ->
                Error (sprintf "The word '%s' was not found." (word.Trim()))


    let defaultFilePath = "dictionary.json"

    let private toPlainDictionary (dict: Dictionary) : Collections.Generic.Dictionary<string, string> =
        let plain = Collections.Generic.Dictionary<string, string>()
        dict |> Map.iter (fun word definition -> plain.[word] <- definition)
        plain

    let saveToFile (filePath: string) (dict: Dictionary) : Result<unit, string> =
        try
            let options =
                JsonSerializerOptions(
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                )
            let json = JsonSerializer.Serialize(toPlainDictionary dict, options)
            File.WriteAllText(filePath, json)
            Ok ()
        with ex ->
            Error $"Could not save dictionary to '{filePath}': {ex.Message}"

    let loadFromFile (filePath: string) : Result<Dictionary, string> =
        if String.IsNullOrWhiteSpace filePath || not (File.Exists filePath) then
            Ok empty
        else
            try
                let json = File.ReadAllText(filePath)
                let plain = JsonSerializer.Deserialize<Collections.Generic.Dictionary<string, string>>(json)

                if isNull (box plain) then
                    Ok empty
                else
                    plain
                    |> Seq.fold
                        (fun acc kvp ->
                            let word = normalize kvp.Key
                            let definition = normalize kvp.Value

                            if String.IsNullOrEmpty word then
                                acc
                            else
                                // Avoid duplicate entries that differ only in letter case.
                                match tryFindKeyCaseInsensitive word acc with
                                | Some existingKey -> Map.add existingKey definition acc
                                | None -> Map.add word definition acc)
                        empty
                    |> Ok
            with ex ->
                Error $"Could not load dictionary from '{filePath}': {ex.Message}"
