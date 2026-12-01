namespace FSUtils

module Map =
    /// ValueSome the value if the key is present, else ValueNone.
    let tryFindV<'a, 'b when 'a: comparison> (key: 'a) (m: Map<'a, 'b>) =
        let found, v = m.TryGetValue key
        if found then ValueSome v else ValueNone
