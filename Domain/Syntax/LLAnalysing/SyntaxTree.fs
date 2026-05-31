namespace Nt.Syntax.LLAnalysing

open Nt.Syntax.LLAnalysing.Utils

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