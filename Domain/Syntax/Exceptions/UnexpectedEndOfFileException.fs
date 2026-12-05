namespace Nt.Syntax.Exceptions

open Nt.Syntax.Structures

/// Exception raised when the analyser reaches the end of the parsed tokens unexpectedly
exception internal UnexpectedEndOfFileException of AnalyserContextType