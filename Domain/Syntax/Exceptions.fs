namespace Nt.Syntax.Exceptions

open Nt.Parser.Structures
open Nt.Syntax.Structures
open Nt.Syntax.LLAnalysing
open Nt.Syntax.LLAnalysing.LL1AnalyseSet
open Nt.Syntax.LLAnalysing.SyntaxAnalyser

type public AxiomNotSetException() =
    inherit System.Exception("Axiom not set in the grammar. Please set the axiom before parsing.")

/// Exception raised when the analyser reaches the end of the parsed tokens unexpectedly
exception internal UnexpectedEndOfFileException of AnalyserContextType

/// Exception raised when the analyser finds multiple applicable rules for a given token
type internal AmbiguousException (token: ParsedToken, rules: EnrichedRule list) =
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
