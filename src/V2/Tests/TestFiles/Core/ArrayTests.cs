namespace ServiceQuery.Xunit
{
    public class ArrayTests
    {
        [Fact]
        public void EqualMatchesByteAndCharArraysByValue()
        {
            var source = GetRecords();

            var byteQuery = ServiceQueryBuilder.New()
                .IsEqual(nameof(ArrayQueryRecord.ByteArray), "beta")
                .Build();
            var byteResult = byteQuery.Apply(source).ToList();

            Assert.Single(byteResult);
            Assert.True(byteResult[0].ByteArray.SequenceEqual(System.Text.Encoding.UTF8.GetBytes("beta")));

            var charQuery = ServiceQueryBuilder.New()
                .IsEqual(nameof(ArrayQueryRecord.CharArray), "beta")
                .Build();
            var charResult = charQuery.Apply(source).ToList();

            Assert.Single(charResult);
            Assert.True(charResult[0].CharArray.SequenceEqual("beta".ToCharArray()));
        }

        [Fact]
        public void ContainsMatchesStringArraysAndListsByElement()
        {
            var source = GetRecords();

            var arrayQuery = ServiceQueryBuilder.New()
                .Contains(nameof(ArrayQueryRecord.StringArray), "beta")
                .Build();
            var arrayResult = arrayQuery.Apply(source).ToList();

            Assert.Single(arrayResult);
            Assert.Contains("beta", arrayResult[0].StringArray);

            var listQuery = ServiceQueryBuilder.New()
                .Contains(nameof(ArrayQueryRecord.StringList), "beta")
                .Build();
            var listResult = listQuery.Apply(source).ToList();

            Assert.Single(listResult);
            Assert.Contains("beta", listResult[0].StringList);
        }

        [Fact]
        public void SelectPreservesArrayAndCollectionValues()
        {
            var source = GetRecords();
            var query = ServiceQueryBuilder.New()
                .Select(nameof(ArrayQueryRecord.ByteArray))
                .Select(nameof(ArrayQueryRecord.CharArray))
                .Select(nameof(ArrayQueryRecord.StringArray))
                .Select(nameof(ArrayQueryRecord.StringList))
                .Build();

            var result = query.Apply(source).ToList();

            Assert.Equal(2, result.Count);
            Assert.True(result[0].ByteArray.SequenceEqual(source.First().ByteArray));
            Assert.True(result[0].CharArray.SequenceEqual(source.First().CharArray));
            Assert.True(result[0].StringArray.SequenceEqual(source.First().StringArray));
            Assert.True(result[0].StringList.SequenceEqual(source.First().StringList));
        }

        private static IQueryable<ArrayQueryRecord> GetRecords()
        {
            return new[]
            {
                new ArrayQueryRecord
                {
                    ByteArray = System.Text.Encoding.UTF8.GetBytes("alpha"),
                    CharArray = "alpha".ToCharArray(),
                    StringArray = new[] { "alpha", "first" },
                    StringList = new List<string> { "alpha", "first" }
                },
                new ArrayQueryRecord
                {
                    ByteArray = System.Text.Encoding.UTF8.GetBytes("beta"),
                    CharArray = "beta".ToCharArray(),
                    StringArray = new[] { "beta", "second" },
                    StringList = new List<string> { "beta", "second" }
                }
            }.AsQueryable();
        }
    }

    public class ArrayQueryRecord
    {
        public byte[] ByteArray { get; set; }
        public char[] CharArray { get; set; }
        public string[] StringArray { get; set; }
        public List<string> StringList { get; set; }
    }
}
