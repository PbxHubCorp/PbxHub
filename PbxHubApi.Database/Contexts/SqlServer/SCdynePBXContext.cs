using Microsoft.EntityFrameworkCore;
using PbxHubApi.Database.PbxModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PbxHubApi.Database.Contexts.SqlServer
{
    public partial class SCdynePBXContext : DbContext
    {
        public SCdynePBXContext()
        {
        }

        public SCdynePBXContext(DbContextOptions<SCdynePBXContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Abuse> Abuses { get; set; }
        public virtual DbSet<Application> Applications { get; set; }
        public virtual DbSet<AreaCodeDistance> AreaCodeDistances { get; set; }
        public virtual DbSet<AuthLevel> AuthLevels { get; set; }
        public virtual DbSet<CallRecord> CallRecords { get; set; }
        public virtual DbSet<CampaignType> CampaignTypes { get; set; }
        public virtual DbSet<CampaignTypeDialPlan> CampaignTypeDialPlans { get; set; }
        public virtual DbSet<CdrDetail> CdrDetails { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Conference> Conferences { get; set; }
        public virtual DbSet<Conversation> Conversations { get; set; }
        public virtual DbSet<CurrentChannel> CurrentChannels { get; set; }
        public virtual DbSet<DialPlan> DialPlans { get; set; }
        public virtual DbSet<DialPlanMember> DialPlanMembers { get; set; }
        public virtual DbSet<DialPlanTemplate> DialPlanTemplates { get; set; }
        public virtual DbSet<DpType> DpTypes { get; set; }
        public virtual DbSet<FollowMe> FollowMes { get; set; }
        public virtual DbSet<Log> Logs { get; set; }
        public virtual DbSet<LogLevel> LogLevels { get; set; }
        public virtual DbSet<LoginUser> LoginUsers { get; set; }
        public virtual DbSet<Message> Messages { get; set; }
        public virtual DbSet<Message1> Messages1 { get; set; }
        public virtual DbSet<MonitorStorageLocation> MonitorStorageLocations { get; set; }
        public virtual DbSet<NumberPool> NumberPools { get; set; }
        public virtual DbSet<NumberPoolName> NumberPoolNames { get; set; }
        public virtual DbSet<NumberPoolType> NumberPoolTypes { get; set; }
        public virtual DbSet<OutboundDialPlan> OutboundDialPlans { get; set; }
        public virtual DbSet<OutboundDialPlanVariable> OutboundDialPlanVariables { get; set; }
        public virtual DbSet<PbxSetting> PbxSettings { get; set; }
        public virtual DbSet<PbxStaticPeer> PbxStaticPeers { get; set; }
        public virtual DbSet<PbxTimeZone> PbxTimeZones { get; set; }
        public virtual DbSet<Pbxqueue> Pbxqueues { get; set; }
        public virtual DbSet<PbxqueueMember> PbxqueueMembers { get; set; }
        public virtual DbSet<PbxqueueSupervisor> PbxqueueSupervisors { get; set; }
        public virtual DbSet<PhoneNumber> PhoneNumbers { get; set; }
        public virtual DbSet<PhoneNumber1> PhoneNumbers1 { get; set; }
        public virtual DbSet<PhoneNumberDial> PhoneNumberDials { get; set; }
        public virtual DbSet<PhoneNumberDialHistory> PhoneNumberDialHistories { get; set; }
        public virtual DbSet<PhoneUser> PhoneUsers { get; set; }
        public virtual DbSet<PhoneUserHold> PhoneUserHolds { get; set; }
        public virtual DbSet<QueueType> QueueTypes { get; set; }
        public virtual DbSet<RateDeck> RateDecks { get; set; }
        public virtual DbSet<RateDeckPrefix> RateDeckPrefixes { get; set; }
        public virtual DbSet<RtcpsenderReport> RtcpsenderReports { get; set; }
        public virtual DbSet<SilverPhoneLog> SilverPhoneLogs { get; set; }
        public virtual DbSet<SilverPhoneLogType> SilverPhoneLogTypes { get; set; }
        public virtual DbSet<Tsgdidlist> Tsgdidlists { get; set; }
        public virtual DbSet<UserLicenseType> UserLicenseTypes { get; set; }
        public virtual DbSet<UserState> UserStates { get; set; }
        public virtual DbSet<UserStateType> UserStateTypes { get; set; }
        public virtual DbSet<UserVariable> UserVariables { get; set; }
        public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
        public virtual DbSet<Report> Reports { get; set; }
        public virtual DbSet<Filter> Filters { get; set; }
        public virtual DbSet<CallStateFilter> CallStateFilters { get; set; }

        public virtual DbSet<UserStateFilter> UserStateFilters { get; set; }

        public virtual DbSet<SqlTime> SqlTimes { get; set; }
        public virtual DbSet<ReportProcessing> ReportProcessing { get; set; }
        public virtual DbSet<ReportFile> ReportFiles { get; set; }

        public virtual DbSet<ReportEmailRecipient> ReportEmailRecipients { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {                
                optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=CdynePBX;User ID=pbxuser; Password=Fj239GF^2");
                //optionsBuilder.UseSqlServer("Data Source=DESKTOP-MQ7Q7CF\\SQLEXPRESS;Initial Catalog=CdynePBX;User ID=bohan;Password=dev1121");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Abuse>(entity =>
            {
                entity.Property(e => e.ClientId).HasDefaultValueSql("((1))");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.Inbound).HasDefaultValueSql("((1))");

                entity.Property(e => e.Outbound).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<Application>(entity =>
            {
                entity.Property(e => e.ApplicationName).IsUnicode(false);
            });

            modelBuilder.Entity<AuthLevel>(entity =>
            {
                entity.HasKey(e => e.AuthLevel1)
                    .HasName("PK_webservice.AuthLevel");

                entity.Property(e => e.Description).IsUnicode(false);
            });

            modelBuilder.Entity<CallRecord>(entity =>
            {
                entity.HasKey(e => e.CdrId)
                    .HasName("PK_CDR");

                entity.Property(e => e.CallStart).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.CallerId).IsUnicode(false);

                entity.Property(e => e.CallerIdname).IsUnicode(false);

                entity.Property(e => e.ChannelClosed).HasDefaultValueSql("((0))");

                entity.Property(e => e.ExternalIncoming).HasDefaultValueSql("((0))");

                entity.Property(e => e.LineId).IsUnicode(false);

                entity.Property(e => e.MonitorStorageLocationId).HasDefaultValueSql("((1))");

                entity.Property(e => e.PbxIp).HasDefaultValueSql("((69083716))");

                entity.Property(e => e.ToDial).IsUnicode(false);
            });

            modelBuilder.Entity<CampaignType>(entity =>
            {
                entity.Property(e => e.Name).IsUnicode(false);
            });
            
            modelBuilder.Entity<CampaignTypeDialPlan>(entity =>
            {
                entity.Property(e => e.IsPostback).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<CdrDetail>(entity =>
            {
                entity.Property(e => e.ChannelState).IsUnicode(false);

                entity.Property(e => e.MiscInfo).IsUnicode(false);
            });

            modelBuilder.Entity<Client>(entity =>
            {
                entity.Property(e => e.AdministratorEmail).IsUnicode(false);

                entity.Property(e => e.AdvancedUsers).HasDefaultValueSql("((3))");

                entity.Property(e => e.AgentStatusPostback).IsUnicode(false);

                entity.Property(e => e.BasicLevelUsers).HasDefaultValueSql("((3))");

                entity.Property(e => e.CallRecording).HasDefaultValueSql("((1))");

                entity.Property(e => e.CallRecordingHistory).HasDefaultValueSql("((30))");

                entity.Property(e => e.CallReportingHistory).HasDefaultValueSql("((30))");

                entity.Property(e => e.CallStatusPostback).IsUnicode(false);

                entity.Property(e => e.CallerId).IsUnicode(false);

                entity.Property(e => e.CallerIdname).IsUnicode(false);

                entity.Property(e => e.ClientName).IsUnicode(false);

                entity.Property(e => e.DedicatedPbx).IsUnicode(false);

                entity.Property(e => e.DialerHandled).HasDefaultValueSql("((1))");

                entity.Property(e => e.DialerUrl).IsUnicode(false);

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.KeyEnabled).HasDefaultValueSql("((1))");

                entity.Property(e => e.LastDialerServerName).IsUnicode(false);

                entity.Property(e => e.LicenseKey).HasDefaultValueSql("(newid())");

                entity.Property(e => e.MaxDialerCpr)
                    .HasDefaultValueSql("((100))")
                    .HasComment("Max Dialer Calls Per Request");

                entity.Property(e => e.MidLevelUsers).HasDefaultValueSql("((3))");

                entity.Property(e => e.NextDialerQuery).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.RateDeckId).HasDefaultValueSql("((1))");

                entity.Property(e => e.Reporting).HasDefaultValueSql("((1))");

                entity.Property(e => e.Sms).HasDefaultValueSql("((1))");

                entity.Property(e => e.TimeBetweenEachDialerQueryInSeconds).HasDefaultValueSql("((60))");

                entity.Property(e => e.Tts).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<Conference>(entity =>
            {
                entity.Property(e => e.ConferenceId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.Property(e => e.Active).HasDefaultValueSql("((1))");

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.FromNumber).IsUnicode(false);

                entity.Property(e => e.ToNumber).IsUnicode(false);
            });

            modelBuilder.Entity<CurrentChannel>(entity =>
            {
                entity.Property(e => e.ChannelId).ValueGeneratedNever();

                entity.Property(e => e.Closed).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<DialPlan>(entity =>
            {
                entity.Property(e => e.DialPlanKey).HasDefaultValueSql("(newid())");

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.PlanName).IsUnicode(false);
            });

            modelBuilder.Entity<DialPlanMember>(entity =>
            {
                entity.HasKey(e => e.PlanMemberId)
                    .IsClustered(false);

                entity.HasIndex(e => new { e.DialPlanId, e.DialPlanExtension, e.ExtensionLineNum }, "ClusteredIndex-20120328-153942")
                    .IsUnique()
                    .IsClustered();

                entity.Property(e => e.DialPlanExtension).IsUnicode(false);

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.Note).IsUnicode(false);

                entity.Property(e => e.SpecialArgs).IsUnicode(false);
            });

            modelBuilder.Entity<DialPlanTemplate>(entity =>
            {
                entity.Property(e => e.DialPlanTemplateId).ValueGeneratedOnAdd();

                entity.Property(e => e.TemplatePlanName).IsUnicode(false);
            });

            modelBuilder.Entity<DpType>(entity =>
            {
                entity.HasKey(e => e.TypeId)
                    .HasName("PK_Type");

                entity.Property(e => e.Description).IsUnicode(false);
            });

            modelBuilder.Entity<FollowMe>(entity =>
            {
                entity.Property(e => e.DialString).IsUnicode(false);
            });

            modelBuilder.Entity<Log>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.LogText).IsUnicode(false);
            });

            modelBuilder.Entity<LogLevel>(entity =>
            {
                entity.Property(e => e.LogLevelId).ValueGeneratedOnAdd();

                entity.Property(e => e.LogLevelName).IsUnicode(false);
            });

            modelBuilder.Entity<LoginUser>(entity =>
            {
                entity.HasKey(e => e.Id)
                    .HasName("PK_id")
                    .IsClustered(false);

                entity.Property(e => e.Email).IsUnicode(false);

                entity.Property(e => e.Hash).IsFixedLength(true);

                entity.Property(e => e.Salt).IsFixedLength(true);
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<Message1>(entity =>
            {
                entity.Property(e => e.Body).IsUnicode(false);

                entity.Property(e => e.ContentType).IsUnicode(false);

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.FromNumber).IsUnicode(false);

                entity.Property(e => e.ToNumber).IsUnicode(false);
            });

            modelBuilder.Entity<MonitorStorageLocation>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.LastFileDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.LocationId).HasDefaultValueSql("((1))");

                entity.Property(e => e.MonitorStorageLocationName).IsUnicode(false);

                entity.Property(e => e.Unclocation).IsUnicode(false);
            });

            modelBuilder.Entity<NumberPool>(entity =>
            {
                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<NumberPoolName>(entity =>
            {
                entity.Property(e => e.ClientId).HasDefaultValueSql("((1))");

                entity.Property(e => e.DefaultNumberPoolTypeId).HasDefaultValueSql("((1))");

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.NumberPoolName1).IsUnicode(false);
            });

            modelBuilder.Entity<NumberPoolType>(entity =>
            {
                entity.Property(e => e.NumberPoolTypeId).ValueGeneratedOnAdd();

                entity.Property(e => e.NumberPoolTypeName).IsUnicode(false);
            });

            modelBuilder.Entity<OutboundDialPlan>(entity =>
            {
                entity.Property(e => e.AttemptsPerNumber).HasDefaultValueSql("((1))");

                entity.Property(e => e.CallerIdname).IsUnicode(false);

                entity.Property(e => e.Complete).HasDefaultValueSql("((1))");

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.NextAttemptInSeconds).HasDefaultValueSql("((60))");

                entity.Property(e => e.ReferenceId).IsUnicode(false);

                entity.Property(e => e.RingTime).HasDefaultValueSql("((41))");

                entity.Property(e => e.StartDialDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.Archived).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<OutboundDialPlanVariable>(entity =>
            {
                entity.Property(e => e.Name).IsUnicode(false);

                entity.Property(e => e.Value).IsUnicode(false);
            });

            modelBuilder.Entity<PbxSetting>(entity =>
            {
                entity.HasKey(e => e.PbxIp)
                    .HasName("PK_PBX_Settings_1");

                entity.Property(e => e.PbxIp).ValueGeneratedNever();

                entity.Property(e => e.Cdrserver)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('CCIAD1SQ1')");

                entity.Property(e => e.LogServer).IsUnicode(false);

                entity.Property(e => e.MaxDialerSessions).HasDefaultValueSql("((100))");

                entity.Property(e => e.MaxSessions).HasDefaultValueSql("((200))");

                entity.Property(e => e.PbxmachineName).IsUnicode(false);

                entity.Property(e => e.PreferredStaticPeer).HasDefaultValueSql("('73910D11-F1E5-4C5A-A916-412ACB635E3E')");
            });

            modelBuilder.Entity<PbxStaticPeer>(entity =>
            {
                entity.Property(e => e.Address).IsUnicode(false);

                entity.Property(e => e.BindServer).IsUnicode(false);

                entity.Property(e => e.DefaultDialPlan).HasDefaultValueSql("('E14E3EA6-5107-4C95-B594-A24C471D21C1')");

                entity.Property(e => e.Providerprefix).IsUnicode(false);

                entity.Property(e => e.RateDeckId).HasDefaultValueSql("((1))");

                entity.Property(e => e.RingTime).HasDefaultValueSql("((90))");

                entity.Property(e => e.StaticPeerKey).HasDefaultValueSql("(newid())");

                entity.Property(e => e.StaticPeerName).IsUnicode(false);
            });

            modelBuilder.Entity<PbxTimeZone>(entity =>
            {
                entity.Property(e => e.StandardName).IsUnicode(false);

                entity.Property(e => e.TimeZoneId).IsUnicode(false);
            });

            modelBuilder.Entity<Pbxqueue>(entity =>
            {
                entity.HasKey(e => e.QueueId)
                    .HasName("PK_Queue");

                entity.Property(e => e.AllowCallWaiting).HasDefaultValueSql("((1))");

                entity.Property(e => e.AppendCallerIdnameWith).IsUnicode(false);

                entity.Property(e => e.MaxQueueWait).HasDefaultValueSql("((360))");

                entity.Property(e => e.QueueKey).HasDefaultValueSql("(newid())");

                entity.Property(e => e.QueueName).IsUnicode(false);

                entity.Property(e => e.QueueTypeId).HasDefaultValueSql("((1))");

                entity.Property(e => e.WrapLength).HasDefaultValueSql("((10))");
            });

            modelBuilder.Entity<PbxqueueMember>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.MaxCallsPerDay).HasDefaultValueSql("((1000))");

                entity.Property(e => e.Priority).HasDefaultValueSql("((100))");

                entity.HasOne(d => d.Queue)
                    .WithMany(p => p.PbxqueueMembers)
                    .HasForeignKey(d => d.QueueId)
                    .HasConstraintName("FK_PBXQueueMember_PBXQueue");
            });

            modelBuilder.Entity<PbxqueueSupervisor>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<PhoneNumber>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<PhoneNumber1>(entity =>
            {
                entity.Property(e => e.AttemptsRemaining).HasDefaultValueSql("((1))");

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.MiscInfo).IsUnicode(false);

                entity.Property(e => e.NextDialAttempt).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<PhoneNumberDial>(entity =>
            {
                entity.Property(e => e.DialDateTime).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<PhoneNumberDialHistory>(entity =>
            {
                entity.Property(e => e.PhoneNumberDialId).ValueGeneratedNever();

                entity.Property(e => e.ArchivedDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.DialDateTime).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<PhoneUser>(entity =>
            {
                entity.HasKey(e => e.UserId)
                    .HasName("PK_Phone");

                entity.Property(e => e.CallerId).IsUnicode(false);

                entity.Property(e => e.CallerIdname).IsUnicode(false);

                entity.Property(e => e.DefaultDialPlan).HasDefaultValueSql("('8DFEBFB1-322C-46AA-A952-687551C99CDC')");

                entity.Property(e => e.DndAllowed).HasDefaultValueSql("((1))");

                entity.Property(e => e.Email).IsUnicode(false);

                entity.Property(e => e.Enabled).HasDefaultValueSql("((1))");

                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.FirstName).IsUnicode(false);

                entity.Property(e => e.FollowMeDelay).HasDefaultValueSql("((5))");

                entity.Property(e => e.FollowMeDialPlan).HasDefaultValueSql("('499500AC-BD20-482C-8003-34B9E096FAE1')");

                entity.Property(e => e.LastName).IsUnicode(false);

                entity.Property(e => e.MonitorCalls).HasDefaultValueSql("((1))");

                entity.Property(e => e.RingTime).HasDefaultValueSql("((35))");

                entity.Property(e => e.SipPassword)
                    .IsUnicode(false)
                    .HasDefaultValueSql("(left(newid(),(5)))");

                entity.Property(e => e.Supervisor).HasDefaultValueSql("((0))");

                entity.Property(e => e.UserKey).HasDefaultValueSql("(newid())");

                entity.Property(e => e.VoicemailDialPlan).HasDefaultValueSql("('82199EE6-2388-483A-9517-D9512E60EF19')");

                entity.Property(e => e.CallForwardDialPlan).HasDefaultValueSql("('5552B95E-3C10-42E5-BC1E-19CE53B54769')");

                entity.Property(e => e.CallForwardEnabled).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<PhoneUserHold>(entity =>
            {
                entity.Property(e => e.HoldExpire).HasPrecision(2);
            });

            modelBuilder.Entity<QueueType>(entity =>
            {
                entity.Property(e => e.QueueTypeId).ValueGeneratedOnAdd();

                entity.Property(e => e.QueueTypeName).IsUnicode(false);
            });

            modelBuilder.Entity<RateDeck>(entity =>
            {
                entity.Property(e => e.RateDeckId).ValueGeneratedOnAdd();

                entity.Property(e => e.RateDeckName).IsUnicode(false);
            });

            modelBuilder.Entity<RateDeckPrefix>(entity =>
            {
                entity.Property(e => e.InterstateRate).HasDefaultValueSql("((0.05))");

                entity.Property(e => e.IntrastateRate).HasDefaultValueSql("((0.05))");

                entity.Property(e => e.RateDeckPrefix1).IsUnicode(false);
            });

            modelBuilder.Entity<RtcpsenderReport>(entity =>
            {
                entity.HasIndex(e => new { e.CdrId, e.ClientTime }, "idxRTCP")
                    .IsUnique()
                    .IsClustered();
            });

            modelBuilder.Entity<SilverPhoneLog>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.Message).IsUnicode(false);
            });

            modelBuilder.Entity<SilverPhoneLogType>(entity =>
            {
                entity.Property(e => e.SilverPhoneLogTypeId).ValueGeneratedOnAdd();

                entity.Property(e => e.LogTypeName).IsUnicode(false);
            });

            modelBuilder.Entity<UserLicenseType>(entity =>
            {
                entity.HasKey(e => e.LicenseTypeId)
                    .HasName("PK_LicenseTypeID");

                entity.Property(e => e.Description).IsUnicode(false);
            });

            modelBuilder.Entity<UserState>(entity =>
            {
                entity.Property(e => e.UserId).ValueGeneratedNever();

                entity.Property(e => e.SysEndTime).HasDefaultValueSql("(CONVERT([datetime2](7),'9999-12-31 23:59:59.9999999'))");

                entity.Property(e => e.SysStartTime).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<UserStateType>(entity =>
            {
                entity.HasKey(e => e.StateTypeId)
                    .HasName("PK_StateType");

                entity.Property(e => e.StateTypeId).ValueGeneratedOnAdd();

                entity.Property(e => e.StateTypeName).IsUnicode(false);
            });

            modelBuilder.Entity<UserVariable>(entity =>
            {
                entity.Property(e => e.EntryDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.VariableName).IsUnicode(false);

                entity.Property(e => e.VariableValue).IsUnicode(false);
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.Property(e => e.AddedDate).HasDefaultValueSql("(getutcdate())");

                entity.Property(e => e.ExpiryDate).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<Report>(entity =>
            {
                entity.Property(e => e.Name).IsUnicode(false);

                entity.Property(e => e.Time).HasDefaultValueSql("(getutcdate())");
                entity.Property(e => e.ReportGuid).IsRequired(true);
            });

            modelBuilder.Entity<Filter>(entity =>
            {
                entity.Property(e => e.Name).IsUnicode(false);
            });

            modelBuilder.Entity<CallStateFilter>(entity =>
            {
                entity.Property(e => e.Users).IsUnicode(false);

                entity.Property(e => e.Queues).IsUnicode(false);

                entity.Property(e => e.CallFlows).IsUnicode(false);

                entity.Property(e => e.Numbers).IsUnicode(false);

                entity.Property(e => e.CallerIds).IsUnicode(false);

                entity.Property(e => e.Fields).IsUnicode(false);

                entity.Property(e => e.SegmentFields).IsUnicode(false);
            });

            modelBuilder.Entity<UserStateFilter>(entity =>
            {
                entity.Property(e => e.FilterMode).IsUnicode(false);

                entity.Property(e => e.States).IsUnicode(false);

                entity.Property(e => e.CallCounts).IsUnicode(false);

                entity.Property(e => e.MissedCallCounts).IsUnicode(false);

                entity.Property(e => e.AnsweredCallCounts).IsUnicode(false);

                entity.Property(e => e.Queues).IsUnicode(false);

                entity.Property(e => e.Users).IsUnicode(false);

                entity.Property(e => e.NumberRoutes).IsUnicode(false);

                entity.Property(e => e.InboundCallerId).IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SCdynePBXContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
