module Tests.ParseTests

open System.Numerics
open SimpleTests
open FSUtils

let ParseTestList =
    TestList("Parse", [
        Test.Sync("toComplex reads reals and imaginaries", fun () ->
            Assert.Equal(ValueSome(Complex(3.0, 0.0)), Parse.toComplex "3")
            Assert.Equal(ValueSome(Complex(0.0, 4.0)), Parse.toComplex "4i")
            Assert.Equal(ValueSome(Complex(0.0, 1.0)), Parse.toComplex "i")
            Assert.Equal(ValueSome(Complex(0.0, -2.5)), Parse.toComplex "-2.5i"))
        Test.Sync("toComplex reads both parts", fun () ->
            Assert.Equal(ValueSome(Complex(3.0, 4.0)), Parse.toComplex "3+4i")
            Assert.Equal(ValueSome(Complex(3.0, -4.0)), Parse.toComplex "3-4i")
            Assert.Equal(ValueSome(Complex(3.0, 4.0)), Parse.toComplex "4i+3"))
        Test.Sync("toComplex rejects nonsense", fun () ->
            Assert.Equal(ValueNone, Parse.toComplex "")
            Assert.Equal(ValueNone, Parse.toComplex "3+")
            Assert.Equal(ValueNone, Parse.toComplex "abc"))
    ])
