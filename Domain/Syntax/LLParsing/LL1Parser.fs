module Nt.Syntax.LLParsing.LL1Parser

open Nt.Syntax.Structures
open Nt.Syntax.Exceptions
open Nt.Syntax.LLParsing.Utils
open Nt.Syntax.LLParsing.Derecursivation
open Nt.Syntax.LLParsing.Factorisation
open Nt.Syntax.LLParsing.RegexMerge
open Nt.Syntax.LLParsing.RulesSimplification
open Nt.Syntax.Abstraction.Builder


let private get_unused_non_terminals (g: Grammar) =
    g
    |> get_used_symbols (fun t -> t.Type = GrammarTokenType.NonTerminal)
    |> get_complementary (g.NonTerminals |> List.ofSeq |> List.map (fun nt -> nt.Symbol))

let private get_unused_terminals (g: Grammar) =
    g
    |> get_used_symbols (fun t -> t.Type = GrammarTokenType.Terminal)
    |> get_complementary (g.Terminals |> List.ofSeq |> List.map (fun t -> t.Symbol))

/// Remove all unused and unreachable terminals, non-terminals, rules and regexs
let private eliminate_unused_items (g: Grammar) =
    let unused_non_terminals = get_unused_non_terminals g

    g
    |> eliminate_unused_rules (g.Rules |> List.ofSeq) unused_non_terminals
    |> eliminate_unused_regexs (g.RegularExpressions |> List.ofSeq) unused_non_terminals
    |> remove_symbols_from_grammar remove_non_terminal_from_grammar (unused_non_terminals |> List.map (_.Name))
    |> remove_symbols_from_grammar remove_terminal_from_grammar (g |> get_unused_terminals |> List.map (_.Name))

/// Parses the grammar to make it LL(1) compliant
[<CompiledName("Parse")>]
let public parse_to_LL1(g: Grammar): Grammar =
    if (g.Axiom = null) then raise (AxiomNotSetException())

    g
    |> eliminate_recursivity
    |> factorise
    |> merge_regexs
    |> eliminate_identical_rules
    |> replace_unique_defined_non_terminals
    |> eliminate_unused_items

/// Read a string and parse it to a grammar
[<CompiledName("ParseString")>]
let public parse_grammar_from_string (input: string) =

    Nt.Syntax.SyntaxParserConfig.GetConfig().SetSymbolFactory(Nt.Syntax.LLAnalysing.SyntaxSymbolFactory());
    let parser = 
        Nt.Syntax.SyntaxParser()
        |> add_abstraction_rules

    let grammar = parser.ParseString(input)
    if (grammar.Axiom = null) then raise (AxiomNotSetException())

    grammar |> parse_to_LL1

/// Read a file and parse the content to a grammar
[<CompiledName("ParseFile")>]
let public parse_grammar_from_file (filename: string) =

    Nt.Syntax.SyntaxParserConfig.GetConfig().SetSymbolFactory(Nt.Syntax.LLAnalysing.SyntaxSymbolFactory());
    let parser = 
        Nt.Syntax.SyntaxParser()
        |> add_abstraction_rules

    let grammar = parser.ParseFile(filename)
    if (grammar.Axiom = null) then raise (AxiomNotSetException())

    grammar |> parse_to_LL1