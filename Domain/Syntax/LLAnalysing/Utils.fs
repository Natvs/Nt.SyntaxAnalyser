namespace Nt.Syntax.LLAnalysing

open Nt.Parser.Symbols
open Nt.Syntax.Structures

module Utils =

    /// Get an ordered list of syntax symbols
    let internal get_ordered_symbols (symbols: SyntaxSymbol list) =
        let rec fusion (l1: SyntaxSymbol list) (l2: SyntaxSymbol list) =
            match l1, l2 with
            | [], l | l, [] -> l
            | h1::t1, h2::_ when (h1 :> ISymbol).Name < (h2 :> ISymbol).Name -> h1::(fusion t1 l2)
            | _, h2::t2 -> h2::(fusion l1 t2)
    
        let rec divide (l: SyntaxSymbol list) =
            match l with
            | [] -> []
            | [x] -> [x]
            | _ ->
                let half = l.Length / 2
                let left = l.[..half - 1]
                let right = l.[half..]
                fusion (divide left) (divide right)

        divide symbols

    /// Compare two sets for equality
    let rec internal compare_sets (set1: Set<'a> ) (set2: Set<'a> ) =
        set1.Count = set2.Count && set1.IsSubsetOf(set2)

    /// Compare two lists for equality
    let rec internal compare_lists (list1: 'a list) (list2: 'a list) =
        match (list1, list2) with
        | ([], []) -> true
        | (h1::t1, h2::t2) when h1 = h2 -> compare_lists t1 t2
        | _ -> false

    /// Compare two maps of HastSymbol for equality
    let rec internal compare_maps (map1: Map<SyntaxSymbol, Set<SyntaxSymbol>>) (map2: Map<SyntaxSymbol, Set<SyntaxSymbol>>) =
        let rec _compare_maps (map1: Map<SyntaxSymbol, Set<SyntaxSymbol>>) (map2: Map<SyntaxSymbol, Set<SyntaxSymbol>>) =
            match map1.Keys |> List.ofSeq with
            | [] -> true
            | key::_ when map2.ContainsKey key ->
                map1[key].Count = map2[key].Count &&
                compare_sets (map1[key] |> Set.ofSeq) (map2[key] |> Set.ofSeq) &&
                compare_maps (map1.Remove(key)) (map2.Remove(key))
            | _ -> false

        map1.Keys.Count = map2.Keys.Count && _compare_maps map1 map2

    /// Check if a sequence of grammar tokens can generate the empty string
    let rec internal is_sequence_empty_generator (empty_generators: ISymbol list) (sequence: GrammarToken list) =
        match sequence with
        | [] -> true
        | token::_ when token.Type = GrammarTokenType.Terminal -> false
        | token::tail when empty_generators |> List.contains token.Symbol -> tail |> is_sequence_empty_generator empty_generators
        | _ -> false

    /// Get the firsts symbols of a sequence of grammar tokens
    let rec internal get_sequence_firsts (empty_generators: ISymbol list) (firsts: Map<SyntaxSymbol, Set<SyntaxSymbol>>) (sequence: GrammarToken list) =
        match sequence with
        | [] -> Set.empty
        | token::_ when token.Type = GrammarTokenType.Terminal ->
            Set.singleton (token.Symbol :?> SyntaxSymbol)
        | token::tail when List.contains token.Symbol empty_generators ->
            match firsts.TryFind(token.Symbol :?> SyntaxSymbol) with
            | Some lst -> lst + (get_sequence_firsts empty_generators firsts tail)
            | None -> get_sequence_firsts empty_generators firsts tail
        | token::_ ->
            match firsts.TryFind(token.Symbol :?> SyntaxSymbol) with
            | Some lst -> lst
            | None -> Set.empty
