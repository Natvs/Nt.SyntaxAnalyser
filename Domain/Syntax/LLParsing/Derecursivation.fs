module Nt.Syntax.LLParsing.Derecursivation

open Nt.Parser.Symbols
open Nt.Syntax
open Nt.Syntax.Structures
open Nt.Syntax.LLParsing

/// Checks if a given non-terminal needs direct derecursivation
let private need_direct_derecursivation (g: Grammar) (s: ISymbol): bool =
    g.Rules
    |> List.ofSeq
    |> List.filter(fun r -> r.Axiom.Symbol = s && r.Derivation.Count > 0)
    |> List.filter(fun r -> r.Derivation[0] |> Utils.compare_token s GrammarTokenType.NonTerminal)
    |> List.isEmpty = false

/// Eliminates direct left recursivity for a given non-terminal in the grammar
let private eliminate_direct_recursivity (s: ISymbol) (g:Grammar) =
    let axiom =
        s
        |> Utils.get_extended_name "_rec" (g.NonTerminals |> List.ofSeq |> List.map (fun nt -> nt.Symbol))
        |> Utils.add_as_non_terminal g

    let rules = 
        g.Rules
        |> List.ofSeq
        |> List.filter (fun r -> r.Axiom.Symbol = s && r.Derivation.Count > 0)
         
    (*Add an empty rule with the new symbol*)
    g
    |> Utils.add_empty_rule_to_grammar axiom.Symbol
    |> ignore
         
    (*Add new symbol to the end of non-recursive rules*)
    rules
    |> List.filter(fun r -> r.Derivation[0] |> Utils.compare_token s GrammarTokenType.NonTerminal = false )
    |> List.iter (fun r -> 
        r
        |> Utils.add_non_terminal_to_derivation axiom.Symbol
        |> ignore)

    (*Remove recursive rules and add new rules with no direct recursion*)
    rules 
    |> List.filter (fun r -> r.Derivation[0] |> Utils.compare_token s GrammarTokenType.NonTerminal)
    |> List.iter( fun r -> 
        let new_derivation =
            r
            |> Utils.add_non_terminal_to_derivation axiom.Symbol
            |> Utils.remove_first_token

        g 
        |> Utils.remove_rule_from_grammar r
        |> Utils.add_rule_to_grammar axiom.Symbol new_derivation
        |> ignore)

    g

/// Eliminates indirect left recursivity for a given non-terminal in the grammar
let private eliminate_symbol_indirect_recursivity (axiom: ISymbol) (first_symbol: ISymbol) (g: Grammar) =
    let rules = g.Rules |> List.ofSeq

    let recursive_rules = 
        rules 
        |> List.filter(fun r -> r.Axiom.Symbol = axiom && r.Derivation.Count > 0)
        |> List.filter(fun r -> r.Derivation[0] |> Utils.compare_token first_symbol GrammarTokenType.NonTerminal &&
                                g.Rules 
                                |> List.ofSeq 
                                |> List.exists (fun sr -> sr.Axiom.Symbol = r.Derivation[0].Symbol))

    let symbol_rules = 
        rules 
        |> List.filter(fun r -> r.Axiom.Symbol = first_symbol)

    (*For all of the recursive rules, remove the rule and add an equivalent non recursive one*)
    recursive_rules 
    |> List.iter(fun (r: Rule) ->

        g
        |> Utils.remove_rule_from_grammar r
        |> ignore

        let extra_derivation = r |> Utils.remove_first_token

        symbol_rules
        |> List.iter(fun sr ->
            g
            |> Utils.add_rule_to_grammar axiom (sr.Derivation |> List.ofSeq)
            |> Utils.expand_rule_derivation extra_derivation
            |> ignore)
    )

    g

let rec private eliminate_indirect_recursivity (left: ISymbol list) (seen: ISymbol list) (g: Grammar) =
    match left with
    | [] -> g
    | axiom::tail -> 
        seen
        |> List.iter(fun nt -> g |> eliminate_symbol_indirect_recursivity axiom nt |> ignore)
        |> ignore
        eliminate_indirect_recursivity tail (axiom::seen) g

[<CompiledName("EliminateRecursivity")>]
let public eliminate_recursivity (g: Grammar) =
    let nonTerminals = 
        g.NonTerminals
        |> List.ofSeq
        |> List.map(fun nt -> nt.Symbol :?> SyntaxSymbol)
        |> LLAnalysing.Utils.get_ordered_symbols
        |> List.map(fun s -> s :> ISymbol)

    (*Get symbols that generate regular expressions*)
    let regex_symbols =
        g.RegularExpressions
        |> List.ofSeq
        |> List.map (_.Axiom.Symbol)
        |> List.distinct

    g
    |> eliminate_indirect_recursivity nonTerminals []
    |> ignore  

    nonTerminals 
    |> List.iter(fun s -> 
        match s |> need_direct_derecursivation g with
            | false -> ()
            | true -> eliminate_direct_recursivity s g |> ignore
        )

    g