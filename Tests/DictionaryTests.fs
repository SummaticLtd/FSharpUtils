module Tests.DictionaryTests

open System.Collections.Concurrent
open System.Collections.Generic
open System.Collections.Immutable
open SimpleTests
open FSUtils

let DictionaryTestList =
    TestList("Dictionary", [
        Test.Sync("tryFind reports presence", fun () ->
            let d = Dictionary<string, int>()
            d.Add("a", 1)
            Assert.Equal(ValueSome 1, d |> Dictionary.tryFind "a")
            Assert.Equal(ValueNone, d |> Dictionary.tryFind "b"))
        Test.Sync("addOrReplace adds, then replaces without growing", fun () ->
            let d = Dictionary<string, int>()
            d |> Dictionary.addOrReplace ("a", 1)
            d |> Dictionary.addOrReplace ("a", 2)
            Assert.Equal(ValueSome 2, d |> Dictionary.tryFind "a")
            Assert.Equal(1, d.Count))
        Test.Sync("the immutable and mutable lookups agree", fun () ->
            let d = ImmutableDictionary.CreateRange([ KeyValuePair("a", 1) ])
            Assert.Equal(ValueSome 1, d |> ImmutableDictionary.tryFind "a")
            Assert.Equal(ValueNone, d |> ImmutableDictionary.tryFind "b"))
        Test.Sync("the concurrent lookup reports presence", fun () ->
            let d = ConcurrentDictionary<string, int>()
            d.["a"] <- 1
            Assert.Equal(ValueSome 1, d |> ConcurrentDictionary.tryFind "a")
            Assert.Equal(ValueNone, d |> ConcurrentDictionary.tryFind "b"))
        Test.Sync("the interface lookup reports presence", fun () ->
            let d = dict [ "a", 1 ]
            Assert.Equal(ValueSome 1, d |> IDictionary.tryFind "a")
            Assert.Equal(ValueNone, d |> IDictionary.tryFind "b"))
        Test.Sync("the Map lookup reports presence", fun () ->
            let m = Map.ofArray [| "a", 1 |]
            Assert.Equal(ValueSome 1, m |> Map.tryFindV "a")
            Assert.Equal(ValueNone, m |> Map.tryFindV "b"))
        Test.Sync("tryRemove returns what it removes, once", fun () ->
            let d = ConcurrentDictionary<string, int>()
            d.["a"] <- 1
            Assert.Equal(ValueSome 1, d |> ConcurrentDictionary.tryRemove "a")
            Assert.Equal(ValueNone, d |> ConcurrentDictionary.tryRemove "a")
            Assert.Equal(0, d.Count))
    ])
