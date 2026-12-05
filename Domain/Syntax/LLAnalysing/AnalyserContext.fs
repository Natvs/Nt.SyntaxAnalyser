namespace Nt.Syntax.LLAnalysing

open Nt.Parser.Structures
open Nt.Syntax.Structures
open Nt.Syntax.Exceptions

/// Module containing method for manipulating an analyser context
module AnalyserContext =
    
    /// Increase the current index in the context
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

    /// Set the syntax error flag in the context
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

    /// Add a syntax exception to the context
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

    /// Add a node as child of the current node in the context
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

    /// Add a terminal node as a child of the current node in the context
    let internal add_child_terminal_node (symbol: SyntaxSymbol) (context: AnalyserContextType) =
        context
        |> add_child_node
            {
                Type = SyntaxNodeType.Terminal
                Symbol = symbol
                Children = []
            }

    /// Set a new context with a node corresponding to the provided symbol. The context node is lost.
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

    /// Set the context as a new child of the provided node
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