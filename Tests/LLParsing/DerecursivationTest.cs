using Nt.Syntax.LLParsing;
using Nt.Syntax;
using static Nt.Tests.Syntax.Utils;

namespace Nt.Tests.Syntax.LLParsing
{
    public class DerecursivationTest
    {
        private static void TestDerecursivation(string testname)
        {
            var rawGrammar = ParseTest(TestType.Recursion, $"Raw/{testname}");
            var result_grammar = ParseTest(TestType.Recursion, $"Result/{testname}_result");

            rawGrammar = Derecursivation.EliminateRecursivity(rawGrammar);

            Assert.True(Comparator.CompareGrammars(rawGrammar, result_grammar));
        }

        [Fact]
        public void LL1Parser_rec_test1()
        {
            // Test simple direct recursivity elimination
            TestDerecursivation("rec_test1");
        }

        [Fact]
        public void LL1Parser_rec_test2()
        {
            // Test direct recursivity elimination on two non-terminals
            TestDerecursivation("rec_test2");
        }

        [Fact]
        public void LL1Parser_rec_test3()
        {
            // Test indirect recursivity elimination
            TestDerecursivation("rec_test3");
        }

        [Fact]
        public void LL1Parser_rec_test4()
        {
            // Test double direct recursivity elimination
            TestDerecursivation("rec_test4");
        }

        [Fact]
        public void LL1Parser_rec_test5()
        {
            // Test double indirect recursivity elimination
            TestDerecursivation("rec_test5");
        }

        [Fact]
        public void LL1Parser_rec_test6()
        {
            // Test indirect derecursivity when first symbol has two derivations
            TestDerecursivation("rec_test6");
        }

        [Fact]
        public void LL1Parser_rec_test7()
        {
            // Test mixed direct and indirect recursivity elimination
            TestDerecursivation("rec_test7");
        }
    }
}
