namespace Nt.Syntax.LLAnalysing

open Nt.Syntax.Comparator

type SyntaxNodeType =
    | Node
    | Terminal

type SyntaxNode = {
    Type: SyntaxNodeType
    Symbol: SyntaxSymbol
    Children: SyntaxNode list
}

module SyntaxTree =

    [<CompiledName("ExportAsTree")>]
    let rec public export_as_tree (node: SyntaxNode) =
        let rec export_node_as_tree_rec (node: SyntaxNode) (depth: int) =         
            let line = sprintf "%s%s" (String.replicate depth "  ") node.Symbol.Name
            let children = node.Children |> List.map (fun child -> export_node_as_tree_rec child (depth + 1))
            String.concat "\n" (line::children)
        export_node_as_tree_rec node 0

    [<CompiledName("CompareTrees")>]
    let rec public compare_syntax_trees (t1: SyntaxNode) (t2: SyntaxNode) =
        match t1, t2 with
        | _ when compare_tokens t1.Symbol t2.Symbol ->
            let children1 = List.ofSeq t1.Children
            let children2 = List.ofSeq t2.Children
            children1.Length = children2.Length &&
            (children1, children2) ||> List.forall2(fun child1 child2 -> compare_syntax_trees child1 child2)
        | _ -> false