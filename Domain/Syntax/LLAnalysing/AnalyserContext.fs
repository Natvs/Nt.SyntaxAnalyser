namespace Nt.Syntax.LLAnalysing.SyntaxAnalyser

open Nt.Parser.Structures
open Nt.Syntax.Structures
open Nt.Syntax.LLAnalysing.Utils
open Nt.Syntax.LLAnalysing.LL1AnalyseSet

type SyntaxNodeType =
    | Node
    | Terminal

type SyntaxNode = {
    Type: SyntaxNodeType
    Symbol: SyntaxSymbol
    Children: SyntaxNode list
}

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
    Node: SyntaxNode
    CurrentIndex : int
    SyntaxError: bool
    SyntaxExceptionsList : SyntaxExceptionInfo list
}

exception internal SyntaxException of ParsedToken * AnalyserContextType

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
            SyntaxExceptionsList = context.SyntaxExceptionsList@[{Parsed = ex.Data0}]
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
            Node = 
                {
                    Type = context.Node.Type
                    Symbol = context.Node.Symbol
                    Children = context.Node.Children@[node]
                }
            CurrentIndex = context.CurrentIndex
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList
        }

    let internal empty_node (symbol: SyntaxSymbol) (context: AnalyserContextType) =
        {
            Terminals = context.Terminals
            NonTerminals = context.NonTerminals
            EOF = context.EOF
            Rules = context.Rules
            Regexs = context.Regexs
            Parsed = context.Parsed
            ErrorCheckpoint = context.ErrorCheckpoint
            Node = 
                { 
                    Type = SyntaxNodeType.Node
                    Symbol = symbol
                    Children = context.Node::[] 
                }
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
            Node = node;
            CurrentIndex = context.CurrentIndex
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList
        }
        |> add_child_node context.Node

