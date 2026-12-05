using Nt.Syntax;
using Nt.Syntax.Structures;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Enumeration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nt.Tests.Syntax
{
    internal class Utils
    {
        public enum TestType
        {
            General,
            Abstraction,
            Factorisation,
            Recursion,
            RegularExpressions,
            Rules,
        }

        private static string GetFileName(TestType type, string filename)
        {
            return type switch
            {
                TestType.General => $"../../../Resources/Analyse/{filename}.txt",
                TestType.Abstraction => $"../../../Resources/Abstraction/{filename}.txt",
                TestType.Factorisation => $"../../../Resources/Fact/{filename}.txt",
                TestType.Recursion => $"../../../Resources/Rec/{filename}.txt",
                TestType.RegularExpressions => $"../../../Resources/Regex/{filename}.txt",
                TestType.Rules => $"../../../Resources/Rules/{filename}.txt",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }

        public static Grammar ParseTest(TestType type, string filename)
        {
            var filePath = GetFileName(type, filename);
            var parser = new SyntaxParser();
            var grammar = parser.ParseFile(filePath);
            return grammar;
        }

        public static Grammar ParseTest(SyntaxParser parser, TestType type, string filename)
        {
            var filePath = GetFileName(type, filename);
            var grammar = parser.ParseFile(filePath);
            return grammar;
        }

        public static void AnalyseTest(TestType type, string testname)
        {
            var rawpath = GetFileName(type, $"Raw/{testname}");
            var resultpath = GetFileName(type, $"Result/{testname}_result");

            var source_reader = SourceReader.CreateFromFile(rawpath, ['\n', ' ', '\t'], ["{", "}", ":", ";"], [';', '}']);
            var result_reader = SourceReader.CreateFromFile(resultpath, ['\n', ' ', '\t'], ["{", "}", ":", ";"], [';', '}']);

            Assert.True(Comparator.CompareGrammars(source_reader.GetGrammar(), result_reader.GetGrammar()));
        }


        internal static void AssertContains<T>(IEnumerable<T> collection, IEnumerable<T> expected)
        {
            Assert.Equal(expected.Count(), collection.Count());
            foreach (var item in expected)
            {
                Assert.Contains(item, collection);
            }
        }
        internal static void AssertEmpty(Dictionary<string, IEnumerable<string>> dict, string key)
        {
            Assert.False(dict.ContainsKey(key));
        }
    }
}
