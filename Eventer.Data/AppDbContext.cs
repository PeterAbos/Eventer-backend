using System;
using System.Collections.Generic;
using Eventer.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eventer.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Program> Programs { get; set; }

    public virtual DbSet<ProgramUser> ProgramUsers { get; set; }

    public virtual DbSet<Entities.Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserEvent> UserEvents { get; set; }

    public virtual DbSet<UserEventEffectivePermission> UserEventEffectivePermissions { get; set; }

    public virtual DbSet<UserEventPermission> UserEventPermissions { get; set; }

    public virtual DbSet<WorkGroup> WorkGroups { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("events")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.CreatedBy, "created_by");

            entity.HasIndex(e => new { e.Status, e.StartDate }, "idx_events_search");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("location");
            entity.Property(e => e.MaxParticipants)
                .HasColumnType("int(11)")
                .HasColumnName("max_participants");
            entity.Property(e => e.NeedToApply).HasColumnName("need_to_apply");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'private'")
                .HasColumnType("enum('private','public')")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Events)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("events_ibfk_1");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("notifications")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.EventId, "event_id");

            entity.HasIndex(e => e.SenderId, "sender_id");

            entity.HasIndex(e => e.WorkGroupId, "work_group_id");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Audience)
                .HasDefaultValueSql("'ALL'")
                .HasColumnType("enum('ALL','ATTENDEES','STAFF','WORK_GROUP')")
                .HasColumnName("audience");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EventId)
                .HasColumnType("int(11)")
                .HasColumnName("event_id");
            entity.Property(e => e.SenderId)
                .HasColumnType("int(11)")
                .HasColumnName("sender_id");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");
            entity.Property(e => e.WorkGroupId)
                .HasColumnType("int(11)")
                .HasColumnName("work_group_id");

            entity.HasOne(d => d.Event).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("notifications_ibfk_1");

            entity.HasOne(d => d.Sender).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("notifications_ibfk_2");

            entity.HasOne(d => d.WorkGroup).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.WorkGroupId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("notifications_ibfk_3");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("permissions")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Code, "code").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
        });

        modelBuilder.Entity<Program>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("programs")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => new { e.EventId, e.StartTime }, "idx_programs_event_start");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.EventId)
                .HasColumnType("int(11)")
                .HasColumnName("event_id");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("location");
            entity.Property(e => e.MaxParticipants)
                .HasColumnType("int(11)")
                .HasColumnName("max_participants");
            entity.Property(e => e.NeedToApply).HasColumnName("need_to_apply");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");

            entity.HasOne(d => d.Event).WithMany(p => p.Programs)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("programs_ibfk_1");
        });

        modelBuilder.Entity<ProgramUser>(entity =>
        {
            entity.HasKey(e => new { e.ProgramId, e.UserId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("program_user")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.ProgramId)
                .HasColumnType("int(11)")
                .HasColumnName("program_id");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
            entity.Property(e => e.AppliedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("applied_at");

            entity.HasOne(d => d.Program).WithMany(p => p.ProgramUsers)
                .HasForeignKey(d => d.ProgramId)
                .HasConstraintName("program_user_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.ProgramUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("program_user_ibfk_2");
        });

        modelBuilder.Entity<Entities.Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tasks")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.CreatedBy, "created_by");

            entity.HasIndex(e => e.EventId, "event_id");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.DueDate)
                .HasColumnType("datetime")
                .HasColumnName("due_date");
            entity.Property(e => e.EventId)
                .HasColumnType("int(11)")
                .HasColumnName("event_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'todo'")
                .HasColumnType("enum('todo','in_progress','done')")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("tasks_ibfk_2");

            entity.HasOne(d => d.Event).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("tasks_ibfk_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("users")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.IsSiteAdmin).HasColumnName("is_site_admin");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");

            entity.HasMany(d => d.WorkGroups).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "WorkGroupUser",
                    r => r.HasOne<WorkGroup>().WithMany()
                        .HasForeignKey("WorkGroupId")
                        .HasConstraintName("work_group_user_ibfk_2"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("work_group_user_ibfk_1"),
                    j =>
                    {
                        j.HasKey("UserId", "WorkGroupId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("work_group_user")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "WorkGroupId" }, "work_group_id");
                        j.IndexerProperty<int>("UserId")
                            .HasColumnType("int(11)")
                            .HasColumnName("user_id");
                        j.IndexerProperty<int>("WorkGroupId")
                            .HasColumnType("int(11)")
                            .HasColumnName("work_group_id");
                    });
        });

        modelBuilder.Entity<UserEvent>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.EventId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("user_event")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.EventId, "event_id");

            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
            entity.Property(e => e.EventId)
                .HasColumnType("int(11)")
                .HasColumnName("event_id");
            entity.Property(e => e.AppliedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("applied_at");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'pending'")
                .HasColumnType("enum('pending','accepted','rejected')")
                .HasColumnName("status");

            entity.HasOne(d => d.Event).WithMany(p => p.UserEvents)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("user_event_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.UserEvents)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_event_ibfk_1");
        });

        modelBuilder.Entity<UserEventEffectivePermission>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("user_event_effective_permission");

            entity.Property(e => e.EventId)
                .HasColumnType("int(11)")
                .HasColumnName("event_id");
            entity.Property(e => e.PermissionId)
                .HasColumnType("int(11)")
                .HasColumnName("permission_id");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<UserEventPermission>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.EventId, e.PermissionId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity
                .ToTable("user_event_permission")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.PermissionId, "permission_id");

            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
            entity.Property(e => e.EventId)
                .HasColumnType("int(11)")
                .HasColumnName("event_id");
            entity.Property(e => e.PermissionId)
                .HasColumnType("int(11)")
                .HasColumnName("permission_id");
            entity.Property(e => e.IsGranted)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_granted");

            entity.HasOne(d => d.Permission).WithMany(p => p.UserEventPermissions)
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("user_event_permission_ibfk_2");

            entity.HasOne(d => d.UserEvent).WithMany(p => p.UserEventPermissions)
                .HasForeignKey(d => new { d.UserId, d.EventId })
                .HasConstraintName("user_event_permission_ibfk_1");
        });

        modelBuilder.Entity<WorkGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("work_groups")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => new { e.EventId, e.Name }, "uq_work_groups_event_name").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.EventId)
                .HasColumnType("int(11)")
                .HasColumnName("event_id");
            entity.Property(e => e.Name).HasColumnName("name");

            entity.HasOne(d => d.Event).WithMany(p => p.WorkGroups)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("work_groups_ibfk_1");

            entity.HasMany(d => d.Permissions).WithMany(p => p.WorkGroups)
                .UsingEntity<Dictionary<string, object>>(
                    "WorkGroupPermission",
                    r => r.HasOne<Permission>().WithMany()
                        .HasForeignKey("PermissionId")
                        .HasConstraintName("work_group_permission_ibfk_2"),
                    l => l.HasOne<WorkGroup>().WithMany()
                        .HasForeignKey("WorkGroupId")
                        .HasConstraintName("work_group_permission_ibfk_1"),
                    j =>
                    {
                        j.HasKey("WorkGroupId", "PermissionId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("work_group_permission")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "PermissionId" }, "permission_id");
                        j.IndexerProperty<int>("WorkGroupId")
                            .HasColumnType("int(11)")
                            .HasColumnName("work_group_id");
                        j.IndexerProperty<int>("PermissionId")
                            .HasColumnType("int(11)")
                            .HasColumnName("permission_id");
                    });

            entity.HasMany(d => d.Tasks).WithMany(p => p.WorkGroups)
                .UsingEntity<Dictionary<string, object>>(
                    "WorkGroupTask",
                    r => r.HasOne<Entities.Task>().WithMany()
                        .HasForeignKey("TaskId")
                        .HasConstraintName("work_group_task_ibfk_2"),
                    l => l.HasOne<WorkGroup>().WithMany()
                        .HasForeignKey("WorkGroupId")
                        .HasConstraintName("work_group_task_ibfk_1"),
                    j =>
                    {
                        j.HasKey("WorkGroupId", "TaskId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("work_group_task")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "TaskId" }, "task_id");
                        j.IndexerProperty<int>("WorkGroupId")
                            .HasColumnType("int(11)")
                            .HasColumnName("work_group_id");
                        j.IndexerProperty<int>("TaskId")
                            .HasColumnType("int(11)")
                            .HasColumnName("task_id");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
