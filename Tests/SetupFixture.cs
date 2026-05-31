using Nt.Parser.Symbols;
using Nt.Syntax;
using Nt.Syntax.LLParsing;
using static Nt.Syntax.LLAnalysing.Utils;

namespace Nt.Tests.Syntax
{
    public class SetupFixture
    {

        protected static void TestLLParsing(string rawpath, string resultpath)
        {
            var source_reader = SourceReader.CreateFromFile(rawpath, ['\n', ' ', '\t'], ["{", "}", ":", ";"], [';', '}']);
            var result_reader = SourceReader.CreateFromFile(resultpath, ['\n', ' ', '\t'], ["{", "}", ":", ";"], [';', '}']);

            Assert.True(Comparator.CompareGrammars(source_reader.GetGrammar(), result_reader.GetGrammar()));
        }

    }
}
