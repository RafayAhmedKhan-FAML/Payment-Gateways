using System;
using System.Collections.Generic;
using PaymentGateways.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace PaymentGateways.Infrastructure.Persistence;

public partial class PaymentGatewaysContext : DbContext
{
    public PaymentGatewaysContext()
    {
    }

    public PaymentGatewaysContext(DbContextOptions<PaymentGatewaysContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FamlApplicationChannel> FamlApplicationChannels { get; set; }
    public virtual DbSet<FamlFolioRaast> FamlFolioRaasts { get; set; }

    public virtual DbSet<RaastIbanTitle> RaastIbanTitle { get; set; }

    public virtual DbSet<HfAggregatedCounter> HfAggregatedCounters { get; set; }

    public virtual DbSet<HfCounter> HfCounters { get; set; }

    public virtual DbSet<HfDistributedLock> HfDistributedLocks { get; set; }

    public virtual DbSet<HfHash> HfHashes { get; set; }

    public virtual DbSet<HfJob> HfJobs { get; set; }

    public virtual DbSet<HfJobParameter> HfJobParameters { get; set; }

    public virtual DbSet<HfJobQueue> HfJobQueues { get; set; }

    public virtual DbSet<HfJobState> HfJobStates { get; set; }

    public virtual DbSet<HfList> HfLists { get; set; }

    public virtual DbSet<HfServer> HfServers { get; set; }

    public virtual DbSet<HfSet> HfSets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("FAMLDIGITAL")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<FamlApplicationChannel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0023113");

            entity.ToTable("FAML_APPLICATION_CHANNELS");

            entity.HasIndex(e => e.ChannelId, "UC_CHANNEL_ID").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.ChannelId)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("CHANNEL_ID");
            entity.Property(e => e.ChannelName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHANNEL_NAME");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USERNAME");
        });

        modelBuilder.Entity<RaastIbanTitle>(e =>
        {
            e.ToTable("RAAST_IBAN_TITLE");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("ID").ValueGeneratedOnAdd();
            e.Property(x => x.Cnic).HasColumnName("CNIC").HasMaxLength(15).IsRequired();
            e.Property(x => x.Iban).HasColumnName("IBAN").HasMaxLength(34).IsRequired();
            e.Property(x => x.Title).HasColumnName("TITLE").HasMaxLength(200).IsRequired();
            e.Property(x => x.PairingStatus).HasColumnName("PAIRING_STATUS").HasMaxLength(30);
            e.Property(x => x.CreatedAt).HasColumnName("CREATED_AT");
            e.Property(x => x.UpdatedAt).HasColumnName("UPDATED_AT");
            e.HasIndex(x => new { x.Cnic, x.Iban }).IsUnique().HasDatabaseName("UQ_RAAST_IBAN_TITLE");
        });

        modelBuilder.Entity<HfAggregatedCounter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024272");

            entity.ToTable("HF_AGGREGATED_COUNTER");

            entity.HasIndex(e => e.Key, "SYS_C0024273").IsUnique();

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ExpireAt)
                .HasPrecision(4)
                .HasColumnName("EXPIRE_AT");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY");
            entity.Property(e => e.Value)
                .HasPrecision(10)
                .HasColumnName("VALUE");
        });

        modelBuilder.Entity<FamlFolioRaast>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FAML_FOLIO_RAAST");

            entity.Property(e => e.Foliono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FOLIONO");
            entity.Property(e => e.Fundcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FUNDCODE");
            entity.Property(e => e.RaastChannel)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("RAAST_CHANNEL");
            entity.Property(e => e.RaastCreated)
                .HasColumnType("DATE")
                .HasColumnName("RAAST_CREATED");
            entity.Property(e => e.Raastid)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("RAASTID");
        });

        modelBuilder.Entity<HfCounter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024271");

            entity.ToTable("HF_COUNTER");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ExpireAt)
                .HasPrecision(4)
                .HasColumnName("EXPIRE_AT");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY");
            entity.Property(e => e.Value)
                .HasPrecision(10)
                .HasColumnName("VALUE");
        });

        modelBuilder.Entity<HfDistributedLock>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HF_DISTRIBUTED_LOCK");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(4)
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.Resource)
                .HasMaxLength(100)
                .HasColumnName("RESOURCE");
        });

        modelBuilder.Entity<HfHash>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024274");

            entity.ToTable("HF_HASH");

            entity.HasIndex(e => new { e.Key, e.Field }, "SYS_C0024275").IsUnique();

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ExpireAt)
                .HasPrecision(4)
                .HasColumnName("EXPIRE_AT");
            entity.Property(e => e.Field)
                .HasMaxLength(40)
                .HasColumnName("FIELD");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY");
            entity.Property(e => e.Value)
                .HasColumnType("NCLOB")
                .HasColumnName("VALUE");
        });

        modelBuilder.Entity<HfJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024270");

            entity.ToTable("HF_JOB");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Arguments)
                .HasColumnType("NCLOB")
                .HasColumnName("ARGUMENTS");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(4)
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.ExpireAt)
                .HasPrecision(4)
                .HasColumnName("EXPIRE_AT");
            entity.Property(e => e.InvocationData)
                .HasColumnType("NCLOB")
                .HasColumnName("INVOCATION_DATA");
            entity.Property(e => e.StateId)
                .HasPrecision(10)
                .HasColumnName("STATE_ID");
            entity.Property(e => e.StateName)
                .HasMaxLength(20)
                .HasColumnName("STATE_NAME");
        });

        modelBuilder.Entity<HfJobParameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024276");

            entity.ToTable("HF_JOB_PARAMETER");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.JobId)
                .HasPrecision(10)
                .HasColumnName("JOB_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("NAME");
            entity.Property(e => e.Value)
                .HasColumnType("NCLOB")
                .HasColumnName("VALUE");

            entity.HasOne(d => d.Job).WithMany(p => p.HfJobParameters)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_JOB_PARAMETER_JOB");
        });

        modelBuilder.Entity<HfJobQueue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024278");

            entity.ToTable("HF_JOB_QUEUE");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.FetchToken)
                .HasMaxLength(36)
                .HasColumnName("FETCH_TOKEN");
            entity.Property(e => e.FetchedAt)
                .HasPrecision(4)
                .HasColumnName("FETCHED_AT");
            entity.Property(e => e.JobId)
                .HasPrecision(10)
                .HasColumnName("JOB_ID");
            entity.Property(e => e.Queue)
                .HasMaxLength(50)
                .HasColumnName("QUEUE");

            entity.HasOne(d => d.Job).WithMany(p => p.HfJobQueues)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_JOB_QUEUE_JOB");
        });

        modelBuilder.Entity<HfJobState>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024280");

            entity.ToTable("HF_JOB_STATE");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(4)
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.Data)
                .HasColumnType("NCLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.JobId)
                .HasPrecision(10)
                .HasColumnName("JOB_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("NAME");
            entity.Property(e => e.Reason)
                .HasMaxLength(100)
                .HasColumnName("REASON");

            entity.HasOne(d => d.Job).WithMany(p => p.HfJobStates)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_JOB_STATE_JOB");
        });

        modelBuilder.Entity<HfList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024285");

            entity.ToTable("HF_LIST");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ExpireAt)
                .HasPrecision(4)
                .HasColumnName("EXPIRE_AT");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY");
            entity.Property(e => e.Value)
                .HasColumnType("NCLOB")
                .HasColumnName("VALUE");
        });

        modelBuilder.Entity<HfServer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024282");

            entity.ToTable("HF_SERVER");

            entity.Property(e => e.Id)
                .HasMaxLength(100)
                .HasColumnName("ID");
            entity.Property(e => e.Data)
                .HasColumnType("NCLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.LastHeartBeat)
                .HasPrecision(4)
                .HasColumnName("LAST_HEART_BEAT");
        });

        modelBuilder.Entity<HfSet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0024283");

            entity.ToTable("HF_SET");

            entity.HasIndex(e => new { e.Key, e.Value }, "SYS_C0024284").IsUnique();

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ExpireAt)
                .HasPrecision(4)
                .HasColumnName("EXPIRE_AT");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY");
            entity.Property(e => e.Score)
                .HasColumnType("FLOAT")
                .HasColumnName("SCORE");
            entity.Property(e => e.Value)
                .HasMaxLength(255)
                .HasColumnName("VALUE");
        });

        modelBuilder.HasSequence("HF_JOB_ID_SEQ");
        modelBuilder.HasSequence("HF_SEQUENCE");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
