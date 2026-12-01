namespace checklistWs.Tests.Services.Comercial;

[Flags]
public enum CheckAppErpCertificationRequirement
{
    None = 0,
    Identity = 1 << 0,
    InitialState = 1 << 1,
    Rollback = 1 << 2,
    ConcurrencyLock = 1 << 3,
    NegativeTenantRules = 1 << 4,
    NegativeBranchRules = 1 << 5,
    DuplicateRules = 1 << 6,
    NoPaymentFallback = 1 << 7,
    PostValidation = 1 << 8,
    Idempotency = 1 << 9,
    DriftRestore = 1 << 10,
    Cleanup = 1 << 11,
    BusinessFingerprint = 1 << 12,
    All = Identity | InitialState | Rollback | ConcurrencyLock |
          NegativeTenantRules | NegativeBranchRules | DuplicateRules |
          NoPaymentFallback | PostValidation | Idempotency |
          DriftRestore | Cleanup | BusinessFingerprint
}

[Flags]
public enum UmbrellaPreflightRequirement
{
    None = 0,
    Identity = 1 << 0,
    ComercialV2 = 1 << 1,
    ComercialManifest = 1 << 2,
    ComercialPhysicalInventory = 1 << 3,
    ComercialDriftZero = 1 << 4,
    ComercialTransitionGate = 1 << 5,
    AsistenciaV1 = 1 << 6,
    AsistenciaManifest = 1 << 7,
    AsistenciaGateCompatible = 1 << 8,
    AsistenciaPhysicalInventory = 1 << 9,
    AsistenciaDriftZero = 1 << 10,
    CotizacionesV2 = 1 << 11,
    CotizacionesManifest = 1 << 12,
    CotizacionesGateCompatible = 1 << 13,
    CotizacionesPhysicalInventory = 1 << 14,
    CotizacionesDriftZero = 1 << 15,
    BusinessFingerprint = 1 << 16,
    All = Identity | ComercialV2 | ComercialManifest |
          ComercialPhysicalInventory | ComercialDriftZero |
          ComercialTransitionGate | AsistenciaV1 | AsistenciaManifest |
          AsistenciaGateCompatible | AsistenciaPhysicalInventory |
          AsistenciaDriftZero | CotizacionesV2 | CotizacionesManifest |
          CotizacionesGateCompatible | CotizacionesPhysicalInventory |
          CotizacionesDriftZero |
          BusinessFingerprint
}

/// <summary>
/// Evidencia in-memory del mismo run. No se serializa ni puede obtenerse desde
/// variables de entorno; sólo la fábrica validada puede construirla.
/// </summary>
internal sealed class CheckAppErpCertificationEvidence
{
    private CheckAppErpCertificationEvidence(Guid runId, string fingerprint)
    {
        RunId = runId;
        BusinessFingerprint = fingerprint;
    }

    internal Guid RunId { get; }
    internal string BusinessFingerprint { get; }

    internal static CheckAppErpCertificationEvidence Create(
        Guid runId,
        CheckAppErpCertificationRequirement completed,
        string fingerprintBefore,
        string fingerprintAfter)
    {
        if (runId == Guid.Empty)
            throw new InvalidOperationException("CHECKAPPERP_RUN_ID_REQUIRED");
        if (completed != CheckAppErpCertificationRequirement.All)
            throw new InvalidOperationException("CHECKAPPERP_CERTIFICATION_INCOMPLETE");
        if (string.IsNullOrWhiteSpace(fingerprintBefore) ||
            !string.Equals(fingerprintBefore, fingerprintAfter, StringComparison.Ordinal))
            throw new InvalidOperationException("CHECKAPPERP_FINGERPRINT_MISMATCH");
        return new CheckAppErpCertificationEvidence(runId, fingerprintAfter);
    }
}

internal sealed class UmbrellaPreflightEvidence
{
    private UmbrellaPreflightEvidence(Guid runId, string fingerprint)
    {
        RunId = runId;
        BusinessFingerprint = fingerprint;
    }

    internal Guid RunId { get; }
    internal string BusinessFingerprint { get; }

    internal static UmbrellaPreflightEvidence Create(
        Guid runId,
        CheckAppErpCertificationEvidence lab,
        UmbrellaPreflightRequirement completed,
        string fingerprint)
    {
        if (lab.RunId != runId)
            throw new InvalidOperationException("CHECKAPPERP_EVIDENCE_FROM_DIFFERENT_RUN");
        if (completed != UmbrellaPreflightRequirement.All)
            throw new InvalidOperationException("UMBRELLA_PREFLIGHT_INCOMPLETE");
        if (string.IsNullOrWhiteSpace(fingerprint))
            throw new InvalidOperationException("UMBRELLA_FINGERPRINT_REQUIRED");
        return new UmbrellaPreflightEvidence(runId, fingerprint);
    }
}

internal sealed class ComercialV3CertificationSequence
{
    private readonly Func<Guid, CancellationToken, Task<CheckAppErpCertificationEvidence>> _certifyLab;
    private readonly Func<Guid, CheckAppErpCertificationEvidence, CancellationToken, Task<UmbrellaPreflightEvidence>> _preflightUmbrella;
    private readonly Func<Guid, CheckAppErpCertificationEvidence, UmbrellaPreflightEvidence, CancellationToken, Task> _migrateUmbrella;

    internal ComercialV3CertificationSequence(
        Func<Guid, CancellationToken, Task<CheckAppErpCertificationEvidence>> certifyLab,
        Func<Guid, CheckAppErpCertificationEvidence, CancellationToken, Task<UmbrellaPreflightEvidence>> preflightUmbrella,
        Func<Guid, CheckAppErpCertificationEvidence, UmbrellaPreflightEvidence, CancellationToken, Task> migrateUmbrella)
    {
        _certifyLab = certifyLab;
        _preflightUmbrella = preflightUmbrella;
        _migrateUmbrella = migrateUmbrella;
    }

    internal async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        Guid runId = Guid.NewGuid();
        CheckAppErpCertificationEvidence lab = await _certifyLab(runId, cancellationToken)
            ?? throw new InvalidOperationException("CHECKAPPERP_CERTIFICATION_MISSING");
        if (lab.RunId != runId)
            throw new InvalidOperationException("CHECKAPPERP_EVIDENCE_FROM_DIFFERENT_RUN");

        UmbrellaPreflightEvidence preflight = await _preflightUmbrella(runId, lab, cancellationToken)
            ?? throw new InvalidOperationException("UMBRELLA_PREFLIGHT_MISSING");
        if (preflight.RunId != runId)
            throw new InvalidOperationException("UMBRELLA_PREFLIGHT_FROM_DIFFERENT_RUN");

        await _migrateUmbrella(runId, lab, preflight, cancellationToken);
    }
}
