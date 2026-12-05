using Nt.Syntax;
using static Nt.Tests.Syntax.Utils;
using Nt.Syntax.Blocks;
using Nt.Syntax.Payload;
using Nt.Syntax.Abstraction;

namespace Nt.Tests.Syntax.Abstraction
{
    public class AbstractionTest
    {

        [Fact]
        public void Abstraction_ParseGrammar_ShouldAcceptAbstractionSyntax()
        {
            var reader = SourceReader.CreateFromFile("../../../Resources/Abstraction/abstraction_test1.txt", [], [], []);
            var grammar = reader.GetGrammar();

            Assert.True(grammar.NonTerminals[0].TryGetPayload<AbstractionPayload>(out var payload));

            Assert.Equal("AXIOM", payload.Symbol);
            Assert.Equal("ROOT", payload.Name);

            Assert.Equal(1, payload.Fields.Length);

            Assert.Equal("FRUIT", payload.Fields[0].Symbol);
            Assert.Equal("fruit", payload.Fields[0].Name);

            Assert.True(payload.Fields[0].IsCollection);
        }
    
    }
}
