using Nt.Syntax;
using Nt.Tests.Syntax;

namespace Nt.Tests.Syntax.LLParsing {
    public class LL1ParserTest : SetupFixture
    {

        [Fact]
        public void TestParseGrammarFromString()
        {
            string grammarText = "T = {a}";
            SyntaxParserConfig.GetConfig().SetSymbolFactory(new Nt.Syntax.LLAnalysing.SyntaxSymbolFactory());

            var parser = new SyntaxParser();
            var grammar = parser.ParseString(grammarText);

            Assert.IsType<Nt.Syntax.LLAnalysing.SyntaxSymbol>(grammar.Terminals[0].Symbol);
        }

    }
}
