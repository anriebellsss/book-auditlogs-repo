using Books.Application.Common;
using Books.Application.Repositories;
using Books.Domain.Entities;
using Books.Infrastructure.Common;
using Books.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Books.Infrastructure.ServiceRegistrations;

public static class RepositoryRegistrationExtensions
{
    public static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<ICommandRepository<Book>, BookRepository>();
        services.AddScoped<IQueryRepository<Book>, BookRepository>();
        services.AddScoped<IQueryAuditRepository<Book>, BookRepository>();

        services.AddScoped<ICommandRepository<Author>, AuthorRepository>();
        services.AddScoped<IAuthorQueryRepository, AuthorRepository>();

        services.AddScoped<IQueryAuditRepository<BookAuthor>, BookAuthorRepository>();

        services.AddScoped<ICommandRepository<BookAuditLog>, BookAuditLogRepository>();
        services.AddScoped<IBookAuditLogQueryRepository, BookAuditLogRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}

