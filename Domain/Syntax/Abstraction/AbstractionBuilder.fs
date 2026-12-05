namespace Nt.Syntax.Abstraction

module Builder = 
    open System
    open Nt.Automaton.States
    open Nt.Automaton.Transitions
    open Nt.Automaton.Transitions.Strings
    open Nt.Syntax
    open Nt.Syntax.Structures
    open Nt.Syntax.Blocks
    open Nt.Syntax.Payload

    let mutable (current_symbol : NonTerminal option) = None
    let mutable (current_field : Field option) = None

    let read_transformation_name_action (grammar : Grammar) (token : string) =
        let (found, symbol) = grammar.NonTerminals.TryGet(fun nt -> nt.Name = token)
        if found then
            current_symbol <- Some symbol
            let payload = AbstractionPayload()
            payload.Name <- token
            symbol.SetPayload(payload)

    let read_transformation_value_action (grammar : Grammar) (token : string) =
        if current_symbol.IsSome then
            let non_terminal = current_symbol.Value
            let (has_payload, payload) = non_terminal.TryGetPayload<AbstractionPayload>()
            if has_payload then
                payload.Symbol <- token

    let read_field_name_action (grammar : Grammar) (token : string) =
        current_field <- Some (Field())
        current_field.Value.Name <- token

    let read_field_value_action (grammar : Grammar) (token : string) =

        let rec is_collection (splits : string list) =
            match splits with
            | [] -> (false, "")
            | ["*"] -> (true, "")
            | h::q ->
                let (is_coll, token) = is_collection q
                (is_coll, h + token)

        if current_field.IsSome then
            let splits = token.Split([|'*'|], StringSplitOptions.RemoveEmptyEntries) |> Array.toList
            let (is_coll, token) = is_collection splits
            current_field.Value.IsCollection <- is_coll
            current_field.Value.Symbol <- token
        if current_symbol.IsSome then
            let non_terminal = current_symbol.Value
            let (has_payload, payload) = non_terminal.TryGetPayload<AbstractionPayload>()
            if has_payload then
                payload.Fields <- payload.Fields @ [current_field.Value]

    [<CompiledName("AddAbstractionRules")>]
    let add_abstraction_rules (parser: SyntaxParser) =
        let block = parser.CreateBlock("[Aa]bstraction|ABSTRACTION", "an abstraction rule")

        let transformation_name_state = block.CreateState("a non terminal")
        let transformation_affectation_state = block.CreateState("=>")
        let transfomation_value_state = block.CreateState("a name for the transformation")
        let body_open_state = block.CreateState("(")
        let body_close_state = block.CreateState(")")
        let field_name_state = block.CreateState("a field name")
        let field_equal_state = block.CreateState("=")
        let field_value_state = block.CreateState("a non terminal")

        parser.SetTransition(transformation_name_state, transformation_affectation_state, ".+", read_transformation_name_action)
        parser.SetTransition(transformation_affectation_state, transfomation_value_state, "=>")
        parser.SetTransition(transfomation_value_state, body_open_state, "[A-Za-z][A-Za-z0-9]*", read_transformation_value_action)
        parser.SetTransition(body_open_state, field_name_state, "(")
        parser.SetTransition(field_name_state, field_equal_state, "[A-Za-z][A-Za-z0-9]*", read_field_name_action)
        parser.SetTransition(field_equal_state, field_value_state, "=")
        parser.SetTransition(field_value_state, body_close_state, ".+", read_field_value_action)
        parser.SetTransition(body_close_state, block.CloseState, ")")
        parser.SetTransition(body_close_state, transformation_affectation_state, ".+")

        parser




        