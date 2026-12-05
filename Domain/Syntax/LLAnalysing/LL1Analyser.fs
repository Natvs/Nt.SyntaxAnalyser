module Nt.Syntax.LLAnalysing.LL1Analyser

open System.Text.RegularExpressions

open Nt.Parser
open Nt.Parser.Structures
open Nt.Syntax.Structures
open Nt.Syntax.LLAnalysing.SyntaxAnalyser
open Nt.Syntax.LLAnalysing.LL1AnalyseSet
open Nt.Syntax.LLAnalysing.Utils

/// Exception raised when the analyser reaches the end of the parsed tokens unexpectedly
exception private UnexpectedEndOfFileException of AnalyserContextType

/// Exception raised when the analyser finds multiple applicable rules for a given token
type private AmbiguousException (token: ParsedToken, rules: EnrichedRule list) =
    inherit System.Exception(
        let rec get_rules_string (left: EnrichedRule list) =
            match left with
            | [] -> ""
            | r::tail -> 
                let rule_str = 
                    sprintf "\n    %s -> %s" 
                        r.Token.Symbol.Name 
                        (r.Derivation 
                        |> List.map (fun t -> t.Symbol.Name) 
                        |> String.concat " ")
                rule_str + (get_rules_string tail)

        sprintf "Ambiguous grammar: multiple rules apply for symbol '%s' (line %d).%s " token.Symbol.Name token.Line (get_rules_string rules)
    )
   
    member _.Token = token
    member _.Rules = rules

/// Exception raised when the analyser cannot find a rule for a given non-terminal symbol
exception public RuleNotFoundException of symbol:SyntaxSymbol

/// Exception raised when the analyser encounters a grammar token of an unknown type. It should never be raised
exception public UnknownSymbolType of token:GrammarToken

/// Final status of the end of file analysis
type public EndOfFileStatus =
    | Valid = 0
    | Failed = 1

/// Result of the analysis process
type public AnalyseResult = {
    Node: SyntaxNode
    SyntaxExceptions: SyntaxExceptionInfo list
    EndOfFileStatus: EndOfFileStatus
}

/// Check if a grammar token is a checkpoint
let private is_check_point (context: AnalyserContextType) (token: GrammarToken) =
    context.ErrorCheckpoint 
    |> List.contains (token.Symbol :?> SyntaxSymbol)

/// Check if the current parsed token is a checkpoint
let private is_current_check_point (context: AnalyserContextType) =
    let symbol = context.Parsed[context.CurrentIndex].Symbol
    context.ErrorCheckpoint 
    |> List.contains (symbol :?> SyntaxSymbol)

/// Move to the next parsed token
let private read (context: AnalyserContextType) =
    match context.CurrentIndex < context.Parsed.Length - 1 with
    | false -> raise (UnexpectedEndOfFileException context)
    | true -> context |> AnalyserContext.increase_current_index

/// Move to the next checkpoint in the parsed tokens
let rec private next_check_point(context: AnalyserContextType) =
    match context |> is_current_check_point with
    | true -> context
    | false -> context |> read |> next_check_point

/// Handle a syntax exception by recording it and moving to the next checkpoint
let private handle_syntax_exception (ex: SyntaxException) =
    ex.Context 
    |> AnalyserContext.set_syntax_error true 
    |> AnalyserContext.add_syntax_exception ex 
    |> next_check_point

/// Reset the syntax exception flag in the context
let private reset_syntax_exception (context : AnalyserContextType) =
    context |> AnalyserContext.set_syntax_error false

/// Handle a terminal token in the parsing process
let rec private handle_terminal (term: Terminal) (context: AnalyserContextType) =
    let parsed = context.Parsed[context.CurrentIndex]
    if context.SyntaxError
    then
        if term |> is_check_point context 
        then context |> reset_syntax_exception |> handle_terminal term
        else context
    else
        try
            if parsed.Symbol <> term.Symbol
            then raise (SyntaxException (parsed, context))

            if (context.CurrentIndex < context.Parsed.Length-1)
            then 
                context
                |> AnalyserContext.add_child_terminal_node (parsed.Symbol :?> SyntaxSymbol)
                |> read 
            else context
        with
        | :? SyntaxException as ex -> handle_syntax_exception ex

