namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class LogConfiguration : IEntityTypeConfiguration<Log>
{
    public void Configure(EntityTypeBuilder<Log> entity)
    {
        entity.HasKey(e => e.LogId);

        entity.Property(e => e.LogId)
            .ValueGeneratedOnAdd();

        entity.Property(e => e.Level)
            .HasMaxLength(50)
            .IsRequired();

        entity.Property(e => e.Message)
            .IsRequired();

        entity.Property(e => e.LoggerName)
            .HasMaxLength(500);

        entity.Property(e => e.CreatedAtUtc)
            .IsRequired();

        entity.Property(e => e.Timestamp)
            .IsRequired();

        entity.Property(e => e.ExceptionMessage)
            .HasMaxLength(2000);

        entity.Property(e => e.ExceptionType)
            .HasMaxLength(500);

        entity.Property(e => e.StackTrace)
            .HasColumnType("text");

        entity.Property(e => e.InnerException)
            .HasMaxLength(4000);

        entity.Property(e => e.ExceptionSource)
            .HasMaxLength(500);

        entity.Property(e => e.HttpMethod)
            .HasMaxLength(10);

        entity.Property(e => e.RequestPath)
            .HasMaxLength(2000);

        entity.Property(e => e.QueryString)
            .HasMaxLength(2000);

        entity.Property(e => e.RouteParameters)
            .HasMaxLength(2000);

        entity.Property(e => e.RequestBody)
            .HasMaxLength(4000);

        entity.Property(e => e.RequestHeaders)
            .HasMaxLength(4000);

        entity.Property(e => e.StatusCode);

        entity.Property(e => e.ResponseBody)
            .HasMaxLength(4000);

        entity.Property(e => e.ResponseTimeMs);

        entity.Property(e => e.IpAddress)
            .HasMaxLength(50);

        entity.Property(e => e.UserAgent)
            .HasMaxLength(500);

        entity.Property(e => e.UserId)
            .HasMaxLength(100);

        entity.Property(e => e.Username)
            .HasMaxLength(200);

        entity.Property(e => e.CustomData)
            .HasColumnType("text");

        entity.Property(e => e.Environment)
            .HasMaxLength(50);

        entity.Property(e => e.MachineName)
            .HasMaxLength(200);

        entity.Property(e => e.ApplicationName)
            .HasMaxLength(200);

        entity.Property(e => e.CorrelationId);

        entity.HasIndex(e => e.CreatedAtUtc)
            .HasDatabaseName("IX_Logs_CreatedAtUtc");

        entity.HasIndex(e => e.Level)
            .HasDatabaseName("IX_Logs_Level");

        entity.HasIndex(e => e.CorrelationId)
            .HasDatabaseName("IX_Logs_CorrelationId");

        entity.HasIndex(e => e.UserId)
            .HasDatabaseName("IX_Logs_UserId");
    }
}
