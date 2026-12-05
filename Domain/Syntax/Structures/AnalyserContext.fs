namespace Nt.Syntax.Structures

open Nt.Parser.Structures

/// Context for the LL1 analyser, containing all the necessary information for the analysis process
type internal AnalyserContextType = {
    Terminals: SyntaxSymbol list
    NonTerminals: SyntaxSymbol list
    EOF: SyntaxSymbol
    Rules: EnrichedRule list
    Regexs: EnrichedRegex list
    Parsed : ParsedToken list
    ErrorCheckpoint : SyntaxSymbol list
    Node: Option<SyntaxNode>
    CurrentIndex : int
    SyntaxError: bool
    SyntaxExceptionsList : SyntaxExceptionInfo list
}