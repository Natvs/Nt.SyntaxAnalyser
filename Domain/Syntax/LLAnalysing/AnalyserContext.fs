namespace Nt.Syntax.LLAnalysing.SyntaxAnalyser

open Nt.Parser.Structures
open Nt.Syntax.LLAnalysing.Utils
open Nt.Syntax.LLAnalysing.LL1AnalyseSet

exception public SyntaxException of ParsedToken

type internal AnalyserContextType = {
    Terminals: SyntaxSymbol list
    NonTerminals: SyntaxSymbol list
    EOF: SyntaxSymbol
    Rules: EnrichedRule list
    Regexs: EnrichedRegex list
    Parsed : ParsedToken list
    ErrorCheckpoint : SyntaxSymbol list
    CurrentIndex : int
    SyntaxError: bool
    SyntaxExceptionsList : SyntaxException list
}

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
            CurrentIndex = context.CurrentIndex
            SyntaxError = context.SyntaxError
            SyntaxExceptionsList = context.SyntaxExceptionsList@[ex]
        }



