using Nt.Syntax.LLAnalysing;
using Nt.Syntax;

using static Nt.Tests.Syntax.Utils;

namespace Nt.Tests.Syntax.LLAnalysing
{
    public class EmptyAnalyserTest : SetupFixture
    {
        private static List<string> GetEmptyGenerators(string filename)
        {
            var grammar = ParseTest(TestType.General, "Empty/" + filename);
            var emptygenerators = EmptyAnalyser.Analyse(grammar);
            return [.. emptygenerators.Select(g => g.Name)];
        }

        [Fact]
        public void EmptyGenerator_test1()
        {
            var emptygenerators = GetEmptyGenerators("empty_test1");

            Assert.Empty(emptygenerators);
        }

        [Fact]
        public void EmptyGenerator_test2()
        {
            var emptygenerators = GetEmptyGenerators("empty_test2");

            Assert.Single(emptygenerators);
            Assert.Contains("EMPTY", emptygenerators);
        }

        [Fact]
        public void EmptyGenerator_test3()
        {
            var emptygenerators = GetEmptyGenerators("empty_test3");

            Assert.Single(emptygenerators);
            Assert.Contains("EMPTY", emptygenerators);
        }

        [Fact]
        public void EmptyGenertor_test4()
        {
            var emptygenerators = GetEmptyGenerators("empty_test4");

            Assert.Equal(2, emptygenerators.Count);
            Assert.Contains("A", emptygenerators);
            Assert.Contains("B", emptygenerators);
        }

        [Fact]
        public void EmptyGenertor_test5()
        {
            var emptygenerators = GetEmptyGenerators("empty_test5");

            Assert.Single(emptygenerators);
            Assert.Contains("B", emptygenerators);
        }

    }
}
