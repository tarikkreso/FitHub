using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FitHub.Infrastructure.Database;

public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
