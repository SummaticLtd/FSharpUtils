module Tests.EmailTests

open SimpleTests
open FSUtils

let private isValid(address: string) =
    match Email.TryCreate address with
    | Ok _ -> true
    | Error _ -> false

let EmailTestList =
    TestList("Email", [
        Test.Sync("ignores case and surrounding space", fun () ->
            let email = Email.CreateChecked " Ada.L@Maths.Example.com\r\n"
            Assert.Equal("ada.l@maths.example.com", email.Email)
            Assert.Equal("ada.l@maths.example.com", string email)
            Assert.Equal(Email.CreateChecked "ada.l@maths.example.com", email))
        Test.Sync("gives the domain", fun () ->
            Assert.Equal("maths.example.com", (Email.CreateChecked "Ada@Maths.Example.com").Domain))
        Test.Sync("accepts usual addresses", fun () ->
            for address in [ "a@example.com"; "o'neil@example.ac.uk"; "a+tag@example.com"; "a_b-c@my-school.example.com" ] do
                Assert.True(isValid address, address))
        Test.Sync("rejects the rest", fun () ->
            for address in [ ""; " "; "ada"; "ada@"; "@example.com"; "ada@example"; "a da@example.com"; "a@example.com, b@example.com"; "Ada <a@example.com>"; "\u212Aelvin@example.com"; "\"ada\"@example.com"; "ada.\"l\"@example.com"; "ada@[127.0.0.1]" ] do
                Assert.True(not(isValid address), address))
        Test.Sync("CreateChecked throws on an invalid address", fun () ->
            Assert.Throws(fun () -> Email.CreateChecked "ada" |> ignore))
    ])
