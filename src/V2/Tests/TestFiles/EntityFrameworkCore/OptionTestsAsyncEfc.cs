using Microsoft.EntityFrameworkCore;

namespace ServiceQuery.Xunit
{
    public class OptionTestsAsyncEfc : OptionTestsAsyncEfc<TestClass>
    {
        public override IQueryable<TestClass> GetTestList()
        {
            return new TestClass().GetDefaultList().AsQueryable();
        }

        public override IQueryable<TestClass> GetTestNullCopyList()
        {
            var list = new TestClass().GetDefaultList();
            foreach (var item in list)
                item.CopyToNullVals();
            return list.AsQueryable();
        }

        public override Task<IQueryable<TestClass>> GetTestListAsync()
        {
            return Task.FromResult(new TestClass().GetDefaultList().AsAsyncInMemoryQueryable());
        }

        public override Task<IQueryable<TestClass>> GetTestNullCopyListAsync()
        {
            var list = new TestClass().GetDefaultList();
            foreach (var item in list)
                item.CopyToNullVals();
            return Task.FromResult(list.AsAsyncInMemoryQueryable());
        }
    }

    public abstract class OptionTestsAsyncEfc<T> : BaseTest<T> where T : class, ITestClass, new()
    {
        [Fact]
        public async Task PropertyNameSensitivity()
        {
            var sourceQueryable = await GetTestListAsync();

            var req = ServiceQueryRequestBuilder.New().IsEqual(nameof(TestClass.IntVal), "1").Build();
            var resp = await req.ExecuteAsync(sourceQueryable, cancellationToken: TestContext.Current.CancellationToken);
            Assert.True(resp.List.Count == 1);

            req = ServiceQueryRequestBuilder.New().IsEqual("intval", "1").Build();

            ServiceQueryOptions options = new ServiceQueryOptions()
            {
                PropertyNameCaseSensitive = true
            };
            await Assert.ThrowsAsync<ServiceQueryException>(async () =>
            {
                resp = await req.ExecuteAsync(sourceQueryable, options, TestContext.Current.CancellationToken);
            });
        }

        [Fact]
        public async Task NullOptions()
        {
            var sourceQueryable = await GetTestListAsync();

            var req = ServiceQueryRequestBuilder.New().Select(nameof(TestClass.IntVal)).IsEqual(nameof(TestClass.IntVal), "1").Build();

            var sq = req.GetServiceQuery();
            var q2 = sq.Apply(sourceQueryable);

            ServiceQueryOptions serviceQueryOptions = new ServiceQueryOptions();
            var qo = sq.BuildOrderByExpression(sourceQueryable, serviceQueryOptions);
            var qs = sq.BuildSelectExpression<TestClass>(serviceQueryOptions);
            var qw = sq.BuildWhereExpression<TestClass>(serviceQueryOptions);
            var ea = sq.ExecuteAggregate(sourceQueryable, serviceQueryOptions);
            var sp = sq.GetSelectProperties<TestClass>(serviceQueryOptions);

            qo = sq.BuildOrderByExpression(sourceQueryable, null);
            qs = sq.BuildSelectExpression<TestClass>(null);
            qw = sq.BuildWhereExpression<TestClass>(null);
            ea = sq.ExecuteAggregate(sourceQueryable, null);
            sp = sq.GetSelectProperties<TestClass>(null);
        }
    }
}