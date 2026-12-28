namespace FSUtils

/// An email address that a mail provider will accept as a recipient, trimmed and in lower case, so that
/// the same address always compares equal.
[<Struct>]
type Email private (address:string) =
    /// The whole address, in lower case
    member _.Email = address
    /// The part after the @
    member _.Domain = address.Substring(address.LastIndexOf('@') + 1)
    static member TryCreate(address:string) : Result<Email, string> =
        let normalized = address.Trim().ToLowerInvariant()
        if EmailValidation.EmailValidator.Validate(normalized) then Ok(Email(normalized))
        else Error("\"" + address + "\" is not a valid email address.")
    /// For addresses from a source required to hold only valid ones, such as literals. Throws if invalid.
    static member CreateChecked(address:string) : Email =
        match Email.TryCreate address with
        | Ok email -> email
        | Error message -> failwith message
    override _.ToString() = address
