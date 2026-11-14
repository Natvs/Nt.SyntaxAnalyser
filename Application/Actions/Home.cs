using Nt.Automaton.States;
using Nt.Automaton.Transitions;
using Nt.Syntax.Automaton;

namespace Nt.Syntax.Actions
{
    internal class Home(ApplicationContext context) : ProgramMethod(context)
    {
        public static IState<string> GetState(ApplicationContext context)
        {
            var creationState = new State<string>().SetAction(new GrammarCreation(context)).SetFinal();
            var loaderState = new State<string>().SetAction(new GrammarLoader(context)).SetFinal();
            var analyseState = new State<string>().SetAction(new CodeAnalysis(context)).SetFinal();

            var newState = new State<string>().SetAction(new Home(context));
            newState.AddTransition(new Transition<string>("1", creationState));
            newState.AddTransition(new Transition<string>("2", loaderState));
            newState.AddTransition(new Transition<string>("3", analyseState));

            return newState;
        }

        public override void Perform()
        {
            Console.WriteLine("Welcome to Nt Syntax Analyser!");
            Console.WriteLine("Select a program to execute");
            Console.WriteLine("1. Write new grammar");
            Console.WriteLine("2. Load existing grammar");
            Console.WriteLine("3. Analyse source code");
            Console.WriteLine("4. Exit");
        }
    }

}
