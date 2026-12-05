namespace Nt.Syntax.Structures

open Nt.Parser.Structures

/// Information about a syntax exception encountered during analysis
type SyntaxExceptionInfo = {
    Parsed: ParsedToken
}