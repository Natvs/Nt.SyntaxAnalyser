namespace Nt.Syntax.Structures

/// Structure containing a grammar rule enriched with directive symbols
type internal EnrichedRule = {
    Token : NonTerminal
    Derivation : GrammarToken list
    DirectiveSymbols : Set<SyntaxSymbol>
}

/// Structure containing a regex pattern enriched with start and end anchors
type internal EnrichedRegex = {
    Token : NonTerminal
    Pattern : string
}

/// Structure containing the lookahead set of a grammar
type internal AnalyseSet = {
    Axiom: SyntaxSymbol
    EOF: SyntaxSymbol
    Terminals: SyntaxSymbol list
    NonTerminals: SyntaxSymbol list
    Checkpoints: SyntaxSymbol list
    Rules: EnrichedRule list
    RegEx: EnrichedRegex list
}