namespace Nt.Syntax.Exceptions

open Nt.Parser.Structures
open Nt.Syntax.Structures

/// Exception for syntax errors encountered during analysis
type internal SyntaxException (token: ParsedToken, context: AnalyserContextType) =
    inherit System.Exception(
        sprintf "Syntax error: unexpected token '%s' (line %d)" token.Symbol.Name token.Line
    )
    member _.Token = token
    member _.Context = context