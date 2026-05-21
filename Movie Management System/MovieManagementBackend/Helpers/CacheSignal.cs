using Microsoft.Extensions.Primitives;
using System.Threading;

namespace MovieManagementBackend.Helpers;

public class CacheSignal
{
    private CancellationTokenSource _moviesCts = new();
    private CancellationTokenSource _categoriesCts = new();

    public IChangeToken GetMoviesChangeToken() => new CancellationChangeToken(_moviesCts.Token);
    public IChangeToken GetCategoriesChangeToken() => new CancellationChangeToken(_categoriesCts.Token);

    public void ResetMoviesCache()
    {
        _moviesCts.Cancel();
        _moviesCts.Dispose();
        _moviesCts = new CancellationTokenSource();
    }

    public void ResetCategoriesCache()
    {
        _categoriesCts.Cancel();
        _categoriesCts.Dispose();
        _categoriesCts = new CancellationTokenSource();
    }
}
