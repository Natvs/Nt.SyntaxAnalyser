namespace Nt.Syntax.Structures

open Nt.Parser.Symbols

module private SyntaxSymbolUtils =
    let rec private compare_chars (chars1: char list) (chars2: char list) =
        match chars1, chars2 with
        | [], [] -> 0
        | h1::t1, h2::t2 when h1 = h2 -> compare_chars t1 t2
        | h1::_, h2::_ -> if h1 < h2 then 1 else -1
        | [], _::_ -> -1
        | _, [] -> 1

    let internal compare_strings (str1: string) (str2: string) =
        (str1.ToCharArray() |> List.ofSeq, 
        str2.ToCharArray() |> List.ofSeq)
        ||> compare_chars

type public SyntaxSymbol(name: string) =
    interface ISymbol with
        member _.get_Name() = name

    interface System.IComparable with
        member _.CompareTo(obj: obj) =
            if obj = null then 1
            else
                match obj with
                | :? SyntaxSymbol as o ->
                    if name = o.Name then 0 
                    else SyntaxSymbolUtils.compare_strings name o.Name
                | _ -> invalidArg "obj" "Object is not a HashSymbol"
                
    override _.Equals(obj: obj) =
        match obj with
        | :? SyntaxSymbol as o when name = (o :> ISymbol).Name -> true
        | _ -> false
    override _.GetHashCode() = hash name
    override _.ToString() = name

    member this.Name = name

type internal SyntaxSymbolFactory() =
    interface ISymbolFactory with
        member _.Create(name: string) = SyntaxSymbol(name)