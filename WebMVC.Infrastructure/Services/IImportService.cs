using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace WebMVC.Infrastructure.Services;

public interface IImportService<TEntity> where TEntity : class
{
    Task<List<string>> ImportFromStreamAsync(Stream stream, CancellationToken cancellationToken);
}