namespace Nt.Syntax.Structures

/// Final status of the end of file analysis
type public EndOfFileStatus =
    | Valid = 0
    | Failed = 1

/// Result of the analysis process
type public AnalyseResult = {
    Node: SyntaxNode
    SyntaxExceptions: SyntaxExceptionInfo list
    EndOfFileStatus: EndOfFileStatus
}
