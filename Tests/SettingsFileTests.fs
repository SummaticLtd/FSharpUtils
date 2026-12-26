module Tests.SettingsFileTests

open System
open System.Collections.Immutable
open System.IO
open SimpleTests
open FSUtils

let private withPath(test: string -> unit) =
    let folder = Path.Combine(Path.GetTempPath(), "FSUtilsTests", Guid.NewGuid().ToString())
    try test(Path.Combine(folder, "settings.json"))
    finally if Directory.Exists folder then Directory.Delete(folder, true)

let private write(path: string, text: string) =
    Directory.CreateDirectory(nonNull(Path.GetDirectoryName path)) |> ignore
    File.WriteAllText(path, text)

let SettingsFileTestList =
    TestList("SettingsFile", [
        Test.Sync("settings share a file, which keeps the keys it isn't asked for", fun () ->
            withPath(fun path ->
                write(path, """{"other":1}""")
                let file = SettingsFile path
                file.Flag("flag", false).Set true
                file.Strings("strings", ImmutableArray.Empty).Set(ImmutableArray.Create("a", "b"))
                let reopened = SettingsFile path
                Assert.Equal(true, reopened.Flag("flag", false).Value)
                Assert.CollectionEqual([ "a"; "b" ], reopened.Strings("strings", ImmutableArray.Empty).Value)
                Assert.Equal(Ok 1, Json.tryGetPropInt (Json.tryParse(File.ReadAllText path) |> Result.OkValue) "other")))
        Test.Sync("what can't be read starts at its initial value, and can be set", fun () ->
            for text in [ "{"; "[]"; """{"flag":"x"}""" ] do
                withPath(fun path ->
                    write(path, text)
                    let flag = SettingsFile(path).Flag("flag", true)
                    Assert.Equal(true, flag.Value)
                    flag.Set false
                    Assert.Equal(false, SettingsFile(path).Flag("flag", true).Value)))
        Test.Sync("saving keeps an unreadable file beside the new one", fun () ->
            for text in [ "{"; "[]" ] do
                withPath(fun path ->
                    write(path, text)
                    let flag = SettingsFile(path).Flag("flag", false)
                    flag.Set true
                    flag.Set false
                    Assert.Equal(text, File.ReadAllText(path + ".unreadable"))
                    Assert.Equal("""{"flag":false}""", File.ReadAllText(path).Replace(" ", "").ReplaceLineEndings(""))))
        Test.Sync("a file that can't be read is logged with the reason, and an absent one is not", fun () ->
            let logged(path: string) = DisposableTests.logged(fun () -> SettingsFile path |> ignore)
            withPath(fun path ->
                Assert.CollectionEqual([], logged path)
                for text, reason in [ "{", "Invalid JSON format"; "[]", "Not a JSON object" ] do
                    write(path, text)
                    Assert.CollectionEqual([ $"The settings file is invalid. {reason}: {path}" ], logged path)
                write(path, """{"flag":"x"}""")
                let logged = DisposableTests.logged(fun () -> SettingsFile(path).Flag("flag", true) |> ignore)
                Assert.CollectionEqual([ "Failed to read a setting. flag: Not a bool" ], logged))
            withPath(fun path ->
                Directory.CreateDirectory path |> ignore
                Assert.CollectionEqual([ $"Failed to read the settings file. {path}" ], logged path)))
        Test.Sync("a setting that can't be saved still changes", fun () ->
            withPath(fun path ->
                Directory.CreateDirectory path |> ignore
                let flag = SettingsFile(path).Flag("flag", false)
                flag.Set true
                Assert.Equal(true, flag.Value)))
    ])
