namespace Nt.Syntax.Structures

type SyntaxNodeType =
    | Node
    | Terminal

type SyntaxNode = {
    Type: SyntaxNodeType
    Symbol: SyntaxSymbol
    Children: SyntaxNode list
}