namespace Nt.Syntax.Exceptions

/// Exception raised when the analyser detects the grammar has no axiom set.
type public AxiomNotSetException() =
    inherit System.Exception("Axiom not set in the grammar. Please set the axiom before parsing.")