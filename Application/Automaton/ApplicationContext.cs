using Nt.Automaton.Automatons;
using Nt.Syntax.Actions;

namespace Nt.Syntax.Automaton
{
    internal class ApplicationContext
    {
        public ApplicationContext()
        {
            Automaton.Push(Home.GetState(this), true);
        }

        public SourceReader? Reader { get; set; } = null;

        public StackAutomaton<string> Automaton { get; private set; } = new StackAutomaton<string>().SetAutoPerformAction();

    }
}
