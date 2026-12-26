namespace FSUtils

open System
open System.Collections.Immutable
open System.IO
open System.Text.Json
open System.Text.Json.Nodes

/// A value saved whenever it changes.
[<Sealed>]
type Saved<'a when 'a: equality> internal (initial: 'a, save: 'a -> unit) =
    let value = Mutable.create initial

    member _.Value = value.Value
    member _.AsSignal = value.AsSignal

    member _.Set(v: 'a) =
        if v <> value.Value then
            save v
            value.Value <- v

/// An app's settings, kept by key in one JSON file. What can't be read is logged and starts at its initial value. Make one per file, as each writes the whole file.
[<Sealed>]
type SettingsFile(path: string) =
    let root =
        let invalid(problem: string) =
            Log.Error("The settings file is invalid.", problem + ": " + path)
            ValueNone
        try
            if Path.Exists path then
                match Json.tryParse(File.ReadAllText path) with
                | Ok root when root.ValueKind = JsonValueKind.Object -> ValueSome root
                | Ok _ -> invalid "Not a JSON object"
                | Error message -> invalid message
            else ValueNone
        with e ->
            Log.Exception(e, "Failed to read the settings file.", path)
            ValueNone
    let json =
        match root with
        | ValueSome root -> nonNull(JsonObject.Create root)
        | ValueNone -> JsonObject()

    let write() =
        Directory.CreateDirectory(nonNull(Path.GetDirectoryName(Path.GetFullPath path))) |> ignore
        // Moved into place, so that stopping during the write leaves the old file whole
        let written = path + ".tmp"
        File.WriteAllText(written, json.ToJsonString(JsonSerializerOptions(WriteIndented = true)))
        File.Move(written, path, true)

    let saved(key: string, read: JsonElement -> Result<'a, string>, toNode: 'a -> JsonNode, initial: 'a) =
        let start =
            match root |> ValueOption.bind(fun root -> Json.tryFindProp root key) with
            | ValueNone -> initial
            | ValueSome value ->
                match read value with
                | Ok v -> v
                | Error message ->
                    Log.Error("Failed to read a setting.", key + ": " + message)
                    initial
        let save(v: 'a) =
            try
                json[key] <- toNode v
                write()
            with e -> Log.Exception(e, "Failed to save a setting.", key)
        Saved(start, save)

    /// settings.json in the app's folder in local app data.
    static member InLocalAppData(app: string) =
        SettingsFile(Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.LocalApplicationData, app, "settings.json"))

    member _.Flag(key: string, initial: bool) = saved(key, Json.tryGetBool, JsonNode.bool, initial)

    member _.Strings(key: string, initial: ImmutableArray<string>) =
        saved(key, Json.tryGetStringArray, (fun v -> JsonNode.arr(v |> Seq.map JsonNode.str)), initial)
