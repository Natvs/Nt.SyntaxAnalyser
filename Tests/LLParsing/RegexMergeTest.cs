using static Nt.Tests.Syntax.Utils;

namespace Nt.Tests.Syntax.LLParsing
{
    public class RegexMergeTest
    {

        [Fact]
        public void RegexMerge_SameSymbolRegexs_ShouldMergeRegexs()
        {
            // Test a single factorisation
            AnalyseTest(TestType.RegularExpressions, "regex_test1");
        }

        [Fact]
        public void RegexMerge_SeveralSameSymbolRegexs_ShouldMergeRegexs()
        {
            // Test multiple factorisations
            AnalyseTest(TestType.RegularExpressions, "regex_test2");
        }

        [Fact]
        public void RegexMerge_SameSymbolRuleStaringWithRegex_ShouldMergeRulesAndRegexs()
        {
            // Test nested factorisations
            AnalyseTest(TestType.RegularExpressions, "regex_test3");
        }

    }
}
