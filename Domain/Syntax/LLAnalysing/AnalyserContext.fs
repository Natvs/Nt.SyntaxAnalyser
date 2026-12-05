namespace Nt.Syntax.LLAnalysing.SyntaxAnalyser

open Nt.Parser.Structures
open Nt.Syntax.LLAnalysing
open Nt.Syntax.LLAnalysing.Utils
open Nt.Syntax.LLAnalysing.LL1AnalyseSet

type SyntaxExceptionInfo = {
    Parsed: ParsedToken
}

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

type internal SyntaxException (token: ParsedToken, context: AnalyserContextType) =
    inherit System.Exception(
        sprintf "Syntax error: unexpected token '%s' (line %d)" token.Symbol.Name token.Line
    )
    member _.Token = token
    member _.Context = context

module AnalyserContext =
    
    let internal increase_current_index (context: AnalyserContextType) = 
        {
            Terminals = context.Terminals
            NonTerminals = context.NonTerminals
            EOF = context.EOF
            Rules = context.Rules
            Regexs = context.Regexs
            Parsed = context.Parsed
            ErrorCheckpoint = context.ErrorCheckpoint
            Node = context.Node
            CurrentIndex = context.CurrentIndex + 1
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList
        }

    let internal set_syntax_error (value: bool) (context: AnalyserContextType) =
        {
            Terminals = context.Terminals
            NonTerminals = context.NonTerminals
            EOF = context.EOF
            Rules = context.Rules
            Regexs = context.Regexs
            Parsed = context.Parsed
            ErrorCheckpoint = context.ErrorCheckpoint
            Node = context.Node
            CurrentIndex = context.CurrentIndex
            SyntaxError = value
            SyntaxExceptionsList = context.SyntaxExceptionsList
        }

    let internal add_syntax_exception (ex: SyntaxException) (context: AnalyserContextType) =
        {
            Terminals = context.Terminals
            NonTerminals = context.NonTerminals
            EOF = context.EOF
            Rules = context.Rules
            Regexs = context.Regexs
            Parsed = context.Parsed
            ErrorCheckpoint = context.ErrorCheckpoint
            Node = context.Node
            CurrentIndex = context.CurrentIndex
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList@[{Parsed = ex.Token}]
        }

    

    let internal add_child_node (node: SyntaxNode) (context: AnalyserContextType) =
        {
            Terminals = context.Terminals
            NonTerminals = context.NonTerminals
            EOF = context.EOF
            Rules = context.Rules
            Regexs = context.Regexs
            Parsed = context.Parsed
            ErrorCheckpoint = context.ErrorCheckpoint
            Node = Some(
                {
                    Type = context.Node.Value.Type
                    Symbol = context.Node.Value.Symbol
                    Children = context.Node.Value.Children@[node]
                })
            CurrentIndex = context.CurrentIndex
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList
        }

    let internal set_emtpy_node (symbol: SyntaxSymbol) (context: AnalyserContextType) =
        {
            Terminals = context.Terminals
            NonTerminals = context.NonTerminals
            EOF = context.EOF
            Rules = context.Rules
            Regexs = context.Regexs
            Parsed = context.Parsed
            ErrorCheckpoint = context.ErrorCheckpoint
            Node = Some(
                { 
                    Type = SyntaxNodeType.Node
                    Symbol = symbol
                    Children = [] 
                })
            CurrentIndex = context.CurrentIndex
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList
        }

    let internal as_child_of (node: SyntaxNode) (context: AnalyserContextType) =
        {
            Terminals = context.Terminals
            NonTerminals = context.NonTerminals
            EOF = context.EOF
            Rules = context.Rules
            Regexs = context.Regexs
            Parsed = context.Parsed
            ErrorCheckpoint = context.ErrorCheckpoint
            Node = Some(node);
            CurrentIndex = context.CurrentIndex
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList
        }
        |> add_child_node context.Node.Value