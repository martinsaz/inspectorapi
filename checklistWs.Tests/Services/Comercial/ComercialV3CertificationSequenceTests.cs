using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialV3CertificationSequenceTests
{
    [Fact]
    public async Task MissingLabConfiguration_FailsClosedForExplicitCertification()
    {
        InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => ComercialV3SqlIntegrationTests.ExecuteExplicitCertificationAsync(null, CancellationToken.None));
        Assert.Equal("CHECKAPPERP_CONNECTION_REQUIRED", error.Message);
    }

    [Fact]
    public async Task CheckAppErpOnlyEntryPoint_MissingConfigurationFailsBeforeDatabaseAccess()
    {
        InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => ComercialV3SqlIntegrationTests.ExecuteCheckAppErpOnlyAsync(null, CancellationToken.None));
        Assert.Equal("CHECKAPPERP_CONNECTION_REQUIRED", error.Message);
    }

    [Fact]
    public void CheckAppErpOnlyEntryPoint_HasNoUmbrellaDependency()
    {
        string source = File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "Services", "Comercial", "ComercialV3SqlIntegrationTests.cs"));
        int start = source.IndexOf("internal static async Task<CheckAppErpCertificationEvidence> ExecuteCheckAppErpOnlyAsync", StringComparison.Ordinal);
        int end = source.IndexOf("internal static async Task ExecuteExplicitCertificationAsync", start, StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start);
        string entryPoint = source[start..end];
        Assert.DoesNotContain("Umbrella", entryPoint, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ReadUmbrellaConnectionAsync", entryPoint, StringComparison.Ordinal);
    }

    [Fact]
    public void UmbrellaFinalEntryPoints_DoNotContactLabOrBootstrap()
    {
        string source = File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "Services", "Comercial", "ComercialV3SqlIntegrationTests.cs"));
        int start = source.IndexOf("internal static async Task<UmbrellaFinalEvidence> ExecuteUmbrellaPreflightOnlyAsync", StringComparison.Ordinal);
        int end = source.IndexOf("private static async Task<CheckAppErpCertificationEvidence> CertifyCheckAppErpAsync", start, StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start);
        string entryPoints = source[start..end];
        Assert.DoesNotContain("CHECKAPPERP", entryPoints, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("LabVariable", entryPoints, StringComparison.Ordinal);
        Assert.DoesNotContain("ProvisionScopeAsync", entryPoints, StringComparison.Ordinal);
        Assert.Contains("ExecuteUmbrellaPreflightOnlyAsync(cancellationToken)", entryPoints, StringComparison.Ordinal);
        Assert.Contains("Runner.MigrateToLatestAsync", entryPoints, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(LabRequirements))]
    public async Task AnyMissingLabRequirement_PreventsOpeningUmbrella(CheckAppErpCertificationRequirement missing)
    {
        int umbrellaOpens = 0;
        ComercialV3CertificationSequence sequence = new(
            (runId, _) => Task.FromResult(CheckAppErpCertificationEvidence.Create(
                runId,
                CheckAppErpCertificationRequirement.All & ~missing,
                "same",
                "same")),
            (_, _, _) =>
            {
                umbrellaOpens++;
                throw new InvalidOperationException("SHOULD_NOT_OPEN_UMBRELLA");
            },
            (_, _, _, _) => Task.CompletedTask);

        await Assert.ThrowsAsync<InvalidOperationException>(() => sequence.ExecuteAsync());
        Assert.Equal(0, umbrellaOpens);
    }

    [Theory]
    [MemberData(nameof(UmbrellaRequirements))]
    public async Task AnyMissingUmbrellaPreflightRequirement_PreventsMigration(UmbrellaPreflightRequirement missing)
    {
        int migrations = 0;
        ComercialV3CertificationSequence sequence = new(
            (runId, _) => Task.FromResult(CompleteLab(runId)),
            (runId, lab, _) => Task.FromResult(UmbrellaPreflightEvidence.Create(
                runId,
                lab,
                UmbrellaPreflightRequirement.All & ~missing,
                "fingerprint")),
            (_, _, _, _) =>
            {
                migrations++;
                return Task.CompletedTask;
            });

        await Assert.ThrowsAsync<InvalidOperationException>(() => sequence.ExecuteAsync());
        Assert.Equal(0, migrations);
    }

    [Fact]
    public async Task EvidenceFromAnotherRun_PreventsUmbrellaPreflight()
    {
        int umbrellaOpens = 0;
        CheckAppErpCertificationEvidence foreign = CompleteLab(Guid.NewGuid());
        ComercialV3CertificationSequence sequence = new(
            (_, _) => Task.FromResult(foreign),
            (_, _, _) =>
            {
                umbrellaOpens++;
                throw new InvalidOperationException("SHOULD_NOT_OPEN_UMBRELLA");
            },
            (_, _, _, _) => Task.CompletedTask);

        InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(() => sequence.ExecuteAsync());
        Assert.Equal("CHECKAPPERP_EVIDENCE_FROM_DIFFERENT_RUN", error.Message);
        Assert.Equal(0, umbrellaOpens);
    }

    [Fact]
    public async Task CompleteSameRunEvidence_AllowsUmbrellaOnlyAfterPreflight()
    {
        List<string> order = new();
        ComercialV3CertificationSequence sequence = new(
            (runId, _) =>
            {
                order.Add("CHECKAPPERP");
                return Task.FromResult(CompleteLab(runId));
            },
            (runId, lab, _) =>
            {
                order.Add("UMBRELLA_PREFLIGHT");
                return Task.FromResult(UmbrellaPreflightEvidence.Create(
                    runId, lab, UmbrellaPreflightRequirement.All, "fingerprint"));
            },
            (_, _, _, _) =>
            {
                order.Add("UMBRELLA_MIGRATION");
                return Task.CompletedTask;
            });

        await sequence.ExecuteAsync();
        Assert.Equal(new[] { "CHECKAPPERP", "UMBRELLA_PREFLIGHT", "UMBRELLA_MIGRATION" }, order);
    }

    public static IEnumerable<object[]> LabRequirements() => Enum
        .GetValues<CheckAppErpCertificationRequirement>()
        .Where(value => value is not CheckAppErpCertificationRequirement.None and not CheckAppErpCertificationRequirement.All)
        .Select(value => new object[] { value });

    public static IEnumerable<object[]> UmbrellaRequirements() => Enum
        .GetValues<UmbrellaPreflightRequirement>()
        .Where(value => value is not UmbrellaPreflightRequirement.None and not UmbrellaPreflightRequirement.All)
        .Select(value => new object[] { value });

    private static CheckAppErpCertificationEvidence CompleteLab(Guid runId) =>
        CheckAppErpCertificationEvidence.Create(
            runId,
            CheckAppErpCertificationRequirement.All,
            "fingerprint",
            "fingerprint");
}
