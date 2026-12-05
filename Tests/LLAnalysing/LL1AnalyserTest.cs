using Nt.Syntax;
using Nt.Syntax.LLAnalysing;


namespace Nt.Tests.Syntax.LLAnalysing
{

    internal class Node
    {

        public Node(string Name)
        {
            this.Type = SyntaxNodeType.Terminal;
            this.Name = Name;
        }

        public Node(string Name, List<Node> Children) 
        {
            this.Type = SyntaxNodeType.Node;
            this.Name = Name;
            this.Children = Children;
        }
        public SyntaxNodeType Type { get; private set; }
        public string Name { get; private set; }
        public List<Node> Children { get; } = [];

        public bool CompareWith(SyntaxNode node)
        {
            if (this.Type != node.Type) return false;
            if (this.Name != node.Symbol.Name) return false;
            if (this.Children.Count != node.Children.Length) return false;
            for (int i = 0; i < this.Children.Count; i++)
            {
                if (!this.Children[i].CompareWith(node.Children[i])) return false;
            }

            return true;
        }
    }

    public class LL1AnalyserTest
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

        private static void AssertValidTree(LL1Analyser.AnalyseResult result, Node expected)
        {
            Assert.True(expected.CompareWith(result.Node));
        }

        [Fact]
        public void LL1Analyser_UniqueRule_ValidSourceCode_ShouldValidate()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_1.txt", "a");

            Assert.Empty(result.SyntaxExceptions);
            Assert.Equal(LL1Analyser.EndOfFileStatus.Valid, result.EndOfFileStatus);
        }

        [Fact]
        public void LL1Analyser_UniqueRule_ValidSourceCode_ShouldBuildValidSyntaxTree()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_1.txt", "a");
            var expected = new Node("A", [new Node("a")]);
            AssertValidTree(result, expected);
        }

        [Fact]
        public void LL1Analyser_UniqueRule_WrongSourceCode_ShouldRaiseSyntaxError()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_1.txt", "b");

            AssertSyntaxError(result, ["b"]);
        }

        [Fact]
        public void LL1Analyzer_DeclarationStatement_ValidSourceCode_ShouldValidate()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_2.txt", "var a = 1;");

            AssertValidResult(result);
        }

        [Fact]
        public void LL1Analyzer_DeclarationStatement_ValidSourceCode_ShouldBuildValidSyntaxTree()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_2.txt", "var a = 1;");
            var expected = new Node("A", [
                new Node("var"),
                new Node("IDENT", [new Node("a")]),
                new Node("="),
                new Node("INT", [new Node("1")]),
                new Node(";")
            ]);

            AssertValidTree(result, expected);
        }

        [Fact]
        public void LL1Analyser_DeclarationStatement_WrongSourceCode_ShouldRaiseSyntaxError()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_2.txt", "var d = 1;");

            AssertSyntaxError(result, ["d"]);
        }

        [Fact]
        public void LL1Analyser_DeclarationStatementWithRegex_ValidSourceCode_ShouldValidate()
        {
            var analyseResult = AnalyseString("../../../Resources/Analyse/grammar_3.txt", "var d = 123;");

            AssertValidResult(analyseResult);
        }

        [Fact]
        public void LL1Analyser_DeclarationStatementWithRegex_ValidSourceCode_ShouldBuildValidSyntaxTree()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_3.txt", "var d = 123;");
            var expected = new Node("A", [
                new Node("var"),
                new Node("IDENT", [new Node("d")]),
                new Node("="),
                new Node("INT", [new Node("123")]),
                new Node(";")
            ]);

            AssertValidTree(result, expected);
        }

        [Fact]
        public void LL1Analyser_DeclarationStatementWithRegex_WrongSourceCode_ShouldRaiseSyntaxError()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_3.txt", "var d% = 123;");

            AssertSyntaxError(result, ["d%"]);
        }

        [Fact]
        public void LL1Analyser_DeclarationStatementWithTwoRegex_ValidSourceCode_ShouldValidate()
        {
            var result1 = AnalyseString("../../../Resources/Analyse/grammar_4.txt", "var d = e;");
            var result2 = AnalyseString("../../../Resources/Analyse/grammar_4.txt", "var d = 42;");

            AssertValidResult(result1);
            AssertValidResult(result2);
        }

        [Fact]
        public void LL1Analyser_DeclarationStatementWithTwoRegex_ValidSourceCode_ShouldBuildValidSyntaxTree()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_4.txt", "var d = e;");
            var expected = new Node("A", [
                    new Node("var"),
                    new Node("IDENT", [new Node("d")]),
                    new Node("="),
                    new Node("IDENT_INT", [new Node("e")]),
                    new Node(";")
            ]);

            AssertValidTree(result, expected);
        }

        [Fact]
        public void LL1Analyser_DeclarationStatementWithTwoRegex_WrongSourceCode_ShouldRaiseSyntaxError()
        {
            var result = AnalyseString("../../../Resources/Analyse/grammar_4.txt", "var d = #;");

            AssertSyntaxError(result, ["#"]);

            Assert.Equal(LL1Analyser.EndOfFileStatus.Valid, result.EndOfFileStatus);
        }
    }
}
