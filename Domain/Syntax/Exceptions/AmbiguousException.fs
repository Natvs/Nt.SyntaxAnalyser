namespace Nt.Syntax.Exceptions

open Nt.Parser.Structures
open Nt.Syntax.Structures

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