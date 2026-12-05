namespace Nt.Syntax.Abstraction

open Nt.Syntax.Structures

type public Field() =
    let mutable name = ""
    let mutable symbol = ""
    let mutable is_collection = false

    member this.Name
        with get() = name
        and set(value) = name <- value

    member this.Symbol
        with get() = symbol
        and set(value) = symbol <- value

    member this.IsCollection
        with get() = is_collection
        and set(value) = is_collection <- value

type public AbstractionPayload() =
    let mutable name = ""
    let mutable symbol = ""
    let mutable fields: Field list = []

    interface IPayload

    member this.Name
        with get() = name
        and set(value) = name <- value

    member this.Symbol
        with get() = symbol
        and set(value) = symbol <- value

    member this.Fields
        with get() = fields
        and set(value) = fields <- value

  

    