/// Handle a regular expression token in the parsing process
let private handle_regex (symbol: SyntaxSymbol) (context: AnalyserContextType) =
    let parsed = context.Parsed[context.CurrentIndex]
    if context.SyntaxError
    then 
        context
    else
        try 

            let regexs = 
                context.Regexs 
                |> List.filter (fun rg -> (rg.Token.Symbol :?> SyntaxSymbol) = symbol)
                |> List.filter (fun rg -> Regex(rg.Pattern).IsMatch(parsed.Symbol.Name))

            if (regexs.Length = 0)
            then raise (SyntaxException (parsed, context))

            let regex = regexs |> List.head

            let new_context =
                context
                |> AnalyserContext.set_emtpy_node (regex.Token.Symbol :?> SyntaxSymbol)
                |> AnalyserContext.add_child_terminal_node (parsed.Symbol :?> SyntaxSymbol)
 
            if context.Node.IsSome && (context.CurrentIndex < context.Parsed.Length - 1)
            then 
                new_context 
                |> AnalyserContext.as_child_of context.Node.Value
                |> read
            else new_context
        with
        | :? SyntaxException as ex -> handle_syntax_exception ex
     
/// Handle a sequence of grammar tokens in the parsing process
let rec private handle_sequence (sequence: GrammarToken list) (context: AnalyserContextType) =
    match sequence with
    | [] -> context
    | (:? Terminal as term)::tail -> 
        context
        |> handle_terminal term
        |> handle_sequence tail
    | (:? NonTerminal as nonterm)::tail ->
        context
        |> handle_non_terminal (nonterm.Symbol :?> SyntaxSymbol)
        |> handle_sequence tail
    | symbol::_ -> raise (UnknownSymbolType symbol)

/// Handle a non-terminal token in the parsing process
and private handle_non_terminal (symbol :SyntaxSymbol) (context : AnalyserContextType) =
    let is_terminal (s: SyntaxSymbol) (terminals: SyntaxSymbol list) =
        terminals
        |> List.map (fun t -> t.Name)
        |> List.contains s.Name

    let parsed = context.Parsed[context.CurrentIndex]
    if context.Rules |> List.exists (fun r -> r.Token.Symbol = symbol) then
        // Handles the case where a rule exists
        if  is_terminal (parsed.Symbol :?> SyntaxSymbol) context.Terminals = false
        then
            let rule = context.Rules |> List.find(fun r -> r.Token.Symbol = symbol)
            context |> handle_sequence rule.Derivation
        else
            let rules =
                context.Rules
                |> List.filter (fun r -> r.Token.Symbol = symbol && 
                                            r.DirectiveSymbols 
                                            |> Set.contains (parsed.Symbol :?> SyntaxSymbol))

            if rules.Length = 0 then
                context |> handle_regex symbol
            elif rules.Length = 1 then
                let rule = rules.Head
                
                let new_context = 
                    context
                    |> AnalyserContext.set_emtpy_node (rule.Token.Symbol :?> SyntaxSymbol)
                    |> handle_sequence rule.Derivation

                if context.Node.IsSome
                    then new_context |> AnalyserContext.as_child_of context.Node.Value
                    else new_context
            else
                raise (AmbiguousException (parsed, rules))
    elif context.Regexs |> List.exists (fun rg -> rg.Token.Symbol = symbol) then
        // Handles the case where there are no rules but a regular expression
        context |> handle_regex symbol
    else
        raise (RuleNotFoundException symbol)

/// Analyse a parser result from an analyse set
let internal analyse_from_analyse_set (analyseSet: AnalyseSet) (parserResult: ParserResult) =
    let context = { 
        Terminals = analyseSet.Terminals |> List.ofSeq
        NonTerminals = analyseSet.NonTerminals |> List.ofSeq
        EOF = analyseSet.EOF
        Rules = analyseSet.Rules |> List.ofSeq
        Regexs = analyseSet.RegEx |> List.ofSeq
        Parsed = (parserResult.GetParsed() |> List.ofSeq)@[new ParsedToken(analyseSet.EOF, -1)]
        ErrorCheckpoint = analyseSet.Checkpoints |> List.ofSeq
        Node = None
        CurrentIndex = 0
        SyntaxError = false
        SyntaxExceptionsList = []
    }

    try
        let analysed_context =
            context
            |> handle_sequence ( new NonTerminal(analyseSet.Axiom, -1)::new Terminal(analyseSet.EOF, -1)::[] )

        {
            Node = analysed_context.Node.Value
            SyntaxExceptions = analysed_context.SyntaxExceptionsList
            EndOfFileStatus = EndOfFileStatus.Valid
        }
    with
    | :? UnexpectedEndOfFileException as ex -> 
        if ex.Data0.Node.IsSome
            then
            {
                Node = ex.Data0.Node.Value
                SyntaxExceptions = ex.Data0.SyntaxExceptionsList
                EndOfFileStatus = EndOfFileStatus.Failed
            }
        else
            {
                Node = {
                    Type = SyntaxNodeType.Terminal
                    Symbol = analyseSet.Axiom
                    Children = []
                }
                SyntaxExceptions = ex.Data0.SyntaxExceptionsList
                EndOfFileStatus = EndOfFileStatus.Failed
            }