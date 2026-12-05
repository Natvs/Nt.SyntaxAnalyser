namespace Nt.Syntax.Exceptions

open Nt.Syntax.Structures

/// Exception raised when the analyser encounters a grammar token of an unknown type. It should never be raised
exception public UnknownSymbolType of token:GrammarToken