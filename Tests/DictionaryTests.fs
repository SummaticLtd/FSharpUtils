module Tests.DictionaryTests

open System.Collections.Generic
open SimpleTests
open FSUtils

let DictionaryTestList =
    TestList("Dictionary", [
        Test.Sync("addOrReplace adds, then replaces without growing", fun () ->
            let d = Dictionary<string, int>()
            d |> Dictionary.addOrReplace ("a", 1)
            d |> Dictionary.addOrReplace ("a", 2)
            Assert.Equal(ValueSome 2, d |> Dictionary.tryFind "a")
            Assert.Equal(1, d.Count))
    ])
