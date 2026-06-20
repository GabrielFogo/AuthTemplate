using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Infrastructure.Services;

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
