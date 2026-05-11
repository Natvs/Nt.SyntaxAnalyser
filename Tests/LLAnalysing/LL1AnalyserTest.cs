using Nt.Syntax;
using Nt.Syntax.LLAnalysing;


namespace Nt.Tests.Syntax.LLAnalysing
{
    public class LL1AnalyserTest : SetupFixture
    {
        private static LL1Analyser.AnalyseResult AnalyseString(string filename, string value)
        {
            var reader = SourceReader.CreateFromFile(filename, ['\n', ' '], [";", "="], [';']);
            var analyseResult = reader.AnalyseString(value);

            return analyseResult;
        }

        private static void AssertSyntaxError(LL1Analyser.AnalyseResult result, List<string> expected)
        {
            Assert.Equal(expected.Count, result.SyntaxExceptions.Length);
            foreach (var expected_symbol in expected)
            {
                var exception = result.SyntaxExceptions.FirstOrDefault(e => e.Parsed.Symbol.Name == expected_symbol);
                Assert.NotNull(exception);
            }
        }

        private static void AssertValidResult(LL1Analyser.AnalyseResult result)
        {
            Assert.Empty(result.SyntaxExceptions);
            Assert.Equal(LL1Analyser.EndOfFileStatus.Valid, result.EndOfFileStatus);
        }


        [Fact]
        public void LL1Analyser_WithoutRegex_test1()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_1.txt", "a");

            Assert.Empty(result.SyntaxExceptions);
            Assert.Equal(LL1Analyser.EndOfFileStatus.Valid, result.EndOfFileStatus);
        }

        [Fact]
        public void LL1Analyser_WithoutRegex_test2()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_1.txt", "b");

            AssertSyntaxError(result, ["b"]);
        }

        [Fact]
        public void LL1Analyser_WithoutRegex_test3()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_2.txt", "var a = 1;");

            AssertValidResult(result);
        }

        [Fact]
        public void LL1Analyser_WithoutRegex_test4()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_2.txt", "var d = 1;");

            AssertSyntaxError(result, ["d"]);
        }

        [Fact]
        public void LL1Analyser_WithRegex_test1()
        {
            var analyseResult = AnalyseString("../../../Resources/Analyse/grammar_3.txt", "var d = 123;");

            AssertValidResult(analyseResult);
        }

        [Fact]
        public void LL1Analyser_WithRegex_test2()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_3.txt", "var d% = 123;");

            AssertSyntaxError(result, ["d%"]);
        }

        [Fact]
        public void LL1Analyser_WithRegex_test3()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_3.txt", "var d = 12_3;");

            AssertSyntaxError(result, ["12_3"]);
        }

        [Fact]
        public void LL1Analyser_WithRegex_test4()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_4.txt", "var d = e;");

            Assert.Empty(result.SyntaxExceptions);
            Assert.Equal(LL1Analyser.EndOfFileStatus.Valid, result.EndOfFileStatus);
        }

        [Fact]
        public void LL1Analyser_WithRegex_test5()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_4.txt", "var d = 42;");

            Assert.Empty(result.SyntaxExceptions);
            Assert.Equal(LL1Analyser.EndOfFileStatus.Valid, result.EndOfFileStatus);
        }

        [Fact]
        public void LL1Analyser_WithRegex_test6()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_4.txt", "var d = #;");

            AssertSyntaxError(result, ["#"]);

            Assert.Equal(LL1Analyser.EndOfFileStatus.Valid, result.EndOfFileStatus);
        }
    }
}
