namespace Nt.Syntax.Exceptions

open Nt.Syntax.Structures

/// Exception raised when the analyser cannot find a rule for a given non-terminal symbol
exception public RuleNotFoundException of symbol:SyntaxSymbol