using System;
using Microsoft.Extensions.DependencyInjection;

namespace WebMVC.Infrastructure.Services;

public class DataPortServiceFactory<TEntity> : IDataPortServiceFactory<TEntity> where TEntity : class
{
    private readonly IServiceProvider _serviceProvider;

    public DataPortServiceFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IImportService<TEntity> GetImportService(string contentType)
    {
        // Робимо перевірку гнучкою, щоб браузер не блокував файли через дивні MIME-типи
        if (contentType.Contains("spreadsheetml") || contentType.Contains("excel") || contentType.Contains("octet-stream") || contentType.Contains("empty"))
        {
            return _serviceProvider.GetRequiredService<IImportService<TEntity>>();
        }
        throw new InvalidOperationException($"Формат файлу '{contentType}' не підтримується. Завантажте .xlsx");
    }

    public IExportService<TEntity> GetExportService(string contentType)
    {
        if (contentType.Contains("spreadsheetml") || contentType.Contains("excel"))
        {
            return _serviceProvider.GetRequiredService<IExportService<TEntity>>();
        }
        throw new InvalidOperationException($"Формат файлу '{contentType}' не підтримується для експорту.");
    }
}