using Microsoft.EntityFrameworkCore;
using Moq;
// using WebTests.Reservation;

namespace WebTests.Utilities;

public static class DbContextMockHelper
{
    public static Mock<DbSet<T>> GetMockDbSet<T>(List<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var mockSet = new Mock<DbSet<T>>();

        // Setup for IQueryable
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

        // Setup for async operations
        mockSet.As<IAsyncEnumerable<T>>()
            .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));

        // Setup for FindAsync
        mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>()))
            .Returns((object[] ids) => ValueTask.FromResult(data.FirstOrDefault(d => ids.Contains(ids.First()))));

        // Setup for Add method
        mockSet.Setup(m => m.Add(It.IsAny<T>())).Callback<T>((entity) => data.Add(entity));
        
        // Setup for Remove method
        mockSet.Setup(m => m.Remove(It.IsAny<T>())).Callback<T>((entity) => data.Remove(entity));

        return mockSet;
    }
}