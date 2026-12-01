/*
  OBSOLETO / NO EJECUTAR.

  Este archivo preserva la trazabilidad del primer borrador COM-VTA-01, pero dejó
  de ser fuente de DDL. El SQL candidato se genera exclusivamente desde:

    Services/Tenant/ComercialSchemaContractFactory.cs
    Services/Tenant/ComercialV1MigrationPackage.cs

  mediante SchemaProvisionSqlGenerator y se valida por hashes de
  SchemaManifestProvider / SchemaMigrationHash. El scope Comercial no está
  registrado en runtime, gates, bootstrapper ni migration runner.

  No copiar DDL desde este archivo. No ejecutar este archivo.
*/
THROW 51189, 'COMERCIAL_V1_OBSOLETE_REVIEW_FILE_DO_NOT_EXECUTE', 1;
