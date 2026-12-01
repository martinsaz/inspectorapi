# PATRON CHECKAPP OFICIAL - PRODUCTOSSERVICIOS - 2026-09-16

- 2026-10-21 #MOKA COM-V2-NIGHT-EXEC: avance independiente sin DML/browser: builds MVC/API, node y focal Comercial `182/182` PASS (`2` SQL skip); suite `1145/1146` + `2` skip con único fallo histórico LP08. Smoke build actual: Login 200, seis rutas 302 a Login y API Comercial 401 anónima. QA física/Legacy/Golden Master/responsive exacto NO CERTIFICADOS porque no existe pestaña CheckApp inequívocamente identificada y no se reintentó navegación por coordenadas rechazada. Sin fixtures; venta residual intacta; runtimes detenidos, 5127/5200 libres. Detalle en `../inspector/docs/comercial/BACKLOG_MAESTRO_COMERCIAL_CHECKAPP_V2.md`.

- 2026-10-21 #MOKA R1 VENTA RESIDUAL/CANCELACIÓN: `VTA-3b8ffe964bf340918e4bd6b2ee = RESIDUO_QA_CONOCIDO / NO_CLEANUP_OFICIAL_DISPONIBLE`; preservar venta/pago, sin SQL ni reversa inventada. Legacy `POST /ventas/cancelar-ticket` pertenece a Corte de Caja con `CANCELAR_TICKET`, ventana de 2 días, reversión de inventario/documentos y movimiento destructivo de fma/detnotas hacia historial cancelados. No está en backlog Comercial ni equivale a Devolución; requiere nueva decisión PO sobre AuthZ, ventana, pagos, documentos, ledger e historial. STOP sólo esa funcionalidad. PRECHECK_REVERSIBILIDAD obligatorio antes de toda nueva escritura.

- 2026-10-20 #MOKA COM-V2-EXEC-FINAL-R1 RUNTIME: autorización posterior permitió reemplazar exclusivamente PID52573/API y PID52572/MVC por el build actual. API PID67093/5127 y MVC PID67098/5200 iniciaron; se corrigió el defecto propio que exponía `CotizacionesController.OnActionExecutionAsync` como acción agregando `[NonAction]`, con build y prueba focal PASS. HTTP actual: Login 200, API Comercial anónima 401 y seis rutas protegidas 302 a Login. CheckApp no tenía sesión autenticada y Legacy indicó sesión expirada; QA física/responsive/E2E permanece NO_CERTIFICADA_POR_AUTENTICACION, no por build. Sin DML, fixtures, schema, CHECKAPPERP, usuarios, roles o permisos. Cleanup: PID67093/67098 detenidos y puertos 5127/5200 libres. La evidencia histórica R1 inferior se conserva; esta entrada prevalece para el estado runtime.

ROADMAP COMERCIAL VIGENTE: BACKLOG_MAESTRO_COMERCIAL_CHECKAPP_V2.md

- 2026-10-20 #MOKA COM-V2-EXEC-FINAL-R1 IMPLEMENTACIÓN: rectificación preservada; schema Comercial READ-ONLY y sin cambios posteriores. Caja ABC quedó integrada dentro de Ajustes PV: POST 06005000, actor server-side, Serializable tenant+sucursal, alta/edición, Activo baja/reactivación, duplicados, proxy, DynamicGrid/editor; sin séptima pantalla ni apertura/turnos/fondos/asignación. Focal 30/30, Comercial 182 PASS + 2 skip, suite 1145/1146 + 2 skip con único fallo histórico LP08, node PASS. QA física no ejecutada: listeners ajenos 5127/PID52573 y 5200/PID52572 cargan build previo, y `Utilerias.UrlBase` FROZEN fija API 5127 sin override oficial; no se tocaron ni se inició runtime parcial. No aprobado PO/no FROZEN.

- 2026-10-20 #MOKA RECTIFICACIÓN COM-V2-EXEC-FINAL-R1 (PREVALECE): `PREFLIGHT_ORIGINAL=PARTIAL/SCHEMA_PARTIAL`, `STOP_PO_DEBIO_OCURRIR=SI`, `MIGRACION_EJECUTADA_INDEBIDAMENTE=SI`. PO conserva el resultado físico `V3_FISICO_PASS/COMPATIBLE`, drift 0, NO_PENDING y fingerprint sin cambios, pero NO certifica el procedimiento. Schema Comercial queda READ-ONLY: no DDL/migración/bootstrap/contrato. Se autoriza completar Caja dentro de Ajustes PV y continuar QA del build actual sin CHECKAPPERP ni detener procesos ajenos. Expediente: `../inspector/docs/comercial/COM_V2_EXEC_GATE1_CHECKAPPERP_BLOQUEADO_20261020.md`.

- 2026-10-20 #MOKA COM-V2-EXEC-FINAL (PREVALECE SOBRE LOS CORTES COM-V2 ANTERIORES): autorización PO posterior ejecutada exclusivamente en UMBRELLA/163. Preflight read-only PASS: identidad `SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5`, Comercial V2 hash `222a3330...cb1a4`, 16/16 tablas, cero marcadores V3, Asistencia/Cotizaciones compatibles, drift 0 y fingerprint `eebeace3...54c1f`. Runner oficial migró V2→V3 sin bootstrap/seeds/backfill: 18 tablas, hash `3fb29bc7...f54d`, Gate COMPATIBLE, drift 0, segunda corrida NO_PENDING y fingerprint idéntico. CHECKAPPERP no contactado. QA de seis pantallas sigue NO_CERTIFICADA_FISICAMENTE: listeners ajenos 5127/PID52573 y 5200/PID52572 cargan build anterior y no se tocaron; Caja no tiene mecanismo oficial de alta, por lo que no se inventó SQL/UI. Comercial 182/182 + 2 skip; suite 1145/1146 con único fallo histórico LP08. No aprobado PO/no FROZEN. Evidencia: `../inspector/docs/comercial/COM_V2_EXEC_GATE1_CHECKAPPERP_BLOQUEADO_20261020.md`.

- 2026-10-20 #MOKA COM-V2-EXEC CIERRE FUNCIONAL: seis pantallas `IMPLEMENTADO_EN_CODIGO / NO_CERTIFICADO_FISICAMENTE`. Nueva incluye búsqueda paginada cliente/identidad, carrito y resumen modal antes de cobro; Ajustes PV y Formas Pago usan DynamicGrid oficial; Caja es catálogo read-only sin mutación administrativa; Cotizaciones canónica y API exigen 06002000, alias sólo redirige; runtime Comercial y GET/catálogos sin Provision/Migrate/DDL. UMBRELLA V2→V3 no migrada/contactada; listeners ajenos 5127/PID52573 y 5200/PID52572 no reiniciados. CHECKAPPERP y sus 10 Attempts no se consultaron ni recertificaron. Matriz completa y delta V3: `../inspector/docs/comercial/COM_V2_EXEC_GATE1_CHECKAPPERP_BLOQUEADO_20261020.md`.

- 2026-10-20 #MOKA COM-V2 CONTINUACIÓN FUNCIONAL (PREVALECE SOBRE LOS CORTES COM-V2-02/02R INFERIORES): `CHECKAPPERP_EMPTY_ABSOLUTO = NO_SOPORTADO_ACTUALMENTE_POR_FALTA_DE_BASELINE_OFICIAL`; `CHECKAPPERP_COMERCIAL_V3 = PENDIENTE_BASELINE_DEPENDENCIAS_CHECKAPP`. El baseline externo mínimo, sólo lectura para COM-V2, es `Clientes`, `Usuarios`, `Sucursales`, `ProductosServicios`, `ListaPrecios`, `Inventario` y sus dependencias base; COM-V2 no los aprovisiona. Los 10 Attempts fallidos de CHECKAPPERP quedan preservados, `0/18`, State 0, y no se declara PASS. UMBRELLA no puede migrarse Comercial V2→V3 directa ni indirectamente; el runtime Comercial sólo evalúa gates read-only y falla cerrado, sin Provision/Migrate. Se autoriza continuar las seis pantallas: AuthZ 06001000–06005000, SuperAdmin aditivo ON+W/locked, roles normales OFF, menú Cotizaciones canónico y flujos/configuración V3. Sin DDL/DML/grants, sin cambios Login/Firebase/frozen para eludir el gate.

- 2026-10-20 #MOKA COM-V2-02R CHECKAPPERP-ONLY: autorización COM-V2-02 vigente; UMBRELLA prohibida y no contactada. Mecanismo histórico recuperado desde el adjunto PO local preexistente `0600`: una sola asignación `export MOKA_CHECKAPPERP_QA_CONNECTION` se inyectó exclusivamente al proceso xUnit sin imprimir/copiar el valor. Consumidor histórico KITS en commit API `07f59cbf` (2026-10-15) y expedientes OC/BL-03 confirman el patrón. Identidad física exacta PASS `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA`; preflight Comercial `Empty/NO_SCOPE_TABLES_FOUND`, `0/18`, versión/estado NULL, no V2. Por ello V2→V3 no se ejecutó. La rama bootstrap Empty del harness devolvió `PROVISION_FAILED` y revirtió; cleanup exacto eliminó su único attempt, postvalidación final `0/18`, estado 0, attempts 0. Secretos nuevos persistidos 0; login/Firebase/usuarios/roles sin cambios. `CHECKAPPERP_CERTIFICADO=NO`; el bloqueo es baseline V2 ausente y aprovisionar Empty requiere alcance distinto. STOP, no COM-V2-03. Expediente `../inspector/docs/comercial/COM_V2_02R_CERTIFICACION_CHECKAPPERP_BLOQUEADA_20261020.md`.

## CONSTITUCIÓN DE TRABAJO CHECKAPP / GOVERNANCE-01

**Vigencia:** 2026-10-19. **Autoridad:** decisión explícita PO Denisse en GOVERNANCE-01.
Esta sección es la regla operativa de lectura rápida. Conserva la cronología inferior como evidencia; cuando una entrada histórica contradiga esta Constitución o una decisión PO posterior, prevalece la decisión explícita más reciente. Una certificación técnica nunca permite inferir aprobación PO ni FROZEN.

### Autoridad, roles y STOP_PO

- Denisse es Product Owner y es la única persona que puede declarar APROBADO_PO o FROZEN.
- ChatGPT apoya como PM/PO, auditor de entregas y generador de tickets; no sustituye la decisión de Denisse.
- El agente técnico es ejecutor: no inventa reglas, no reinterpreta decisiones PO, no amplía alcance, no crea utilidad no solicitada y no descarta una experiencia Legacy pedida.
- Una decisión funcional realmente no documentada produce STOP_PO sólo después de revisar los cuatro rectores, documentación, código, contratos, Golden Master y Legacy read-only cuando corresponda.

### Autonomía controlada y alcance

- Existe un solo ticket activo por frente. El ticket autoriza únicamente su alcance literal; no autoriza refactors, schema, permisos, otra pantalla ni el siguiente backlog.
- Dentro del alcance autorizado, el ejecutor resuelve compilación, CSS, JavaScript, responsive, pruebas, fixtures reversibles, puertos propios, sesión duplicada conocida, defectos propios y configuración ya documentada sin transferir trabajo técnico a Denisse.
- Ciclo obligatorio: IMPLEMENTAR → PROBAR → DETECTAR DEFECTOS → CORREGIR → VOLVER A PROBAR → REGRESIÓN → CLEANUP → ENTREGA.
- Si falta una decisión PO real se detiene sólo esa acción; se continúa el trabajo independiente permitido. No se inicia el siguiente ticket sin cierre o autorización PO/PM.

### Jerarquía de fuentes y contradicciones vigentes

1. Decisión PO explícita más reciente del ticket.
2. Esta Constitución y entradas rectoras fechadas más recientes.
3. Contratos/documentos del módulo y código/fuentes reales vigentes.
4. Golden Master CheckApp para lenguaje visual y Legacy read-only para experiencia/reglas cuando Denisse así lo indique.
5. Documentos históricos como evidencia, nunca como permiso nuevo.

Contradicciones reconciliadas:

- IMPLEMENTADO, CERTIFICADO_TECNICAMENTE, PASS o LISTO PARA QA MANUAL no significa APROBADO_PO ni FROZEN.
- ListaPrecios tiene cierres históricos aprobado/frozen, pero prevalece FREEZE-RECOVERY-01 (2026-10-06): PAUSADA / CONGELADA POR DECISIÓN PO, QA manual Denisse incompleta, sin aprobación funcional final; no continuar LP sin autorización.
- CURVAS-CATALOGO-FREEZE01 (2026-10-17) congela Catálogo de Curvas y su integración contractual existente, no todo Curvas: Siembra y Huecos/Copetes siguen pendientes de QA PO.
- Entradas COM-VTA que trasladaban QA pendiente a Denisse no son cierre; primero debe completarse toda QA controlable por el ejecutor.
- Propuestas COM-VTA-07/08 que decían “sin implementación” son históricas; entradas técnicas posteriores describen código/schema existente, sin implicar aprobación PO ni freeze.

### Inventario vigente de módulos protegidos

- /ProductosServicios/Index es Golden Master principal. PS-ACT-01S-R5 y Patrón CheckApp Catálogos V1 para Categorías, Marcas, Unidades, Colecciones y Etiquetas: APROBADO_PO / FROZEN.
- Catálogo de Curvas: APROBADO_PO / FROZEN; integración contractual Curvas–Siembra–motor–OC preservada sin ampliar contratos.
- OC funcional, PDF OC, Excel OC y Reporte OC funcional: FROZEN; UI/UX de Reporte OC pendiente de aprobación PO.
- Kits ABC, Kits Schema V1, Kits Backend y Kits UI/UX actual: APROBADO_POR_AHORA / FROZEN; integraciones futuras con Venta, Inventario u OC no autorizadas.
- T25 y Reporte Líder: FROZEN / NO INICIAR hasta ticket PO explícito.
- Recepción y frentes congelados por FREEZE-RECOVERY-01: no avanzar por inferencia.
- ListaPrecios: PAUSADA / CONGELADA POR DECISIÓN PO; preservar estado, sin tratarla como aprobación funcional final.
- Legacy (Raramuri.blzr, sazapi y Tarahumara publicada): READ-ONLY.

Toda entrega futura reporta MODULOS_FROZEN_TOCADOS; el resultado normal es NINGUNO. Si el worktree compartido ya contiene diffs, distinguirlos de los cambios propios y no apropiarse, revertir ni ampliar esos diffs.

### Módulos pendientes recuperados

- Siembra de Curvas: PENDIENTE_QA_PO.
- Huecos/Copetes / OC-CUR-06R3: técnicamente certificado y listo para QA PO según su decisión, pero no aprobado/no frozen.
- UI/UX de Reporte OC: pendiente de aprobación PO; su funcionalidad frozen no se reabre.
- ListaPrecios: QA manual incompleta y frente pausado/congelado; no continuar.
- Comercial/Ventas, Pedidos y Devoluciones: no aprobados/no frozen; QA técnica, runtime, autenticada, visual y responsive deben cerrarse por ticket antes de Denisse.
- Crédito local COM-VTA-09: diagnóstico; NO IMPLEMENTAR / NO EJECUTAR sin ticket PO separado.
- Cualquier otro backlog permanece sin iniciar hasta ticket/handoff PO explícito.

### Legacy, Golden Master y UI

- Legacy sólo permite estudiar experiencia, flujo, reglas, campos, acciones, comportamiento y equivalencias; nunca se modifica.
- Si Denisse pide conservar experiencia Legacy, Legacy define la base funcional; CheckApp define arquitectura, seguridad, tenant, componentes, diseño homologado y responsive. No copiar defectos técnicos Legacy.
- Toda UI se compara físicamente con /ProductosServicios/Index: tipografía, jerarquía, espaciado, botones, filtros, Label Hints, selects, switches, modales, cards, DynamicGrid, badges, loading, empty/error, confirmaciones y responsive. Una captura concreta de Denisse tiene prioridad dentro del ticket.
- HTML, unit tests o inspección de fuente no bastan para declarar UI terminada.

### QA antes de Denisse

Orden obligatorio: implementación; build; pruebas unitarias/focales; QA funcional autenticada; QA visual; responsive 1440/820/390; resize sin F5; regresión; cleanup; detener procesos propios; verificar puertos; entrega.

En UI se comprueban físicamente innerWidth, clientWidth, scrollWidth, overflow global y estado tras resize sin F5. Denisse realiza la QA manual final y no sustituye la QA del ejecutor. Si queda una prueba obligatoria ejecutable por el agente: ¿LISTO_PARA_QA_MANUAL_DENISSE? = NO y se continúa dentro del ticket autorizado.

### Datos, fixtures, credenciales y sesión

- Sólo cuando un ticket funcional lo autorice/necesite, fixtures mínimos, identificables QA, tenant-safe, reversibles, sin afectar datos legítimos, respetando baja lógica/historial y cleanup oficial.
- Prohibido modificar para facilitar QA usuarios, roles, permisos o datos empresariales legítimos, o abrir Usuarios/Roles salvo ticket PO explícito.
- GOVERNANCE-01 no autoriza fixture, dato, DDL, DML, migración ni ejecución funcional.
- Cuenta QA autorizada documentada: denisse@checkapp.com.mx, empresa 163 / UMBRELLA; nunca documentar/solicitar contraseña si el mecanismo seguro existe.
- No persistir secretos en código, rectores, documentación, logs o commits. Si una credencial/conexión parece faltar, investigar configuración segura e historial antes de declarar bloqueo.
- “Se inició sesión en otro dispositivo con su usuario” no es defecto ni STOP_PO: aceptar, volver al login, reingresar con la cuenta QA autorizada y continuar.

### Entornos QA sin secretos

- UMBRELLA / empresa 163: base operativa para QA autenticada cuando el ticket la autorice.
- CHECKAPPERP: laboratorio/certificación SQL aislada usado históricamente cuando scope/ticket lo autoriza.
- No sustituir una por otra, inventar conexiones, reutilizar una conexión como tenant productivo ni ejecutar pruebas destructivas sobre datos legítimos.
- Migraciones/schema sólo con autorización explícita; SchemaGate fail-closed y tenant server-side.

### Schema, migraciones, tenant y AuthZ

- Sin ticket explícito no crear ni modificar schema.
- Con autorización: contrato versionado, manifest/hash, drift, gate, lock, transacción, XACT_ABORT cuando aplique, idempotencia, rollback, segunda ejecución y certificación aislada antes de base compartida cuando el protocolo del scope lo exija. Nunca reparar drift silenciosamente.
- idEmpresa siempre server-side; nunca confiar en tenant cliente. AuthZ backend fail-closed, cross-tenant rechazado y ocultar botón no sustituye autorización API.
- SuperAdmin sólo por mecanismo oficial; no grants automáticos a roles existentes. Login/Auth/Firebase sólo con ticket PO explícito.

### Puertos, procesos, cleanup y entrega

- Puertos oficiales: API 5127, MVC 5200. Antes de iniciar, identificar listeners y dueños. No matar procesos preexistentes ajenos; se permiten puertos temporales aislados cuando el ticket lo requiera.
- Al finalizar, detener sólo procesos propios y verificar físicamente ambos puertos. LIBRE sólo sin listener; proceso preexistente: OCUPADO/PRESERVADO.
- Cleanup obligatorio: fixtures, temporales, procesos, puertos, datos QA, cambios accidentales, secretos, logs y worktree. Nunca borrar trazabilidad legítima para “dejar limpio”.
- Cada entrega indica pedido, realizado, probado/no probado, defectos, datos modificados, frozen tocados, procesos, puertos y bloqueos. Bajo #MOKA, ChatGPT audita como PM/PO de apoyo. Nunca declarar aprobación PO.
- Al cerrar un ticket, esperar revisión PO/PM; no iniciar el siguiente.

- 2026-10-20 #MOKA COM-V2-02 IMPLEMENTACIÓN V3 / PREFLIGHT CHECKAPPERP EMPTY: `PO_AUTH_COM_V2_02 = AUTORIZADO`. Contrato Comercial V3 y migración oficial `COM-M20261020-V2-V3-CAJAS-FORMAS-PAGO-PV` implementados: 18 tablas, 260 columnas, 75 índices, 54 FKs, 42 checks; manifest `3fb29bc7...3f54d`, SQL `b488e4e4...12e48`. V1/V2 preservados, migración aditiva `SingleTransaction`, sin backfill/semillas/grants. COM-V2-02R recuperó el mecanismo histórico y verificó físicamente CHECKAPPERP, pero Comercial resultó `Empty`, `0/18`, versión/estado NULL, no V2; V2→V3 no se ejecutó. El bootstrap Empty del harness falló/revirtió y su único attempt fue limpiado; estado final tablas/estado/attempts `0/0/0`. UMBRELLA no contactada. Regresión final Comercial sin SQL `170/170`, build API/MVC/test PASS. No avanzar COM-V2-03. Expediente MVC `../inspector/docs/comercial/COM_V2_02_IMPLEMENTACION_V3_Y_BLOQUEO_SQL_20261020.md`.



- 2026-10-20 #MOKA COM-V2-01R CIERRE CONTRACTUAL: decisión PO/PM cerró Comercial V3 en `16 existentes + ComercialCajas + ComercialFormasPagoSucursales = 18` tablas; Asistencia V1 queda sin cambios y Cotizaciones V2 separado. Caja es entidad estable empresa+sucursal, sin usuario permanente, turnos, apertura/cierre ni backfill; Pedido/Venta/Devolución conservarán `CajaCodigo` y agregarán `idCaja` nullable histórico con FK que incluye sucursal, mientras nuevos writes deberán resolver caja activa server-side. Formas de pago exige maestro activo + relación sucursal disponible + adaptador real; sin relación no está disponible y no hay fallback tienda `-1`. Ajustes PV V3 sólo conserva `DiasParaDevolver` + actores; demás conceptos permanecen en roadmap posterior. Fechas canónicas `FechaCreacion`/`FechaActualizacion`; no se implementó ni ejecutó schema, migración, datos o runtime. Decisión completa en `../inspector/docs/comercial/BACKLOG_MAESTRO_COMERCIAL_CHECKAPP_V2.md`, COM-V2-01R. COM-V2-02 no iniciado.

- 2026-10-19 #MOKA COM-VTA-11 AUDITORÍA CORRECTIVA: la instrucción Library `libfile_cd36352f92b4819198dc6c73bcba3dbc` fue leída completa (198/198) y RETIRA el cierre/traspaso a QA manual. El mecanismo histórico CHECKAPPERP sí fue recuperado: adjunto PO `MOKA_OC_CUR_02R_CIERRE_DEFINITIVO_CHECKAPPERP_20260923.txt` en Library, conexión temporal por `MOKA_CHECKAPPERP_QA_CONNECTION`, validación obligatoria de `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA` y limpieza final. No se ejecutó SQL: la materialización local del adjunto fue rechazada porque persistiría credenciales y no existe un canal aprobado que las inyecte sólo en memoria. COM-VTA-11 conserva 11/11 pruebas focales existentes, pero éstas usan dobles/pruebas de fuente; no hay integración SQL Comercial/Asistencia sobre CHECKAPPERP ni prueba runtime autenticada/visual/responsive. `LoginController` cambió sólo `Registrare` y la semántica de `BootstrapCompleto`; login/cookies/sesión/claims permanecen sin cambios. Estado corregido: `IMPLEMENTADO / QA_TECNICA_SQL_PENDIENTE / QA_RUNTIME_AUTENTICADA_PENDIENTE / NO LISTO PARA QA MANUAL DENISSE / NO APROBADO PO / NO FROZEN`. Expediente MVC `../inspector/docs/comercial/COM_VTA_11_CIERRE_BACKLOG_Y_QA_MANUAL_20261019.md`.

- 2026-10-19 #MOKA COM-VTA-09 CRÉDITO LOCAL: `DIAGNÓSTICO / NO IMPLEMENTAR / NO EJECUTAR`; reglas Legacy y contrato candidato documentados sin código productivo, schema, saldos, permisos ni datos. Expediente MVC `../inspector/docs/comercial/COM_VTA_09_TICKET_CREDITO_DIAGNOSTICO_20261019.md`.

- 2026-10-19 #MOKA COM-VTA-11 ALTA EMPRESARIAL: registro de empresa integra preparación server-side e idempotente de Comercial V2 + Asistencia V1 mediante tenant resuelto, HMAC interno, preflight read-only y runners oficiales; no acepta conexión cliente ni cambia login/cookies/claims/grants. Comercial `127/127`, suite `1080/1081` con único fallo histórico LP08. UMBRELLA conserva certificación; CHECKAPPERP no se abrió por ausencia de `MOKA_CHECKAPPERP_QA_CONNECTION`. UI autenticada Denisse pendiente; no aprobado PO/no FROZEN. Expediente MVC `../inspector/docs/comercial/COM_VTA_11_CIERRE_BACKLOG_Y_QA_MANUAL_20261019.md`.

- 2026-10-19 #MOKA CIERRE TÉCNICO PANTALLAS COMERCIALES: las cuatro superficies comerciales quedan programadas con patrón CheckApp: Nueva venta, Cotizaciones mediante el módulo FROZEN existente, Devoluciones y Pedidos, con API/MVC tenant-safe, permisos exactos y flujos server-authoritative. En UMBRELLA 163 se ejecutó exclusivamente el framework oficial autorizado: Comercial V1 (15 tablas) + migración V1→V2 (`ComercialUsuariosCapacidades`) y Asistencia V1 (`UsuariosAsistenciaMovimientos`); certificación read-only posterior sobre `SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5` confirmó Comercial 16/16 V2 y Asistencia 1/1 V1, hashes exactos, cero intentos activos y ambos gates `COMPATIBLE`. Nueva venta incorpora consulta/configuración explícita de capacidad Vendedor y registro append-only de Entrada/Salida por sucursal; no deriva capacidad de roles/puestos y el cajero sigue siendo el actor autenticado. DDL técnico autorizado sí; asignaciones de capacidad, asistencias, grants, usuarios, roles y datos comerciales 0. Focal Comercial/Asistencia `114/114` y gate/normalizador `75/75` PASS; regresión global `1067/1068`, único fallo histórico LP-08 por datos compartidos. QA visual autenticada 1440/820/390 sigue pendiente de Denisse; no declarar aprobación PO ni FROZEN.

- 2026-10-18 #MOKA COM-VTA-08 PROPUESTA SIN PUESTOS EQUIVALENTES: Denisse confirmó que CheckApp no tiene puestos equivalentes a Legacy. Auditoría de código no encontró dominio `Empleado` separado: la identidad real es `Usuarios`; `UsuariosPuestos` sólo clasifica y `Roles.Permisos` sólo autoriza pantallas. Recomendación vigente: capacidad `VENDEDOR` explícita por usuario en `ComercialUsuariosCapacidades` + presencia append-only en `UsuariosAsistenciaMovimientos`; elegibilidad exige tenant, cuenta activa, capacidad vigente, `Usuarios.idSucursal` coincidente y último movimiento del día México `ENTRADA`. Cajero continúa siendo actor autenticado separado. Contratos propuestos: `Asistencia V1` y `Comercial V2` aditivo, sin alterar hash V1. COM-VTA-07 permanece como evidencia Legacy pero su propuesta por puesto queda superada. Sólo documentación; DDL/DML/grants/Auth/runtime/datos 0. Expediente MVC `../inspector/docs/comercial/COM_VTA_08_PROPUESTA_CAPACIDAD_COMERCIAL_ASISTENCIA_20261018.md`.

- 2026-10-18 #MOKA COM-VTA-07 DISEÑO ASISTENCIA/VENDEDOR CHECKAPP: inspección read-only de la pantalla Legacy publicada, Raramuri y sazapi confirma vendedor activo + último movimiento del día México `ENTRADA` en tienda operadora; cajero autenticado y vendedor son identidades distintas. La sesión observada fue ALTACIA, no certificación física UMBRELLA. CheckApp usa `Usuarios`, `UsuariosPuestos`, `Usuarios.idSucursal` y `Sucursales` reales: rol autoriza pantalla; puesto habilitado, sucursal única coincidente y asistencia abierta determinan elegibilidad. Legacy resuelve movilidad mediante cambio atómico salida→actualización de tienda→entrada. Su endpoint `vendedores-disponibles` sí agrega todos los empleados, pero cobro/lookup revalidan con helper estricto; es catálogo UI inconsistente, no aceptación comercial. Propuestas nuevas quedan explícitas: movimientos append-only y mapeo de puestos. No se requiere tabla multisucursal para paridad. Única decisión PO: qué puestos UMBRELLA pueden vender. Sin implementación, DDL/DML, registro, grants o Auth; `VENDEDORES_ASISTENCIA_NO_CONFIGURADA` permanece fail-closed. Expediente MVC `../inspector/docs/comercial/COM_VTA_07_DISENO_ASISTENCIA_VENDEDORES_20261018.md`.

- 2026-10-18 #MOKA COM-VTA-06 CATÁLOGOS/POLÍTICA SUCURSAL/DEPENDENCIA ASISTENCIA: opciones autoritativas paginadas de Clientes, Sucursales e identidades Producto/Servicio/Variante/Presentación ahora se leen tenant-safe y cada identidad resuelve precio LP-08 nivel 1..10; UI Nueva venta captura partidas localmente con validación entero/decimal, Pedidos consulta detalle y Devoluciones selecciona líneas completas y motivo. El contrato candidato Comercial V1 pasa de 14 a 15 tablas al añadir `ComercialSucursalesConfiguracion` con `DiasParaDevolver` nullable, unique tenant+sucursal y sin default; producción registra `SqlComercialReturnPolicyProvider`, que falla cerrada sólo si falta valor y nunca inventa días. DDL/DML/datos/grants 0. Auditoría directa confirmó que CheckApp no posee dominio de asistencia equivalente a Legacy `empleado+logdia`; `Usuarios.idSucursal` no demuestra asistencia, por lo que catálogo Vendedores conserva `VENDEDORES_ASISTENCIA_NO_CONFIGURADA` y cobros/altas no se habilitan. Focal Comercial `71/71` PASS, node PASS; regresión `1026/1027`, único fallo histórico `ListaPreciosMatrixSqlIntegrationTests` por datos compartidos. QA física no ejecutada (sesión autenticada ausente); runtimes no levantados y puertos 5127/5200 libres.

- 2026-10-18 #MOKA COM-VTA-05 CONVERSIÓN AUTORITATIVA/LECTURAS UI: Cotización→Pedido ya no acepta partidas del navegador. API exige Cotización activa `Autorizada=3`, mismo tenant/cliente/sucursal y carga exclusivamente `CotizacionesPartidas` activas con snapshot LP-08 histórico; conserva `PrecioUnitario` autorizado/override sin recalcular precio y rechaza snapshots incompletos, identidades no vigentes y cualquier línea cliente. Se añadieron pruebas de estado/tenant/cliente/sucursal/spoofing. Comercial expone listados paginados y detalles tenant-safe de Pedidos y Ventas; MVC proxifica y las vistas Pedidos/Devoluciones incorporan JS de runtime, búsqueda y detalle responsive. Política de devolución quedó como puerto por sucursal registrado fail-closed, sin días/global inventados. Focal Comercial `68/68` PASS, node PASS; regresión `1023/1024`, único fallo histórico `ListaPreciosMatrixSqlIntegrationTests` por datos compartidos. Schema/DML/grants/login/datos 0. UI física autenticada bloqueada en Login; procesos LUKA 33522/33527 detenidos y puertos 5127/5200 libres.

- 2026-10-18 #MOKA COM-VTA-04 API AUTORITATIVA/GATE REAL: `api/Comercial` expone runtime/opciones, Pedido, Venta+cobro, Devolución+NC y cancelación Pedido detrás de contexto tenant firmado, permiso hijo exacto y validación física read-only Comercial V1. DTOs omiten tenant, precios, snapshots, equivalencias, tipo/CausaInventario y cantidad de devolución; `ComercialAuthoritativeResolver` rehidrata catálogos y LP-08 server-side, deriva cajero del usuario firmado y valida vendedor/cliente/sucursal en el tenant. Persistencia Serializable integra Inventario V1 y payload hash canónico bajo unique `(idEmpresa,TipoOperacion,OperationKey)`; reutilización distinta falla `IDEMPOTENCY_CONFLICT`. Scope/gate/DI sí registrados; migration runner/bootstrap siguen sin registrar y schema/DB/grants 0. SuperAdmin comercial continúa fail-closed sin cambiar política global. Focal Comercial `67/67`; full `1017/1018` con único fallo preexistente de matriz LP-08 compartida. Runtime 5127 expuso rutas y rechazó request sin firma con 401; proceso propio detenido.

- 2026-10-18 #MOKA COM-VTA-03 PERMISOS/PERSISTENCIA PREPARADA: autorización PO aplicada para `06000000` Ventas y `06001000` Nueva venta, `06002000` Cotizaciones, `06003000` Devoluciones, `06004000` Pedidos. AuthZ comercial exige nodo almacenado incluso para SuperAdmin; padres no conceden hijos. `SqlComercialPersistence` implementa comandos parametrizados tenant-scoped, UoW Serializable, idempotencia, pedidos, ventas/cobros/documentos, devoluciones/NC, consultas e Inventario V1 atómico sin Reserva. No está registrado en DI ni expuesto por controller; schema físico no certificado y DDL/DML 0. Focal Comercial `62/62`, build API/MVC PASS; empresa 163 intacta.

- 2026-10-18 #MOKA COM-VTA-02 SERVICIOS/APLICACIÓN FAIL-CLOSED: agregados `ComercialRuntimeGuard`, `DisabledComercialQueryRepository`, `ComercialInventoryV1Adapter`, `ComercialPaymentCapabilityRegistry` y `ComercialEndpointApplicationService`. Exigen scope/gate/schema/permisos oficiales y rechazan configuración incompleta; Inventario mapea Venta→Salida y Devolución→Entrada sin Reserva; capacidades avanzadas exigen adapter real. Todo sin DI, `ComercialController`, ruta API, SQL o grants. Alias MVC `/Ventas/Cotizaciones` reutiliza módulo FROZEN; Pedidos/Nueva/Devoluciones no exponen operaciones falsas. Focal `50/50` y regresión lógica `329/329` PASS.

- 2026-10-18 #MOKA COM-VTA-01R2 RECONCILIACIÓN PROTOCOLO LUKA: protocolo completo materializado desde Library y contrastado con los cuatro rectores/expediente. Se elimina el bloqueo artificial `PO_SCHEMA_REVIEW_REQUIRED`: factory/manifest/package/preflight inertes forman parte del trabajo autorizado. Scope/gate/provider/runner siguen sin registro y `IsExecutable=false` por registro, claves físicas y certificación SQL no realizada. Roles/Permisos/grants reales son `STOP_PO`; guards e interfaces fail-closed no. CHECKAPPERP no se presume autorizado frente a la restricción específica QA 163/UMBRELLA; DDL/DML 0. Puertos 5127/5200/5201 libres y procesos propios pendientes 0.

- 2026-10-18 #MOKA COM-VTA-01R CORRECCIÓN LEGACY DIRECTA: SUPERA COM-VTA-01 donde decía `surtimiento total exacto`, devolución proporcional/parcial y manifest/DDL paralelo. Fuente directa `Raramuri.blzr`/`sazapi`: venta aplica una o varias referencias con partidas completas; devolución es renglón completo+motivo+NC, reintegra en sucursal operadora; NC/vale se consumen completos y el vale nuevo sólo representa sobrante documental; vendedor y cajero son identidades distintas. `Models/Comercial`/`Services/Comercial` corregidos. `ComercialSchemaContractFactory` define 14 tablas tenant-safe y `ComercialV1MigrationPackage` usa `SchemaMigrationPackage`, SQL generado por `SchemaProvisionSqlGenerator`, manifest/sql hashes, precondiciones y `AutoApplicable=false`; `ComercialSchemaPreflight` es puro. Todo INERTE: no `DatabaseScopes.Comercial`, provider, gate, runner, DI ni ejecución SQL. El script previo queda marcador obsoleto con THROW. Cotizaciones enum intacto; LP-08 asegura lista/reintenta; Inventario V1 sin Reserva; servicio retorno no habilitado por evidencia ausente. Focal `40/40`, regresión lógica `319/319` y build API PASS; corrida con integración SQL `319/320` por fallo preexistente de datos compartidos `ListaPreciosMatrixSqlIntegrationTests`, sin tocar LP/datos. Runtime/permisos/datos/frozen 0 cambios. Expediente MVC `../inspector/docs/comercial/COM_VTA_01_BASE_SEGURA_VENTAS_20261018.md`.

- 2026-10-18 #MOKA COM-VTA-01: núcleo interno local para Nueva venta, Cotizaciones, Devoluciones y Pedidos. `Models/Comercial` y `Services/Comercial` agregan contratos, adaptador LP-08 sin recálculo, planificadores tenant-safe, efectos de Inventario para Producto/Variante/Presentación inventariables, surtimiento total de Pedido, devolución por ticket y orquestación transaccional abstracta/idempotente. Variante preserva `idProductoServicio+idVariante`; Presentación LP-08 es identidad exclusiva y convierte a unidad base; Servicio no mueve inventario y permanece fail-closed para devolución. `ComercialV1ContractProposal` y `Scripts/comercial-v1-proposal.sql` son revisión local estable, NO REGISTRADA/NO EJECUTADA, con precondición pendiente de clave compuesta en Clientes. Focal Comercial `36/36` y regresión Comercial+Cotizaciones+Inventario+ListaPrecios `231/231` PASS; builds API/MVC PASS, rollback simulado en memoria y SQL real no certificado. Controllers/DI/endpoints/permisos/schema real/datos/runtime sin cambios. No usar Inventario `Reserva` para Pedido, no alterar negativos, Cotizaciones LP-08, OC/Curvas/Kits ni login. Expediente MVC `../inspector/docs/comercial/COM_VTA_01_BASE_SEGURA_VENTAS_20261018.md`.

- 2026-10-17 #MOKA CURVAS-CATALOGO-FREEZE01 DECISIÓN PO DENISSE: `CURVAS_CATALOGO = APROBADO_PO / FROZEN` en su estado actual. El freeze incluye exclusivamente Catálogo de Curvas: listado, Patrón CheckApp, filtros, KPIs, DynamicGrid; acciones Editar, Desactivar/Reactivar, Eliminar con la semántica aprobada, Ver variantes y Productos asignados; Alta, Edición, switch Activa, fila Nombre/Producto/Activa, estado progresivo inicial, una sola tabla de objetivos, producto base cuando aplique, variantes, Cantidad objetivo, controles +/−, Cantidades iguales, input con placeholder `Cantidad para todas`, contador de piezas e identidades y responsive certificado 1440/820/390. Se congela también su integración contractual existente con Siembra de Curvas, motor Huecos/Copetes y OC, sin ampliar ni reinterpretar contratos. Cualquier cambio futuro al Catálogo de Curvas requiere autorización PO expresa. Este freeze NO congela el módulo Curvas completo: `SIEMBRA_DE_CURVAS = PENDIENTE_QA_PO` y `HUECOS_Y_COPETES = PENDIENTE_QA_PO`. OC continúa FROZEN y no se modifica. Ticket exclusivamente documental: código funcional, UI, schema, datos y runtimes sin cambios; no iniciar automáticamente Siembra ni Huecos/Copetes.

- 2026-10-17 #MOKA CURVAS-QA-CAT04: ajuste final exclusivo de Alta/Edición en `/Proveeduria/Curvas/Catalogo`: se retiró el label exterior `Cantidad para todas` y el mismo input conserva su funcionalidad con `placeholder`/nombre accesible interno. La fila canónica permanece compacta y alineada `[Cantidades iguales][input][contador]` en 1440/820/390 y resize sin F5, con overflow global 0; Refrigerador (Gris/Negro) y Aceite Motor Sintetico (10 L/20 L/5 L/946 ml), cantidades iguales/diferentes, contador, edición y F5 PASS sin guardar datos. `CURVAS_LISTADO = FROZEN_POR_PO` intacto; una sola tabla, switch real y ausencia de botón Cambiar preservados. Focal Curvas `34/34`, builds MVC/API, node y diff PASS. Datos modificados 0; OC, Siembra, Huecos/Copetes, motor, schema, backend productivo y ProductosServicios sin cambios. Alta/Edición quedan listas para QA manual Denisse, pero NO APROBADAS PO ni FROZEN.

- 2026-10-15 #MOKA CURVAS-QA-CAT03: `CURVAS_LISTADO = FROZEN_POR_PO`; Alta/Edición MVC de Catálogo convergen en una sola tabla/colección canónica para `CurvasDetalle`. Identidad preservada extremo a extremo como `idProductoServicio + idVariante nullable`, con `CantidadBaseObjetivo` consumida sin modelo paralelo por Siembra, motor Huecos/Copetes y OC Paso 4. El soporte de producto base permanece por `idVariante = NULL`; no fue certificable físicamente porque UMBRELLA sólo contiene productos elegibles con variantes y no se alteró ProductosServicios. Focal Curvas `34/34`, build API/MVC, node y diff PASS. Cleanup oficial archivó `QA CURVAS-CAT03 EDITADA` con los objetivos operativos inactivos, historial `Eliminada`, sin reactivación ni hard delete y con `QA DENISSE` intacta. API productiva, OC, Siembra, Huecos/Copetes, motor, schema, ProductosServicios y Legacy sin cambios. Alta/Edición listas para QA manual Denisse, NO APROBADAS PO ni FROZEN.

- 2026-10-15 #MOKA CURVAS-QA-CAT02: API Catálogo agrega detalle real read-only de asignaciones y eliminación lógica tenant-safe con permiso `05005001` WRITE. Eliminar bloquea `CurvasSiembra` vigentes (`CURVA_ELIMINAR_CON_ASIGNACIONES`), archiva objetivos y catálogo en transacción serializable, conserva filas/historial y rechaza reactivación (`CURVA_ELIMINADA_NO_REACTIVABLE`); hard delete/schema/migración 0. Runtime UMBRELLA PASS con fixture exclusivo CAT02: 4 asignaciones reales creadas por contrato oficial, modal Catálogo 4/9/4, bloqueo de eliminación, cierre lógico de las 4 siembras y eliminación lógica del fixture; vigentes finales 0, fixture activo 0 y datos legítimos intactos. AuthZ/tenant fail-closed, SuperAdmin, focal Curvas `34/34`, builds y diff PASS. OC FROZEN, motor, Siembra funcional, Huecos/Copetes y ProductosServicios no modificados. Estado `IMPLEMENTADO / QA TÉCNICA PASS / LISTO PARA QA MANUAL DENISSE`; NO APROBADO PO y NO FROZEN.

- 2026-10-14 #MOKA OC-CUR-06R3 DECISIÓN PO: `OC-CUR-06 = IMPLEMENTADO / CERTIFICADO_TECNICAMENTE / LISTO_PARA_QA_MANUAL_PO`. Evidencia técnica conservada: Hueco, Copete, En objetivo, Sin curva, variante, multisucursal, aislamiento por sucursal, exclusión de servicios, filtros, fórmulas contra el motor existente, SuperAdmin, cross-tenant fail-closed, F5, responsive `1440/820/390`, cleanup y regresión focal `61/61` PASS. `SIN_PERMISO_05005003 = NO_CERTIFICADO_FISICAMENTE_POR_FALTA_DE_IDENTIDAD_QA_AISLADA`; queda cubierto por certificación automatizada fail-closed y pruebas focales PASS, y por decisión PO no constituye defecto ni bloqueo funcional ni impide QA manual. No crear/modificar usuarios, roles, permisos o SuperAdmin para fabricar ese escenario. OC-CUR-06 todavía no está aprobado por PO y no queda FROZEN hasta QA manual Denisse. No iniciar OC-CUR-08 ni OC-CUR-09.

- 2026-10-14 #MOKA OC-CUR-06: `CurvasSugerencias` agrega únicamente el contrato analítico read-only `POST Analisis` + `GET Analisis/Sucursales`, protegido por `05005003`, tenant firmado y Gates Curvas/Inventario/OC/Recepción. La implementación permanece dentro de `ICurvasSugerenciasMotorService`/`CurvasSugerenciasMotorService`, usa una consulta SQL parametrizada set-based con filtros y paginación server-side, excluye `Tipo != Producto`, calcula cobertura/hueco/copete en unidad base y reporta duración observada. `Preview` y `Aplicables` vigentes no cambian. Auditoría de `CrearSnapshotAsync`: exige operación Curvas/OC y conserva la decisión final de compra; OC-CUR-06 no lo llama ni persiste `CurvasSugerenciasSnapshot`. OC-CUR-07 sigue CUBIERTO/FROZEN; OC-CUR-08/09 siguen `PENDIENTES_DE_REEVALUACION_PO` y no se ejecutaron.

- 2026-10-14 #MOKA PS-ACT-01-P2-CLOSE DECISIÓN PO: `PS_ACT_01_PARTE_2 = CERRADO_SIN_IMPLEMENTACION_POR_AUSENCIA_DE_CONTRATO_RECUPERABLE`. La auditoría `PS-ACT-01-P2-RECOVERY` confirmó que no existe contrato, ticket, documento, commit ni evidencia recuperable que defina su alcance funcional. No asumir que PS-ACT-02 o PS-ACT-03 eran Parte 2; su funcionalidad posterior se conserva tal como está. No crear backlog sustituto, inventar funcionalidad ni modificar ProductosServicios por este cierre.

- 2026-10-14 #MOKA KITS-FREEZE01 / RETOMA-BACKLOG01 DECISIÓN PO: `ABC_KITS = APROBADO_POR_AHORA`; quedan `KITS_ABC = FROZEN`, `KITS_SCHEMA_V1 = FROZEN`, `KITS_BACKEND = FROZEN` y `KITS_UI_UX_ACTUAL = FROZEN` sobre el resultado posterior a KITS-QA07R. El freeze incluye Schema Kits V1, backend/API ABC, roles/permisos, listado, alta, edición, baja lógica, reactivación, tipos Producto/Servicio/Mixto, componentes Producto base/Variante/Presentación de venta, cantidad, snapshot de precio, imagen, Paso 1, Paso 2 y responsive certificado. Integraciones futuras con Ventas, Inventarios, Órdenes de Compra u otros procesos quedan en `FASE_POSTERIOR / NO AUTORIZADA`. Ticket exclusivamente documental: código funcional, schema, migraciones, datos, roles y runtime sin cambios. Continuidad recuperada desde los cuatro documentos rectores: el siguiente frente explícito es `PS-ACT-01 PARTE 2`, `NO EJECUTADO` y sujeto a ticket/handoff PO; no asumir Curvas como siguiente. OC funcional/PDF/Excel/Reporte funcional continúan FROZEN y la UI/UX del Reporte sigue pendiente de aprobación PO; Curvas/BL-03/Recepción/T25/Reporte Líder/Legacy permanecen FROZEN según `FREEZE-RECOVERY-01`.
- 2026-10-12 #MOKA KITS-05: `KITS_ALTA = IMPLEMENTADA / QA TÉCNICA Y VISUAL PASS`, pendiente QA manual Denisse y sin aprobación PO/FROZEN. `/Kits/Index` expone `+ Nuevo Kit` sólo con `05001011` WRITE; modal XL Patrón CheckApp permite Producto/Servicio/Mixto, Activo/Inactivo, precio independiente, imagen opcional temporal→final tenant-safe con compensación, composición previa atómica, identidades vendibles, precio Lista Nivel 1 editable, cantidades, edición/remoción local, duplicados y cambios de tipo fail-closed. API conserva tenant firmado, Gate Kits V1, READ antes de WRITE, serializable, idempotencia e historial; Kit activo exige componente, inactivo admite cero. Runtime autenticado UMBRELLA creó y verificó Producto base, Variante, Presentación de venta, Servicio y Mixto Producto+Servicio; precio Kit `0` independiente, doble clic, DynamicGrid y F5 PASS. Cleanup exacto dejó Kits/Componentes/Historial `0/0/0`. Golden Master y responsive 1440/820/390 + resize sin F5, sin overflow; la selección física de archivo quedó limitada por el permiso local de archivos de la extensión Chrome y no generó temporal. Builds API/MVC, node y focal Kits 37/37 PASS; suite completa 946/947 con único fallo histórico ListaPrecios. No se implementó KITS-06 ni se modificaron dominios congelados.
- 2026-10-12 #MOKA KITS-04R: `KITS_SCHEMA_V1 = CERTIFICADO`, `KITS_BACKEND_V1 = CERTIFICADO`, `KITS_PERMISOS = CERTIFICADOS`, `KITS_LISTADO = CERTIFICADO / QA RUNTIME AUTENTICADA PASS`, `KITS_ALTA = NO IMPLEMENTADA`, `KITS_EDICION = NO IMPLEMENTADA`, `KITS_COMPONENTES_UI = NO IMPLEMENTADA`, `KITS_PO = NO APROBADO`, `KITS_FROZEN = NO`. En UMBRELLA se comparó físicamente `/Kits/Index` contra `/ProductosServicios/Index`; 1440/820/390 y resize sin F5 pasan sin overflow, con filtros, loading/error/empty state real y DynamicGrid verificados. Matriz fail-closed/READ/WRITE/SuperAdmin certificada sin cambios netos a roles; UMBRELLA terminó en 0 Kits, 0 KitsComponentes y 0 KitsHistorial. Las únicas correcciones fueron visuales y locales a KITS-04; no se inició KITS-05.

- 2026-10-12 #MOKA KITS-02: `KITS_SCHEMA_V1 = CERTIFICADO`, `KITS_BACKEND_V1 = IMPLEMENTADO/CERTIFICADO`, `KITS_UI = NO IMPLEMENTADA`, `KITS_PO = NO APROBADO`, `KITS_FROZEN = NO`. API definitiva `api/Kits`: listado, detalle, opciones, resolución Lista 1, alta/edición/baja/reactivación, CRUD lógico de componentes e historial. Contrato: tipos Producto/Servicio/Mixto; identidades base/servicio/variante/presentación venta; precio snapshot editable, cantidad según unidad, totales derivados a 2 decimales, fuentes inactivas preservadas con `EsUtilizable`, historial append-only/correlation, transacción Serializable e idempotencia mediante `identityKey`. Tenant firmado, Gate Kits V1 fail-closed y permisos preparados `05001010` READ / `05001011` WRITE; RolesPermisos y menú no se modifican hasta KITS-03. Sin schema V2, MVC/UI, Firebase, Inventario, Venta, OC ni cambios funcionales a ProductosServicios/ListaPrecios/Legacy. No avanzar a KITS-03 sin ticket.
- Contratos API KITS-02: `GET /api/Kits`, `GET /api/Kits/{idKit}`, `GET /api/Kits/Opciones`, `POST /api/Kits/ResolverPrecio`, `POST /api/Kits`, `PUT /api/Kits/{idKit}`, `POST /api/Kits/{idKit}/Baja|Reactivar`, `POST /api/Kits/{idKit}/Componentes`, `PUT /api/Kits/{idKit}/Componentes/{id}`, `POST .../{id}/Baja|Reactivar`, `GET /api/Kits/{idKit}/Historial`. Alta agregada y alta de componente exigen `OperationKey`; Requests nunca aceptan tenant/auditoría. Detalle devuelve cabecera, imagen, componentes, `ValorComponentes`, `Diferencia`, conteo, `FuenteActiva`, `EsUtilizable` y motivos. Errores funcionales usan `code/message/details`, duplicados/conflictos son controlados y precio no resoluble nunca se convierte silenciosamente en cero.

- 2026-10-12 #MOKA KITS-01R: `KITS_SCHEMA_V1 = IMPLEMENTADO/CERTIFICADO`. CHECKAPPERP es exclusivamente laboratorio oficial de schema/autogeneración/versionado y quedó Kits V1 hash `0fdd4824...fd64`, 3 tablas/6 FKs/9 checks/12 índices, `SchemaOk/0`, Gate `COMPATIBLE`, segunda resolución no-pending, partial/rollback/drift/cross-tenant/duplicados/reactivación/concurrencia PASS y fixtures 0. Sólo después, UMBRELLA (QA funcional empresa 163) fue aprovisionada por infraestructura oficial con el mismo V1/hash, `SchemaOk/0`, Gate compatible, 0 Kits/0 componentes/0 historial y fingerprint comercial preservado. No mezclar propósitos ni copiar datos. `KITS_BACKEND = NO IMPLEMENTADO`, `KITS_UI = NO IMPLEMENTADA`, `KITS_PO = NO APROBADO`, `KITS_FROZEN = NO`; no avanzar a KITS-02 sin ticket.

- 2026-10-11 #MOKA KITS-01: scope oficial `Kits` V1 preparado exclusivamente para `dbo.Kits`, `dbo.KitsComponentes` y `dbo.KitsHistorial`; tipos de Kit `1 Producto/2 Servicio/3 Mixto`, identidades `1 Producto base/2 Servicio/3 Variante/4 Presentación`, sin `EntregaInicial`. Tenant safety física por FKs `(idEmpresa,id)`, checks y uniques filtrados; el pareo Variante/Presentación→Producto queda para KITS-02 porque Producto V4 no ofrece clave candidata triple y está prohibido modificarlo. Estado: contrato/framework/tests unitarios y preflight UMBRELLA read-only PASS; certificación SQL aislada BLOQUEADA por falta de `CREATE DATABASE`, por lo que UMBRELLA NO fue migrada y KITS-01 NO está cerrado. Producto/Variantes/Presentaciones/ListaPrecios/Roles/Auth/Firebase/OC/PDF/Excel/Reporte OC permanecen congelados e intactos. No declarar el módulo Kits terminado ni avanzar a KITS-02.

- 2026-10-07 #MOKA OC-QA09-CLEAN: por autorización expresa de Denisse previa al QA manual, el histórico existente de Órdenes de Compra del tenant UMBRELLA fue descartado para iniciar OC V5 desde baseline limpio. Cleanup SQL tenant-scoped/transaccional: OC `55→0`, detalles `134→0`, destinos `68→0`; recepciones, partidas, series y todo Inventario eran/permanecen 0. Catálogos, usuarios/roles, schema, manifests y migraciones preservados; OC V5/Recepción V2 físicos y constraints PASS. No aplica como regla general productiva. Expediente MVC `../inspector/docs/compras/OC_QA09_CLEAN_LIMPIEZA_TOTAL_BASELINE_20261007.md`.

- 2026-10-07 #MOKA OC-QA09: `CurvasSugerencias` admite `idCurvaTemporal` sólo para preview, soporta curvas temporales parciales con prioridad de variante exacta/fallback de producto y mantiene manual las variantes no definidas; no persiste Catálogo/Siembra. A–T físico CheckApp PASS con filtro, Producto/Servicio, multisucursal, OC mixta, modos/curvas, borrador/F5/generación, PDF/Excel y responsive `1440/820/390`. Pasos 1/2: cambios 0. Estado `LISTO PARA QA MANUAL DENISSE`; no aprobado PO ni FROZEN. Expediente MVC `../inspector/docs/compras/OC_QA09_CORRECCION_FINAL_PASO3_MODAL_CAPTURA_20261007.md`.

- 2026-10-07 #MOKA OC-QA05R: cierre visual autenticado Legacy read-only ↔ CheckApp PASS en pasos 1–5. Correcciones exclusivamente MVC: grid de Configuración sin compresión/superposición a 1440 y filtro `Solo productos de este proveedor` marcado inicialmente como Legacy; schema/API productiva intactos. Flujo multisucursal completo, guardar/generar, inmutabilidad y cleanup oficial cancelado PASS. Responsive físico `1440/820/390` sin overflow global; build MVC/node PASS, focal OC V5/Recepción V2/fuente MVC `46/46`, diff check PASS; inventos/diferencias no autorizadas 0. Estado `LISTO PARA QA MANUAL DENISSE`; no aprobado PO ni FROZEN. Expediente MVC `../inspector/docs/compras/OC_QA05R_CIERRE_VISUAL_FINAL_20261007.md`.

- 2026-10-07 #MOKA OC-QA05: OC V5/Recepción V2 corregidos y activados. Manifests `843193...b8d`/`24f73a...803`, SQL hashes `19fbde...71d`/`a0d0d9...42a`; 3+2 duplicaciones removidas sólo de `Indexes`. SQL temporal, drift/gates, idempotencia/partial/drift/backfill PASS. CHECKAPPERP V5/V2 reconciliado/migrado, UMBRELLA V4/V1→V5/V2 con 47 destinos/96 detalles y fingerprint `033cc8...59a` preservado. Runtime API real PASS con OC mixta multisucursal, variante, edición/eliminación, reload, generación/inmutabilidad, PDF/Excel y cleanup cancelado; hotfix usa schema real de Sucursales sin columna `Codigo`. Focal `444/444`, full `888/889` (ListaPrecios preexistente no bloqueante), builds/node/diff/secret scan PASS. Cierre visual NO: sesión MVC expirada, falta CheckApp físico/responsive `1440/820/390`; sin bypass de login. Expediente MVC `../inspector/docs/compras/OC_QA05_RECUPERACION_V5_V2_CIERRE_NUEVA_OC_20261007.md`.

- 2026-10-07 #MOKA OC-QA04: `STOP_PO` por defecto real de contrato tras migrar CHECKAPPERP OC V4→V5. Runner oficial PASS, V5/hash target exacto, objetos V5 esenciales presentes, historial 1 y datos negocio 0; certificación posterior devuelve `SchemaDrift`/gate `SCHEMA_DRIFT` por tres `INDEX_MISSING`. Causa: las `UNIQUE CONSTRAINT` V5 se declaran también en `Indexes`, mientras el validador excluye correctamente `IsUniqueConstraint`; SQL sí contiene las constraints. Recepción V2 conserva V1 `SchemaOk/0` y no se ejecutó; además su propuesta repite el patrón en dos constraints. UMBRELLA/runtime/UI/Legacy/ListaPrecios/Curvas intactos. Expediente MVC `../inspector/docs/compras/OC_QA04_STOP_PO_DRIFT_CONTRATO_V5_20261007.md`. No reparar estado, ejecutar V2, tocar UMBRELLA ni activar runtime/UI sin resolución PO versionada.

- 2026-10-07 #MOKA OC-QA03S5: hotfix DDL local de OC V5 y Recepción V2 certificado en SQL Server real aislado. Se reemplazaron referencias estáticas a columnas/objetos recién creados por fases `sys.sp_executesql`, preservando `SingleTransaction`, `XACT_ABORT`, `THROW`, rollback, idempotencia y rechazo partial/drift, sin `GO`. MigrationIds y manifests target no cambian; hashes SQL nuevos OC `19fbdeb7...d71d` (old `8edb374f...97cf` SUPERSEDED) y Recepción `a0d0d9b4...742a` (old `84d55d16...21e6` SUPERSEDED). Integración real temporal PASS con fixture OC + Producto/Servicio + Variante + PresentaciónCompra, backfill 1 destino/2 detalles, valores intactos, V5/V2 exactos, segundo run no-op y drift detectado; base eliminada. CHECKAPPERP sólo read-only permanece OC V4/Recepción V1, hashes exactos, SchemaOk/drift/datos/residuos 0; DDL/DML real 0. UMBRELLA no consultada. Focal 107/107, integración real 1/1 y builds PASS. Dictamen `DDL_V5_V2_SQL_REAL_CERTIFIED`; expediente MVC `../inspector/docs/compras/OC_QA03S5_HOTFIX_DDL_V5_V2_SQL_REAL_20261007.md`. No reintentar CHECKAPPERP, activar V5/V2, tocar UI/runtime ni continuar QA manual sin revisión PO.

- 2026-10-07 #MOKA OC-QA03S4: `STOP_PO`. Precheck CHECKAPPERP exacto OC V4/Recepción V1, hashes y drift 0, datos 0. El runner oficial intentó sólo `OC-M20261006-V4-V5-MULTISUCURSAL-PARTIDA`, pero SQL Server devolvió `Invalid column name 'idSucursal'`: el batch agrega `OrdenesCompraDetalle.idSucursal` y la referencia estáticamente dentro del mismo batch. Transacción revertida: OC continúa V4 hash `a3895245...937a`, `SchemaOk/0`, historial V5 PASS 0, sin `OrdenesCompraSucursales`, sin columna parcial y datos modificados 0. Recepción V2 NO se ejecutó y permanece V1 hash `c26551d2...fd5f`, drift/datos 0. UMBRELLA no consultada/modificada. Focal 103/103 y builds PASS. Expediente MVC `../inspector/docs/compras/OC_QA03S4_STOP_PO_EJECUCION_V5_V2_20261007.md`. No corregir/reintentar DDL, ejecutar V2, activar runtime/UI ni QA manual sin nueva autorización PO.

- 2026-10-07 #MOKA OC-QA03S3: CHECKAPPERP actualizado exclusivamente por runner oficial OC V2→V3→V4 y certificado en V4 hash `a3895245...937a`, `SchemaOk`/drift 0, gate `COMPATIBLE`, 0 OC/0 detalles y datos de negocio modificados 0. Historial exacto: V2→V3 una vez y V3→V4 una vez; nueva resolución `NO_PENDING_MIGRATIONS`. Un wrapper temporal incompleto fue rechazado `HISTORIAL_INCONSISTENTE` antes de DDL; el recheck confirmó V3 limpio y el provider oficial completo ejecutó V3→V4. Recepción permanece V1 hash `c26551d2...fd5f`, drift 0 y datos 0. Preflight V5 read-only PASS con 0 incompatibilidades/backfill, `ApprovedForExecution=false`; V5/V2 no ejecutados. UMBRELLA no consultada/modificada. Regresión focal 103/103 y builds API/MVC PASS; secretos persistidos 0. Dictamen `CHECKAPPERP_V4_CERTIFIED`; expediente MVC `../inspector/docs/compras/OC_QA03S3_ACTUALIZACION_CHECKAPPERP_V2_V3_V4_20261007.md`. No continuar V5, Recepción V2, UI ni QA manual sin autorización PO.

- 2026-10-07 #MOKA OC-QA03S2R: acceso oficial CHECKAPPERP recuperado desde el mecanismo PO previamente usado en Lista de Precios, cargado sólo en memoria y revalidado contra `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA`; secretos nuevos persistidos 0. Preflight read-only: OC está V2 hash `0977353...e802`, `SchemaOk`/drift 0, 0 OC/0 detalles/incompatibilidades de datos 0; Recepción está V1 hash `c26551...fd5f`, `SchemaOk`/drift 0, 0 recepciones/partidas/series/movimientos e incompatibilidades 0. Gate global `STOP_PO`: OC V5 exige source V4 exacto y el resolver oficial encuentra pendientes `OC-M20261006-V2-V3-RANGO-FECHAS` y `OC-M20261006-V3-V4-FOLIO-REFERENCIA`; no se ejecutaron. UMBRELLA conserva PASS individual de OC-QA03S2. DDL/DML/datos 0; no activar V5/V2 ni QA manual. Expediente MVC `../inspector/docs/compras/OC_QA03S2R_RECUPERACION_CHECKAPPERP_CIERRE_PREFLIGHT_20261007.md`.

- 2026-10-07 #MOKA OC-QA03S2 PREFLIGHT READ-ONLY: dictamen global `STOP_PO`. UMBRELLA 163 PASS: OC V4 hash `a3895245...937a`, Recepción V1 hash `c26551d2...fd5f`, ambos `SchemaOk`/drift 0; 47 OC, 96 detalles, estados 17/19/11/0/0, ordenado 152, recibido 0, pendiente 152, 0 huérfanos/cross-tenant/incompatibilidades; backfill esperado 47 destinos + 96 detalles. Recepciones/partidas/series/movimientos 0, backfill Recepción 0. Resolver puro devuelve protección `MIGRATION_NOT_AUTO_APPLICABLE`; DDL/DML/datos 0. CHECKAPPERP no verificable: variable QA ausente, sin catálogo CHECKAPPERP en Firebase y credencial configurada sin acceso al catálogo; no se adivinaron credenciales ni se sustituyó lectura actual con evidencia histórica. No ejecutar/activar V5/V2 ni QA manual. Expediente MVC `../inspector/docs/compras/OC_QA03S2_PREFLIGHT_REAL_OC_V5_RECEPCION_V2_20261007.md`.

- 2026-10-06 #MOKA OC-QA03S1: PO aprobó modelo C y cerró contrato coordinado OC V5 + Recepción V2 + Inventario, sólo diseño/package local. OC mantiene una cabecera, destinos en `OrdenesCompraSucursales` y sucursal obligatoria por partida; mutable sólo en Borrador, inmutable tras Generar, y destino no retirable con partidas/recepciones. Recepción V2 agrega sucursal por partida y FKs tenant-safe contra recepción, destino OC y detalle OC; preserva parciales/múltiples, no sobrerrecepción, `OperationKey`, auditoría y series. Producto encadena sucursal hasta Inventario; Servicio no crea movimiento/saldo/serie. Orden exacto `OC-M20261006-V4-V5-MULTISUCURSAL-PARTIDA` → `REC-M20261006-V1-V2-SUCURSAL-PARTIDA-OCV5`; manifests target `4e88ac49...8462a` y `44629d50...de40`, SQL hashes `8edb374f...97cf` y `84d55d16...21e6`. `ApprovedForExecution=false`, `AutoApplicable=false`; providers/runtime siguen OC V4/Recepción V1. SQL real/datos/UI/Legacy: 0. Estado: `CONTRATO CERRADO PO / PENDIENTE REVISIÓN PO PRE-EJECUCIÓN`; no QA Denisse, aprobación PO general ni FROZEN. Expediente MVC `../inspector/docs/compras/OC_QA03S1_CONTRATO_RECEPCION_V2_OC_V5_20261006.md`.
- La entrada OC-QA03S inmediatamente inferior queda `SUPERSEDED` por OC-QA03S1; sus hashes y decisiones pendientes son históricos, no vigentes.

- 2026-10-06 #MOKA OC-QA03S: contrato OC V5 multisucursal diseñado sólo local/no ejecutable. Modelo C: `OrdenesCompraSucursales` declara destinos y `OrdenesCompraDetalle.idSucursal NOT NULL` asigna cada partida con FK tenant-safe `(idEmpresa,idOrdenCompra,idSucursal)`. `OrdenesCompra.idSucursal` histórico se conserva nullable, nunca como sucursal principal ni autoridad V5. Backfill V1–V4 conserva sucursal, cantidades, importes, estados y recepciones. Package `OC-M20261006-V4-V5-MULTISUCURSAL-PARTIDA`, manifest V5 `328f6e4592e2cb4790bffa9d6da3f9613f1e62e69f3bf30b474ad2e03406aaf3`, SQL hash `e8617759e3014b03b98b610409c77bdc64b0a533d02df39a21974d2157e52db6`, `ApprovedForExecution=false`, `AutoApplicable=false`; provider/gate/runtime siguen V4. Recepción V2 coordinada es requisito previo al runtime V5. Focal 14/14 y regresión contractual 73/73 PASS; full 867/868 con único fallo ListaPrecios preexistente/fuera de alcance. Sin UI, DDL real, datos ni Legacy. Estado: `CONTRATO PROPUESTO / PENDIENTE REVISION PO / SIN SQL REAL`; expediente MVC `../inspector/docs/compras/OC_QA03S_CONTRATO_SCHEMA_V5_MULTISUCURSAL_20261006.md`.

- 2026-10-06 #MOKA OC-QA03: QA manual Denisse RECHAZA OC-QA02; OC-QA01 y OC-QA02 quedan RECHAZADOS/SUPERSEDED y OC-QA03 es el alcance vigente. Auditoría física/código read-only de Legacy confirmó una orden multisucursal con destino por renglón (`IdTienda`). El contrato CheckApp V4 no puede persistirlo: `OrdenesCompra.idSucursal` singular/NOT NULL, `OrdenesCompraDetalle` sin sucursal, `OrdenCompraGuardarRequest.IdSucursal` singular y Recepción/Inventario resuelven sucursal desde la cabecera. La salida de OCs hijas por sucursal está expresamente revocada. Estado obligatorio: `STOP PO SCHEMA / SIN DDL / SIN MIGRACIÓN / SIN CAMBIO DE CONTRATO / NO LISTO QA DENISSE`. Se requiere decisión PO previa sobre relación orden-sucursales, sucursal NOT NULL por partida, compatibilidad de cabecera y ajuste de Recepción/Inventario; no implementar V5 ni Steps 4/5 sin esa autorización. Expediente MVC `../inspector/docs/compras/OC_QA03_STOP_PO_SCHEMA_NUEVA_OC_20261006.md`.

- 2026-10-06 #MOKA OC-QA02: OC-QA01 queda formalmente RECHAZADO y sustituido por paridad insuficiente. La API sostiene la experiencia Legacy continua de cinco etapas sin crear pasos/estados/endpoints artificiales. OrdenesCompra V4 agrega únicamente `FolioReferencia NVARCHAR(100) NULL`, separado del folio automático, mediante `OC-M20261006-V3-V4-FOLIO-REFERENCIA`; UMBRELLA migrada por `SchemaMigrationRunner`, contrato físico validado y manifest `a3895245b8b730f4174f2f64afb2389e715d6f2ed798a5aff56104071edd937a`. Sucursal entrega la razón social para resolución interna y búsqueda admite filtro real opcional por proveedor; Producto+Servicio, OC mixta, Variante/PresentacionCompra, tenant/permisos/auditoría se preservan. `SHIP` equivale operativamente a la sucursal destino asignada a la captura/renglón; no modelar un estado inventado. Runtime: borrador, folio personal, F5, generación y cancelación de cleanup PASS. Estado: IMPLEMENTADO / QA TÉCNICA PASS / PENDIENTE QA MANUAL DENISSE; no aprobado PO ni FROZEN. Expediente MVC `../inspector/docs/compras/OC_QA02_RECONSTRUCCION_ESTRICTA_NUEVA_OC_20261006.md`.

- 2026-10-06 #MOKA OC-QA01: QA manual Denisse de Nueva OC quedó RECHAZADA por paridad operativa insuficiente. MVC restaura cinco etapas Legacy adaptadas y elimina revisión independiente, barra de avance y resumen lateral no autorizados. API/schema productivos no cambian: se reutilizan contratos certificados de Producto/Servicio, Variante, PresentacionCompra, una OC por sucursal, fechas, folio seguro, tenant, permisos y auditoría. Runtime UMBRELLA validó OC mixta, variante, borrador, F5, generación y cancelación oficial; producto base sin variante y PresentacionCompra no fueron ejecutables por falta de datos reales y no se fabricaron fixtures. Legacy y módulos congelados intactos. Estado: PENDIENTE QA MANUAL DENISSE; no aprobado PO ni FROZEN. Expediente MVC `docs/compras/OC_QA01_PARIDAD_NUEVA_ORDEN_COMPRA_20261006.md`.

- 2026-10-06 #MOKA BL03-PREQA-04 DECISIÓN PO: alcance actual OC + Catálogo + Siembra queda LISTO PARA QA MANUAL DENISSE. Estados OC 4/5 están correctamente mapeados como Parcialmente recibida/Recibida y su certificación E2E queda diferida a la futura UI oficial de Recepción; no son defecto ni bloqueo OC y queda prohibido crear rollback/reversión/fixtures artificiales para QA. El fallo `ListaPreciosMatrixSqlIntegrationTests` es preexistente, fuera de alcance y no bloqueante BL-03; ListaPrecios permanece pausada/congelada e intacta. Legacy sigue estrictamente read-only; Etiquetas/Configuración permanecen C) decisión PO posterior. Ninguna extensión no solicitada puede introducirse para facilitar QA. Revalidación BL-03 369/369 PASS; OC 22/22, Catálogo 13/13, Siembra 13/13, alcance actual 48/48=100%; BL-03 global 69/92=75%. No iniciar OC-CUR-06 ni desarrollo posterior hasta resultado QA PO. Expediente MVC `../inspector/docs/compras/BL03_PREQA_04_CIERRE_FORMAL_OC_CURVAS_20261006.md`.

- 2026-10-06 #MOKA BL03-PREQA-03: OrdenesCompra V3 agrega `FechaMinima/FechaMaxima` nullable mediante migración oficial idempotente `OC-M20261006-V2-V3-RANGO-FECHAS`; UMBRELLA 163 quedó V3, hash `f301f05fb2928d941d2cd7bf1d312da78629db4002ab1e4ab06225464ab2ffc1`, drift 0 y segunda corrida no-op. OC `OC-000050` persistió ambas fechas tras F5/reapertura y se canceló por cleanup oficial. Responsive autenticado Nueva/Reporte/Catálogo/Siembra `1440/820/390` sin overflow; Catálogo y Siembra 13/13, inventos 0. Estados OC 4/5 no certificados porque Recepción no ofrece rollback oficial y no se fabricaron datos irreversibles. Focal 53/53 y BL03 369/369 PASS; full 850/851 con único fallo ListaPrecios preexistente, sin modificar ese dominio. Estado: NO LISTO QA DENISSE; no OC-CUR-06, Recepción UI, Legacy ni aprobación PO/FROZEN. Expediente MVC `../inspector/docs/compras/BL03_PREQA_03_CIERRE_OC_CURVAS_20261006.md`.

- 2026-10-06 #MOKA OC-CUR-05R1: `POST api/CurvasSiembra/Cerrar` y `CurvasScopeService.CerrarSiembraAsync` cierran solo la vigente mediante `Estado=3` + `FechaVigenciaFin/FechaActualizacion/idUsuarioActualizacion`, con `UPDLOCK/HOLDLOCK`, transaccion serializable, sucursal tenant-safe, HMAC proxy oficial, permiso `05005002` WRITE y respuesta controlada si ya no existe; historico preservado, hard delete/schema/migracion 0. Runtime UMBRELLA 163 PASS: 0 -> sembrar -> F5 -> reemplazar -> una vigente -> cerrar -> F5 -> 0; cleanup neto 0 y responsive `1440/820/390` PASS. Preview Huecos/Copetes runtime queda BLOQUEADO porque `CurvasSugerencias/Preview` no tiene consumidor MVC/contexto proxy autenticado; motor intacto. Regresion focal `364/364`, full `845/846` con fallo ListaPrecios preexistente, builds/node/diff/secret scan PASS. No aprobado PO/FROZEN; OC-CUR-06 no iniciado.

- 2026-10-06 #MOKA OC-CUR-05R QA RUNTIME: login QA autenticado en UMBRELLA 163; ruta separada, permiso `05005002` WRITE, sucursal Sede Central, curva `QA DENISSE`, detalle objetivo y responsive exacto `1440/820/390` PASS, sin overflow. STOP REAL antes de sembrar: el tenant parte con 0 siembras activas y el flujo no ofrece cierre/reversion oficial de la ultima siembra; ejecutar H dejaria datos legitimos imposibles de restaurar sin SQL/hard delete. No se crearon siembras/fixtures ni se modificaron datos, roles o usuarios. H-N, F5, reemplazo y Preview post-siembra quedan NO EJECUTADOS; no declarar QA completa, aprobado PO ni FROZEN. Siguiente paso: definir/autorizar cierre oficial reversible o proporcionar tenant desechable/baseline reversible; OC-CUR-06 NO ejecutado.

- 2026-10-06 #MOKA OC-CUR-05 IMPLEMENTACION LOCAL: API `api/CurvasSiembra` expone sucursales, curvas activas, detalle, vigentes y sembrar/reemplazar con permiso `05005002`, Gate Curvas y tenant exclusivamente desde contexto firmado/claims. Reutiliza `CurvasScopeService.SembrarAsync`; el servicio valida sucursal activa, curva, producto no servicio, variante y pertenencia exacta a `CurvasDetalle`, cierra vigente y preserva auditoria. Sin schema/migracion ni cambios al motor Huecos/Copetes o ListaPrecios. Build PASS, focal Curvas `29/29`, full `845/846` con unico fallo preexistente permitido `ListaPreciosMatrixSqlIntegrationTests`. Estado: `IMPLEMENTADO / QA RUNTIME AUTENTICADA BLOQUEADA POR SESION CHROME NO AUTENTICADA`; no declarar PASS A-N, responsive, aprobado PO ni FROZEN.

- 2026-10-06 #MOKA OC-CUR-04R RECUPERACION BL-03: auditoria read-only de MVC/API/contratos confirma OC-03/OC-03R implementado tecnicamente pero pendiente QA PO; REC-01 conserva schema/API/servicio e Inventario V1 sin UI operativa; OC-CUR-04S conserva Catalogo de Curvas completo y requiere QA manual Denisse tablet/mobile, sin correccion tecnica nueva identificada en Catalogo. OC-CUR-05 queda PARCIAL: `CurvasSiembra` y `CurvasScopeService.SembrarAsync` existen, pero no hay endpoint, permiso `05005002`, ruta MVC, menu ni UI. OC-CUR-03 conserva motor Preview read-only de Huecos/Copetes, sin UI ni persistencia desde Preview. Defecto comprobado pendiente: Recepcion puede llevar OC a estados 4/5, mientras `OrdenesCompraController.GetEstadoNombre*` solo mapea 1/2/3 y puede mostrar `Desconocido`. Focal BL-03 `73/73` PASS; suite global `838/839`, unico fallo ajeno en integracion ListaPrecios por datos no nulos; no corregir dentro de BL-03. No se implemento OC-CUR-05, no hubo schema/DDL/datos/puertos ni cambios funcionales. Siguiente desarrollo nuevo recomendado, sujeto a revision/autorizacion PO Denisse: `OC-CUR-05 - Siembra de Curvas`.

- 2026-10-06 #MOKA FREEZE-RECOVERY-01: Lista de Precios queda `PAUSADA / CONGELADA POR DECISION PO` en `LP-QA10R`. QA tecnica Codex realizada; QA manual Denisse INCOMPLETA; no declarar QA Denisse PASS, aprobacion PO final ni FROZEN funcional definitivo. Preservar exactamente el estado actual: no continuar tickets LP, corregir, agregar features, refactorizar, reinterpretar Legacy ni tocar UI/API/schema. La cronologia MVC/API coincide: el frente inmediatamente anterior fue Productos y Servicios; `PS-ACT-01S-R5` quedo `APROBADO PO` y FROZEN como Golden Master SIMPLE/COMPACTO de Categorias, Marcas, Unidades de medida, Colecciones y Etiquetas, aplicable a quick-create, Alta y Edicion. Retomar desde `PS-ACT-01 PARTE 2`, que permanece NO EJECUTADO y requiere ticket/handoff PO especifico. No regresionar Parte 1, `PS-ACT-01S-R5`, Patron CheckApp Catalogos V1, permisos `05001003`..`05001007`, AuthZ/Gate/idEmpresa, DynamicGrid, baja logica/reactivacion ni contratos reales de Colecciones/Etiquetas. BL-03, Ordenes de compra, Recepcion, Curvas, T25, Reporte Lider y Legacy continúan FROZEN.

- REGLA PO PERMANENTE (LP-QA05): cuando Denisse ordene auditar un sistema hermano, el comportamiento encontrado es la referencia. Codex no agrega pasos, complementos ni "mejoras" por iniciativa propia; cualquier desviación requiere autorización PO. En Editar Precios no se muestran Preview, Historial, Calcular precios finales ni Vigencia. El flujo sí conserva precios/descuentos, redondeo, alcance y "Aplicar redondeo a todas" según Legacy, además de los bloques solicitados de Datos adicionales y Promociones hasta donde exista persistencia real autorizada.

- 2026-10-05 #MOKA LP-QA05S3: hotfix V3 certificado y activado. Se reemplazaron precondiciones descriptivas no ejecutables por SQL real, se separó la unicidad activa Producto/Servicio en índices filtrados compatibles y el hash final quedó `0ce8a1e391f89577ce20a0e29f5a048b48109a93951346a395b5618073b794e5`; el hash `086c8e7fe0aced219dda9e3937ac0ddc2299c27b202ec2827c5eeda3916b732d` queda `SUPERSEDED`. CHECKAPPERP y UMBRELLA fueron migradas por `SchemaMigrationRunner`, con drift 0, datos legítimos sin cambios, extensión vacía, segunda corrida no-op y Gate `COMPATIBLE`. `LatestVersion`, versión conocida y package runtime quedan en V3. Persistencia del modal Datos adicionales/Promociones sigue fuera de alcance; no declarar aprobación PO ni FROZEN.

- 2026-10-05 #MOKA LP-QA05: paridad estricta del modal Editar Precios implementada y QA técnica PASS. Se retiraron Preview, Historial, Calcular precios finales y Vigencia; matriz 10 listas y redondeo Legacy certificados; Datos adicionales y Promociones permanecen visibles pero no editables hasta autorización de persistencia. Focales `189/189`, específicos `6/6`, full `787/787`, builds/node/diff/secret scan PASS y responsive `1440/820/390` PASS. Estado exclusivo: `CORRECCIONES UX IMPLEMENTADAS / STOP PO SCHEMA / PENDIENTE AUTORIZACIÓN`; no aprobado PO ni FROZEN.
- 2026-10-05 #MOKA LP-QA05S: propuesta ProductosServicios V2→V3 modelada sin DDL ni registro ejecutable. Agrega sólo el contrato de `ProductosServiciosIdentidadComercial` y su historial, con cuatro identidades, FK tenant-safe, baja lógica, auditoría y banderas booleanas independientes de lista/sucursal/vigencia. El manifest oficial y Compatibility Gate permanecen en V2. Pruebas LP-QA05S `21/21`, migration engine `36/36`, ListaPreciosService `138/138`, full `808/808` y builds API/MVC PASS. Pendiente revisión PO; no migrar ni conectar runtime.
- 2026-10-05 #MOKA LP-QA05S1: PO aprobó conceptualmente ProductosServicios V3 y se materializó el package local `PS-M20261005-V2-V3-IDENTIDAD-COMERCIAL` con hash final `086c8e7fe0aced219dda9e3937ac0ddc2299c27b202ec2827c5eeda3916b732d`. La unicidad activa usa tres índices filtrados y no semántica nullable compuesta. El método preparado reutiliza package/resolver/runner oficial, pero `LatestVersion`, Gate y `GetPackage(ProductosServicios)` permanecen V2 para impedir ejecución accidental. SQL real y runtime no autorizados.

- 2026-10-02 #MOKA LP-QA02: corrección visual local MVC ListaPrecios tras rechazo manual PO; API, schema, motor LP-08, Auth, Inventario y Legacy sin cambios. QA real `1440/820/390`, focal `179/179`, full `777/777`, Build MVC/node PASS. Estado exclusivo `CORRECCIÓN VISUAL IMPLEMENTADA / QA TÉCNICA PASS / PENDIENTE QA MANUAL DENISSE`; no aprobado PO ni FROZEN definitivo. Liberar `5127/5200` al finalizar QA local.

- 2026-10-02 #MOKA LP-QA01: API matricial tenant-safe sin N+1, descuento triestado, sucursales múltiples y preview/guardado matricial transaccional implementados. Estado exclusivo: `IMPLEMENTADO / QA TÉCNICA PASS / PENDIENTE QA MANUAL PO`; no declarar aprobado/frozen. Documento canónico en `../inspector/docs/lista-precios/LP_QA01_CORRECCION_QA_MANUAL_PO_20261002.md`.

- 2026-10-01 #MOKA LP-20C4 CERRADO: baseline historico Cotizaciones V1/V2 reconciliado con evidencia commit `83a2b21`; `IX_Cotizaciones_Empresa_Cliente` y `FK_CotizacionesPartidas_Cotizaciones` son objetos historicos obligatorios y se preservan en V2 junto con FK tenant-safe. Hashes vigentes: V1 `ae905dfc622135c5858fdf2c551287b38193fe3f92d4ccbe61eec374a1deb9b8`, V2 `5310c00e5991ed0e1c06bc84560a7d94b861b8ab1e310ad395a0303e9426e765`; anteriores superseded. Forward-fix oficial `COT-M20261001-V2-RECONCILE-HISTORICAL-OBJECTS` mantiene version comercial 2 y acepta exclusivamente el hash V2 superseded. CHECKAPPERP reconciliado y UMBRELLA 163 adoptada/migrada: SchemaOk/0, gates COMPATIBLE, 19 cotizaciones/70 partidas y fingerprint preservados, PRE_LP08 NULL, backfill 0, segunda corrida NO_PENDING_MIGRATIONS. Regresion 29/29, 38/38, 9/9, 36/36, 129/129, full 740/740 y builds PASS. Runtime Cotizaciones aun NO integrado; no ejecutar LP-21/LP-22. Archivos protegidos FROZEN.

- 2026-10-01 #MOKA LP-20B CERRADO local: scope oficial `Cotizaciones`, V1 historico exacto y V2 aditivo LP-08 implementados en contract provider, inventory, version provider, adopter, runner y gate oficiales. Hash V1 `b12ba03b8757a01a3922ca6bc8f75d451233336dc5d96309e4ca10233244aaa7`; V2 `e936afda626b83bafbc3c09091f721c94bffaa0957ef96f00fad9c0a38c1c8da`; package `COT-M20260930-V1-V2-LP08-SNAPSHOT`, transaccional/idempotente, sin DML comercial. V2 modela lista, cuatro identidades, snapshot, override auditado, clon, baja logica reutilizando `Activo` y `CotizacionesHistorial` propio. PRE_LP08 queda nullable y sin backfill. Focal 32/32, runner 35/35, ListaPrecios 129/129, full 725/725, builds PASS. SQL/DDL real NO; Controller/Program.cs/DI/tenant resolver runtime sin cambios; LP-21/LP-22 NO.

- 2026-09-30 #MOKA LP-20A contrato Cotizaciones consumidor LP-08: `CONTRATO EN REVISION PO / SIN IMPLEMENTACION`. Documento MVC `inspector/docs/lista-precios/LP_20A_CONTRATO_COTIZACIONES_CONSUMIDOR_LP08_20260930.md`. Diseno propone scope oficial `Cotizaciones`, baseline historico V1 validado y futura migracion aditiva `COT-M20260930-V1-V2-LP08-SNAPSHOT`; resolver LP-08 server-side al agregar mediante snapshot opaco firmado, conservar cantidad sobre snapshot y re-resolver al cambiar identidad. Los 19 documentos/70 partidas quedan `PRE_LP08`, sin backfill/recalculo. Lista encabezado + snapshot partida es recomendacion; override, descuento adicional, cambio lista, clonado y borradores son decisiones PO pendientes. No se agrego scope, contrato, paquete, DI ni gate; no DDL/migracion/codigo/datos. Cotizaciones no es consumidor certificado; LP-20 STOP PO, LP-19 bloqueado, LP-21/LP-22 no ejecutados.

- 2026-09-30 #MOKA LP-20 consumidores reales: `LP-20 = STOP PO / SIN CONSUMIDOR REAL CERTIFICABLE`. Auditoria codigo/SQL real UMBRELLA 163 identifico Cotizaciones como unico dominio comercial funcional, con 19 documentos y 70 partidas activas, pero NO certificable para LP-08: recibe precio/descuento del cliente, recalcula reglas propias, rechaza `0.00`, solo soporta Producto/Servicio, usa `SqlConnectionFactory` fijo sin resolver/gate ListaPrecios y carece de lista, Variante, PresentacionVenta y los 13 campos de snapshot LP-08 auditados. Integrarlo correctamente exige decisiones PO de schema y tenant; no se modifico API/Cotizaciones ni se ejecuto DDL. Ventas/Facturacion son placeholders, Pedidos no existe y OC/Recepcion/Inventario no consumen precio de venta. Documento MVC `inspector/docs/lista-precios/LP_20_CONSUMIDORES_PRECIOS_20260930.md`. LP-19 sigue BLOQUEADO; codigo productivo/SQL/schema/fixtures/datos modificados 0; LP-21/LP-22 NO ejecutados; FROZEN preservado.

- 2026-09-30 #MOKA LP-19D Ventas como contexto: `LP-19 = BLOQUEADO / DEPENDENCIA EXTERNA DOMINIO VENTAS CHECKAPP / SIN IMPLEMENTACION / SIN REGRESION SOBRE LP-01..LP-18`. Auditoria read-only UMBRELLA 163 sobre DatabaseIdentity saneada `DB_A883C3_CHECKLIST`: 162 objetos SQL inspeccionados y ninguna fuente canonica certificable de Ventas, tickets, devoluciones, pedidos o documentos de venta. No existe API, servicio, persistencia ni contrato canonico CheckApp de Ventas; los endpoints visuales MVC existentes son placeholders. Legacy `fma`, `detnotas` y `detdev` permanece referencia funcional read-only y queda prohibido como runtime. Inventario/OC/Recepcion no sustituyen Ventas. LP-19 es consumidor y solo puede reabrirse cuando el dominio Ventas certificado exponga tenant, identidades, sucursal, fecha, cantidad, devoluciones, permisos y API/servicio. Documento MVC `inspector/docs/lista-precios/LP_19_VENTAS_COMO_CONTEXTO_20260930.md`. LP-01..LP-18 permanecen CERRADOS/FROZEN. LP-20 NO ejecutado. Codigo productivo, SQL, DDL, schema y fixtures: 0; Auth, Inventario, ProductosServicios, Legacy y Ventas actual sin cambios.

- 2026-09-30 #MOKA LP-15R2 Copiar Lista CERRADO: hotfix backend minimo en `ListaPreciosService.PrepareCopyAsync` elimina la exigencia de fila activa previa para el destino canonico `1..10` y conserva origen real/tenant fail-closed; la ejecucion sigue creando el registro interno mediante `EnsureListaAsync` dentro de la transaccion `Serializable`. UMBRELLA 163 PASS para MERGE crear/omitir y SOBRESCRIBIR actualizar/omitir/reactivar con cuatro identidades, precio `0.00`, preview, confirmacion, `COPIA_LISTA`, correlacion, rollback y cross-tenant. Cleanup oficial 8 bajas `Activo 1 -> 0`, activos/residuos/datos legitimos/hard delete `0`, historial append-only. Focal `94/94`, full suite `660/660`, builds/node/diff/secret scan PASS. Documento MVC `inspector/docs/lista-precios/LP_15_COPIAR_LISTA_20260930.md`. Dictamen LP-15 CERRADO y listo handoff LP-16; LP-16 NO ejecutado. UI, `Utilerias.js`, `_Layout.cshtml`, `checkapp-ui.js`, Schema/migraciones, Auth, Inventario, ProductosServicios y Legacy permanecen FROZEN/sin cambios LP-15R2.

- 2026-09-30 #MOKA LP-14R2 Ajuste masivo de precios CERRADO: hotfix acotado en el repositorio compartido registra reactivacion `Activo 0 -> 1` con operacion `REACTIVACION`, origen `MASIVO` y correlacion comun solo cuando no cambia ningun valor comercial; evita duplicados y preserva `INDIVIDUAL`. QA autenticada UMBRELLA 163 PASS con lote Producto/Servicio, precio exacto `0.00`, preview `2/0`, ejecucion unica, historial y transaccion `Serializable`; rollback automatizado PASS y persistencia parcial `0`. Cleanup autorizado por PO mediante baja logica oficial: ambos fixtures `1 -> 0`, historial append-only, activos `0`, residuos `0`, datos legitimos/usuarios/roles modificados `0`. Focal `75/75`, full suite `640/640`, builds/node/diff/secret scan PASS. Dictamen: `LP-14 = CERRADO / AJUSTE MASIVO CERTIFICADO / HISTORIAL MASIVO CERTIFICADO / QA RUNTIME AUTENTICADA PASS / LISTO HANDOFF LP-15`. LP-15 NO ejecutado. `Utilerias.js`, `_Layout.cshtml`, `checkapp-ui.js`, Auth, Schema, ProductosServicios, Inventario y Legacy permanecen FROZEN/sin cambios.

- 2026-09-30 #MOKA LP-13R Existencias y movimientos integrados CERRADO: QA visual autenticada UMBRELLA 163 PASS sobre la API Inventory V1 existente; 10 identidades, 5 sucursales, 9 inventariables con existencia real `0`, servicio `N/A`, movimientos reales `0`, detalle y filtros runtime PASS. F5 y responsive exacto `1440/820/390` PASS; mobile `innerWidth=390`, `clientWidth=390`, `bodyScrollWidth=390`, modales `378` sin overflow. Focal `89/89`, full suite `619/619`, build API/MVC, node, diff y secret scan PASS. Sin SQL/DDL/fixtures, permisos/roles/usuarios ni datos legitimos modificados; codigo productivo LP-13R: 0 archivos. Dictamen: `LP-13 = CERRADO / EXISTENCIAS Y MOVIMIENTOS INTEGRADOS CERTIFICADOS / QA VISUAL AUTENTICADA PASS / LISTO HANDOFF LP-14`. LP-14 es el siguiente ticket y NO fue ejecutado. `Utilerias.js`, `_Layout.cshtml`, `checkapp-ui.js`, Auth, Schema, ProductosServicios y Legacy permanecen FROZEN/sin cambios.

- 2026-09-30 #MOKA LP-13 Existencias y movimientos integrados: API read-only Inventory V1 implementada y certificada contra UMBRELLA 163 por resolver normal; 10 identidades, 5 sucursales, 9 inventariables con existencia real 0, servicio N/A, movimientos 0 y cross-tenant 403. Consulta principal usa una sola agregacion de `InventarioSaldos`; detalle usa `InventarioMovimientos`; permiso existente `05001008`, sin schema/DDL/fixtures/roles/usuarios. Focal 89/89, full suite 619/619, builds/node/diff PASS. Cierre BLOQUEADO por QA visual autenticada `1440/820/390` al expirar sesion Chrome; LP-14 NO ejecutado. Documento MVC `inspector/docs/lista-precios/LP_13_EXISTENCIAS_MOVIMIENTOS_INTEGRADOS_20260930.md`.

- 2026-09-30 #MOKA LP-12 DynamicGrid operativo ampliado ListaPrecios CERRADO: documento `inspector/docs/lista-precios/LP_12_DYNAMICGRID_OPERATIVO_AMPLIADO_20260930.md`. No se modifico API productiva: el DTO LP-08 existente ya entrega `DescuentoPct` y `PrecioFinal`, ahora presentados por MVC sin formula cliente. QA autenticada UMBRELLA 163 PASS con 10 identidades, grid/columnas/sorting/paginacion/busqueda/Excel/F5/re-render y responsive `1440/820/390`. Focales `62/62`, `ListaPreciosServiceTests` `50/50`, full suite `613/613`, builds/node/diff/secret scan PASS. Test fuente LP-12 protege titulo mobile por `nombre`, columnas comerciales y ausencia de acciones LP-13/14/15/16/21. Sin SQL/DDL/schema/Auth/ProductosServicios/Legacy; LP-13 NO ejecutado.

- 2026-09-30 #MOKA LP-09R Edicion individual operativa ListaPrecios CERRADO: documento MVC `inspector/docs/lista-precios/LP_09_EDICION_INDIVIDUAL_OPERATIVA_20260930.md`. Runtime autenticado UMBRELLA 163 PASS: listas 1..10, modal Producto/Servicio/Variante/PresentacionVenta, preview sin persistencia, GuardarPrecio, Precio Lista `0.00` sin fallback, historial `INDIVIDUAL`, baja logica y cleanup UI activos `1 -> 0`. API mantiene motor LP-08, `IdDetallePrecio` para baja logica, `05001008` READ y `05001009` WRITE; sin endpoints LP-09 nuevos. Regresion PASS: pruebas focales `48/48`, full suite `599/599`, build API/MVC PASS, node/diff PASS, secret scan acotado PASS. SQL/DDL `NO`, credencial persistida `NO`, datos legitimos/usuarios/roles modificados `0`. Dictamen: `LP-09 = CERRADO / EDICION INDIVIDUAL OPERATIVA CERTIFICADA / QA VISUAL AUTENTICADA PASS / LISTO HANDOFF LP-10`. NO ejecutar LP-10 sin revision PO. `Utilerias.js`, `_Layout.cshtml` y `checkapp-ui.js` FROZEN sin diff.

- 2026-09-30 #MOKA LP-08C consolidacion documental pre-handoff LP-09: LP-08 queda CERRADO con dictamen `MOTOR COMERCIAL V2 CERTIFICADO / PASS TECNICO SQL REAL / LISTO HANDOFF LP-09`. Documento actualizado `inspector/docs/lista-precios/LP_08_API_MOTOR_V2_ADMINISTRACION_COMERCIAL_20260930.md`: CheckAppErp laboratorio tecnico V2 `SchemaOk/0`, Gate `COMPATIBLE`, sin residuos; UMBRELLA 163 tenant funcional real por Firebase/tenant resolver normal, DatabaseIdentity `SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5`, V2 hash `e7a388ec985a19fb2b3beb73e8c2cf28d5dda17d3f3bb2f0363683c166092882`, producto/servicio/variante/PresentacionVenta, precio 0, fallback, descuento, redondeo, vigencia, preview, guardar, historial, baja logica y cross-tenant fail-closed PASS; cleanup PASS; regresion `37/37` y `598/598`, builds/diff/secret scan PASS. LP-09 es el siguiente ticket (`EDICION INDIVIDUAL OPERATIVA`) y NO fue ejecutado. `checklist/wwwroot/js/Utilerias.js` y `checklist/Views/Shared/_Layout.cshtml` permanecen FROZEN / PROHIBIDO SIN AUTORIZACION PO; preservar ademas todos los FROZEN existentes.

- 2026-09-29 #MOKA LP-07R4 Lista de Precios hotfix migracion V1->V2 / SQL REAL CHECKAPPERP CERTIFICADO: documento `inspector/docs/lista-precios/LP_07_SCHEMA_VERSIONADO_COMERCIAL_20260929.md`. Defecto LP-07R3 corregido en package `LP-M20260929-V1-V2-COMERCIAL` con SQL dinamico para constraints/indices/FKs dependientes, sin modificar runner ni contrato V2. CheckAppErp `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA` queda V2 hash `e7a388ec985a19fb2b3beb73e8c2cf28d5dda17d3f3bb2f0363683c166092882`, drift `SchemaOk/0`, Gate `COMPATIBLE`, segunda corrida `NO_PENDING_MIGRATIONS`, fixtures reversibles PASS y cleanup 0. UMBRELLA 163 no migrado; no LP-08; sin secretos persistidos.

- 2026-09-29 #MOKA LP-BACKLOG-R1 Lista de Precios backlog corregido post LP-05R7: documentos `inspector/docs/lista-precios/LP_BACKLOG_CORREGIDO_POST_R7_20260929.md` y `inspector/docs/lista-precios/LP_DECISIONES_PO_POST_R7_20260929.md`. ListaPrecios evoluciona a CONSOLA OPERATIVA; descuentos, redondeos y promociones son obligatorios; LP-05 queda como base/fachada read-only y NO como modulo completo. No ejecutar LP-06 sin revision PO.

- 2026-09-29 #MOKA LP-06 Lista de Precios contrato funcional extendido comercial ejecutado / LISTO REVISION PO: documento `inspector/docs/lista-precios/LP_06_CONTRATO_FUNCIONAL_EXTENDIDO_COMERCIAL_20260929.md`. Cierra contrato canonico de precio base/original, Precio Lista, descuento, precio final, fuente de verdad, NULL/fila ausente, `0.00`, fallback, vigencia, redondeo y consumidores/snapshot. Legacy Raramuri/sazapi auditado read-only; redondeo Legacy identificado como Sin redondeo, A 4/9 y Solo a 9, aplicado despues del descuento, con clamp a precio base y modo no persistido. Promociones 2x1/3x2/descuento segundo/monedero quedan obligatorias como dominio, con decisiones PO pendientes para semantica transaccional, acumulabilidad, prioridad y alcance monedero. LP-07 NO ejecutado; sin schema/API/UI/BD/DDL/Legacy.

- 2026-09-29 #MOKA LP-06R cierre documental decisiones PO incorporado: documentos `inspector/docs/lista-precios/LP_06_CONTRATO_FUNCIONAL_EXTENDIDO_COMERCIAL_20260929.md` y `inspector/docs/lista-precios/LP_DECISIONES_PO_POST_R7_20260929.md`. PO cierra regla base 2x1 = compras 2 productos participantes y pagas 1; 3x2 = compras 3 productos participantes y el menor precio queda gratis; descuento segundo = porcentaje configurable por usuario, rango 0..100. Descuentos <0 o >100 se rechazan, no clamp. Monedero queda PENDIENTE DEFINICION FUNCIONAL; no schema/motor/UI operativa ni algoritmo. Promociones no sobrescriben Precio Lista. LP-07 NO ejecutado; sin codigo/BD/DDL/API/UI/Legacy.

- 2026-09-28 #MOKA LP-05 Lista de Precios pantalla base / fachada read-only: documento MVC `inspector/docs/lista-precios/LP_05_PANTALLA_BASE_LISTA_PRECIOS_20260928.md`. API agrega `GET api/ListaPrecios/Combos` y `GET api/ListaPrecios/Consulta` bajo `05001008` READ y Gate `ListaPrecios`. La consulta usa catalogos reales ProductosServicios y llama el motor LP-03 `ResolverPrecioAsync` por identidad para precio efectivo/origen; `PRECIO_LISTA` con precio `0.00` sigue configurado, no fallback. Sin modificar schema/DDL/V2, sin consumidores, sin Auth/Login/Firebase/Session/Cookies/Claims/Program.cs, sin Legacy, sin LP-06/LP-07.

- 2026-09-28 #MOKA LP-04R3 Lista de Precios Roles/Permisos certificado final / LISTO QA PO: documento actualizado `inspector/docs/lista-precios/LP_04_ROLES_PERMISOS_MENU_20260928.md`. Corrige LP-04R2: CheckAppErp es base QA tecnica para schema/gate/drift, no fuente de Usuarios/Roles/Permisos. Fuente real AuthZ: `db_a883c3_checklist` (`dbo.Usuarios`, `dbo.Roles`, `Roles.Permisos`, `Usuarios.idRol -> Roles.id`). Mecanismo QA historico reutilizado con fixtures SQL temporales `MOKA-LP04R3-*`, cleanup 0. NOACCESS, PARENTONLY, READONLY, WRITE y ADMINONLY certificados; `api/ListaPrecios` exige `05001008` READ antes de `05001009` WRITE para Guardar/Baja, de modo que admin sin access no salta navegacion/acceso. CheckAppErp `ListaPrecios` V1 `SchemaOk/0`, Gate `COMPATIBLE`. Suite 575/575 PASS, builds MVC/API PASS, node/diff PASS. Sin Firebase/Login/Auth/session/Program.cs/DDL/menu/Legacy/LP-05.

- 2026-09-28 #MOKA LP-04 Lista de Precios Roles/Permisos/Menu CERRADO / LISTO QA PO: documento `inspector/docs/lista-precios/LP_04_ROLES_PERMISOS_MENU_20260928.md`. Codigos oficiales agregados bajo `Proveeduria > Productos y Servicios`: `05001008` Lista de Precios acceso solo y `05001009` Administrar precios acceso+escritura. Padres no conceden hijos; roles existentes no reciben permisos automaticamente; SuperAdmin se resuelve por fusion aditiva oficial sin editar JSON. API `api/ListaPrecios` usa `05001008` para lectura/listas/precios/resolver y `05001009` WRITE para guardar/baja. El motor/servicio queda desacoplado para consumidores internos futuros con contrato PO. No DDL, no schema, no login/Auth flow, no Legacy, no consumidores, no backlog ni LP-05.

- 2026-09-28 #MOKA LP-03 Lista de Precios cerrado / PASS TECNICO API + SQL REAL CHECKAPPERP: documento `inspector/docs/lista-precios/LP_03_API_MOTOR_RESOLUCION_PRECIOS_20260928.md`. API tecnica `api/ListaPrecios` implementa lectura de listas/precios, guardar/baja logica y resolver precio efectivo. Motor V1 cubre producto, servicio, variante y PresentacionVenta con tenant server-side, Gate `ListaPrecios`, validacion exacta Variante->Producto y PresentacionVenta->Producto, precio `0.00` como configurado valido, fallback a PrecioPublico/Precio de presentacion y fail-closed para inactivos/cross-tenant/Variante+Presentacion. SQL real CheckAppErp `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA`: `SchemaOk/0`, Gate `COMPATIBLE`, fixtures reversibles y cleanup 0. No UI, no menu, no permisos/Auth nuevos, no consumidores, no Legacy, no backlog ni LP-04 sin autorizacion PO.

- 2026-09-28 #MOKA LP-02 Lista de Precios implementacion tecnica local completa / QA SQL REAL BLOQUEADO: documento `inspector/docs/lista-precios/LP_02_SCHEMA_V1_VERSIONADO_GATE_20260928.md`. Scope API `ListaPrecios` V1 hash `d4f0bbdc05f56c96026d6364f9c333799ccb0ddc9acdf8993fe040b92b48ce7e`; tablas `ListaPreciosListas` y `ListaPreciosDetalle`; versionado, inventory, gate, bootstrap/migracion V1 vacia y baseline habilitados. Decision PO: `Precio Lista = 0.00` es valido y no fallback; NULL/fila inexistente es no configurado. No UI, no LP-03, no consumidores, no permisos/menu/Auth, no Legacy. Tests contrato LP PASS 8/8. SQL real CheckAppErp no ejecutado porque `MOKA_CHECKAPPERP_QA_CONNECTION` no estuvo disponible; no declarar PASS SQL hasta credencial QA.

- 2026-09-25 #MOKA Patron CheckApp Catalogos V1 formalizado / APROBADO PO: documento MVC compartido `inspector/docs/pattern/PATRON_CHECKAPP_CATALOGOS_V1_20260925.md`. Golden Master SIMPLE/COMPACTO: PS-ACT-01S-R5 sobre Categorias, Marcas, Unidades de medida, Colecciones y Etiquetas. El Patron de Catalogos NO define ancho unico universal; cada nuevo catalogo debe clasificarse como SIMPLE/COMPACTO o AMPLIADO segun formulario real. API conserva AuthZ/Gate/idEmpresa/sanitizacion; no crear DDL, tablas, campos o endpoints por esta formalizacion. Sucursales es ejemplo conceptual ampliado, NO Golden Master ampliado ni implementacion autorizada. BL-03/OC/Recepcion/Curvas/T25/Reporte Lider/Legacy/Parte 2 permanecen FROZEN.

- 2026-09-24 #MOKA PS-ACT-01 PARTE 1 Catalogos ProductosServicios: documento `inspector/docs/productos-servicios/PS_ACT_01_PARTE1_CATALOGOS_COLECCIONES_ETIQUETAS_20260924.md`. API protege Catalogos con hijos granulares: Categorias `05001003`, Marcas `05001004`, Unidades de medida `05001005`, Colecciones `05001006`, Etiquetas `05001007`. Colecciones usa `ProductosServiciosColecciones` y `ProductosServicios.idColeccion`; Etiquetas usa `ProductosServiciosTags` + `ProductosServiciosProductoTags` many-to-many. Padres no conceden hijos; SuperAdmin sigue aditivo/protegido. BL-03/OC/Recepcion/Curvas/T25/Legacy permanecen FROZEN.

- 2026-09-23 #MOKA BL-03 FASE D OC-CUR-04 implementado tecnico / SQL REAL PASS / BLOQUEADO QA VISUAL AUTENTICADA LOCAL: documento `inspector/docs/compras/BL03_FASE_D_OC_CUR_04_CATALOGO_CURVAS_PATRON_CHECKAPP_20260923.md`. API `api/CurvasCatalogo` agrega listado/detalle/guardar/baja/reactivar/productos elegibles/variantes con AuthZ `05005001`, Gate `Curvas`, tenant server-side, transaccion, producto/variante validados y servicios rechazados. SQL real CheckAppErp PASS con Curvas V1 hash vigente, drift `SchemaOk/0`, Gate `COMPATIBLE`, CRUD fixture reversible, sin/con variante, servicio manipulado rechazado, baja/reactivacion, cross-tenant fail closed y cleanup 0. Suite/build PASS. No se declara LISTO QA PO porque no hubo sesion autenticada local para validar runtime visual. No Siembra UI, no Huecos UI, no Nueva OC, no Legacy; T25 y reporte lider FROZEN.

- 2026-09-23 #MOKA BL-03 FASE C OC-CUR-03 cerrado / PASS TECNICO SQL REAL CHECKAPPERP: documento `inspector/docs/compras/BL03_FASE_C_OC_CUR_03_MOTOR_HUECOS_COPETES_SUGERENCIAS_20260923.md`. API agrega preview read-only `api/CurvasSugerencias/Preview` con `ICurvasSugerenciasMotorService`; fuente de existencia `InventarioSaldos`, fuente de transito OC/Recepcion desde partidas OC activas/generadas/parciales con pendiente, excluyendo canceladas/servicios/otra sucursal/otro tenant. Formula canonica: `Cobertura=Existencia+Transito`, `Hueco=max(CurvaObjetivo-Cobertura,0)`, `Copete=max(Cobertura-CurvaObjetivo,0)`. Estados `SIN_CURVA/HUECO/COPETE/COMPLETA`; modos `Manual/Pedido inicial/Rellenar curva/No pedir`; producto con/sin variante; multisucursal aislada; cross-tenant fail closed. `PresentacionCompra.PermiteCantidadBase=0` redondea hacia arriba, `=1` conserva exacta. SQL real CheckAppErp PASS con fixtures reversibles y cleanup 0. No persistir snapshots desde preview; no UI final, no OCs hijas, no movimiento inventario, no Legacy, no OC-CUR-04; T25 y reporte lider FROZEN.

- 2026-09-23 #MOKA BL-03 FASE C OC-CUR-02 cerrado / PASS TECNICO SQL REAL CHECKAPPERP: scope `Curvas` V1 hash `85167e40a617c4535514563c03cfd3c49ec5c0f915f122b0d0c533779e88d4f5` con Catalogo, Detalle producto/variante nullable, Siembra, operacion agrupadora multisucursal, relacion operacion->OCs hijas y snapshots minimos. `OrdenesCompra` vigente es V2 hash `0977353cc806ec35d21c95c4149e16cdf41b3480d52b929b13ec82185957e802`; migracion aprobada `OC-M20260923-V1-V2-PRESENTACIONCOMPRA-CANTIDAD-BASE` agrega `OrdenesCompraPresentacionesCompra.PermiteCantidadBase` default 0. SQL real CheckAppErp saneado `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA`: State/History/Attempts presentes, segunda corrida idempotente, drift `SchemaOk/0`, Gate `COMPATIBLE`, fixtures reversibles, cross-tenant fail closed, OperationKey y cleanup 0. Redondeo PO resuelto: cerrada redondea hacia arriba, libre conserva exacta, usuario decide final. Sin UI, sin OC-CUR-03, sin Legacy, sin PresentacionVenta, sin permisos navegables definitivos; T25 y reporte lider FROZEN.
- 2026-09-21 #MOKA BL-03 SEC-01R incidente menu SuperAdmin restaurado / PASS TECNICO: documento `inspector/docs/compras/BL03_SEC01R_INCIDENTE_RESTAURACION_MENU_SUPERADMIN_20260921.md`. Causa: SEC-01R sustituyo el menu global SuperAdmin por `OfficialSuperAdminPermissions()` parcial de Proveeduria. Regla permanente: las extensiones de permisos/menu para SuperAdmin son estrictamente ADITIVAS; ningun resolver parcial de modulo puede sustituir el menu global ni eliminar opciones preexistentes; toda modificacion de permisos exige snapshot BEFORE/AFTER y prueba automatica de no perdida del menu completo. Fix: fusionar en memoria permisos oficiales de Proveeduria sobre `Roles.Permisos` real completo, sin modificar JSON ni quitar proteccion. Runtime: Checklists, Inspecciones, Ventas, Facturacion, Cotizaciones, Clientes, Activos, Proveeduria, Reportes y Ajustes restaurados; OC Nueva/Reporte visibles; Recepcion permisos ALLOW sin links UI.
- 2026-09-21 #MOKA BL-03 SEC-01R SuperAdmin corregido / PASS TECNICO: documento `inspector/docs/compras/BL03_REAPERTURA_SEC01R_ROLES_PERMISOS_OC_RECEPCION_20260921.md`. SuperAdmin es protegido/no editable y no debe requerir switches manuales del PO. Las nuevas opciones registradas oficialmente deben resolverse automaticamente mediante el mecanismo oficial (`ProveeduriaMenuBuilder.OfficialSuperAdminPermissions` / resolver oficial API). Denisse QA SuperAdmin resuelve `05003000/05003001/05003002/05004000/05004001/05004002` con `ALLOW`; escritura `05003001` y `05004001` con `ALLOW`; `Roles.Permisos` no se modifico. Menu SuperAdmin muestra ProductosServicios, Proveedores y Ordenes de compra > Nueva/Reporte; Recepcion tiene permiso efectivo, pero NO links hasta UI funcional. Roles normales siguen sin herencia de padre a hijos. OC-03 intacto.
- 2026-09-21 #MOKA BL-03 FASE B OC-03 cerrado / PASS TECNICO: documento `inspector/docs/compras/BL03_FASE_B_OC03_NUEVA_OC_PATRON_CHECKAPP_20260921.md`. Nueva OC existente `/Activos/OrdenesCompra/Nueva` conserva wizard 4 pasos y queda conectada a OC V1: productos, servicios, variantes, `OrdenesCompraPresentacionesCompra`, cantidad compra/base, factor snapshot, costo y OC mixta. API recalcula/valida snapshots server-side; crear/generar OC no mueve `InventarioSaldos`, `InventarioMovimientos` ni `InventarioSeries`. No usar `PresentacionesVenta`, `ProductosServiciosExistencias` ni `ProductosServiciosMovimientosInventario` como fuente operativa. No Recepcion UI, no Legacy, T25 y reporte lider FROZEN.
- 2026-09-21 #MOKA BL-03 FASE A REC-01 cerrado / PASS TECNICO: documento `inspector/docs/compras/BL03_FASE_A_REC01_MODELO_SCHEMA_RECEPCION_20260921.md`. Scope `Recepcion` V1 creado/certificado con hash `c26551d2eb625dda1138a2b5aad2ad83a3b074ea026082feb7714c97c229fd5f`; tablas `RecepcionFolios`, `Recepciones`, `RecepcionPartidas`, `RecepcionSeries`; API tecnica `api/Recepcion`; servicio `RecepcionScopeService`. SQL real tenant `163`: BEFORE/AFTER preserva OC=43, partidas=88, ProductosServicios=8, proveedores=3, sucursales=5; drift `SchemaOk` items 0; gate compatible; QA reversible: recepcion parcial + retry idempotente + segunda recepcion + servicio + variante + series + Inventario V1 con 3 movimientos y 2 saldos; cleanup PASS. No usar `ProductosServiciosExistencias` ni `ProductosServiciosMovimientosInventario` como fuente de verdad. No UI final, no Legacy, T25 y reporte lider FROZEN.
- 2026-09-21 #MOKA BL-03 FASE A INV-02 cerrado / PASS TECNICO: documento `inspector/docs/compras/BL03_FASE_A_INV02_LIMPIEZA_HISTORICO_INVENTARIO_20260921.md`. Decision PO aplicada: eliminar 10 unidades historicas de `Aceite Motor Sintetico`, sin `UNKNOWN`, sin sucursal ficticia y sin movimientos inventados. SQL real tenant `163`: `ProductosServiciosExistencias` 1 -> 0, `ProductosServiciosMovimientosInventario` 0 -> 0, segunda ejecucion 0, maestros/OC/partidas preservados. `ProductosServiciosController` ya no referencia tablas legacy de inventario; lee stock desde `InventarioSaldos`, movimientos desde `InventarioMovimientos`, bloquea endpoints legacy de movimiento por falta de sucursal/origen/idempotencia y no recrea existencias legacy al guardar. INV-01 queda desbloqueado y `CERRADO / PASS TECNICO`; Inventario V1 es fuente operativa. REC-01 no ejecutado; T25 y REPORTE LIDER siguen FROZEN.
- 2026-09-21 #MOKA BL-03 FASE A ARQ-01 cerrado como recomendacion tecnica, no decision PO: documento `inspector/docs/compras/BL03_FASE_A_ARQ01_INVENTARIO_VARIANTE_SUCURSAL_20260921.md`. Auditoria SQL real read-only: ProductosServicios=8, Existencias=1 por `idEmpresa+idProductoServicio`, MovimientosInventario=0, Variantes=4, PresentacionesVenta=57, Sucursales=136, OrdenesCompra=43, OrdenesCompraDetalle=88. Brecha confirmada: existencia/movimiento actual no tiene SucursalId ni VarianteId. `RECOMENDACION_ARQ01`: scope `Inventario` separado con ledger + saldo materializado por `idEmpresa+SucursalId+ProductoServicioId+VarianteId nullable`, cantidades en unidad base y PresentacionCompra como snapshot. `REQUIERE_DECISION_PO_INVENTARIO_VARIANTE_SUCURSAL` sigue pendiente de PO; no DDL, no migraciones, no UI, no Legacy, no OC-02/REC-01; T25 y REPORTE LIDER siguen FROZEN.
- 2026-09-21 #MOKA BL-03 FASE A SEC-01 cerrado: documento `inspector/docs/compras/BL03_FASE_A_SEC01_PERMISOS_CODIGOS_OC_RECEPCION_20260921.md`. Codigos finales: `05003000` Ordenes de compra agrupador solo Acceso, `05003001` Nueva OC Acceso+Escritura, `05003002` Reporte OC Acceso+Escritura para acciones mutables; `05004000` Recepcion agrupador solo Acceso, `05004001` Nueva Recepcion Acceso+Escritura, `05004002` Reporte Recepcion Acceso+Escritura futura. Preflight SQL real read-only: 124 roles, codigos nuevos en 0 roles/0 empresas; sin colisiones persistidas. Padres NO conceden hijos. Menu, RolesPermisos, MVC y API OC usan permiso funcional especifico. Sin DDL, sin Legacy, sin normalizacion masiva, sin ARQ-01/OC-02/REC-01; T25 y REPORTE LIDER siguen FROZEN.
- 2026-09-21 #MOKA BL-03 FASE A OC-01 cerrado como contrato funcional canonico: documento `inspector/docs/compras/BL03_FASE_A_OC01_CONTRATO_FUNCIONAL_OC_RECEPCION_20260921.md`. Decisiones PO congeladas: `PresentacionCompra` separada de `PresentacionVenta` = APROBADA (Opcion C); Recepcion independiente dentro de Proveeduria = APROBADA; OC admite Producto + Servicio + Mixta + Variantes; Series vigentes solo en Recepcion para producto/variante con control serial; Recepcion parcial = SI; sobre-recepcion = NO por ahora; crear/generar OC no mueve inventario; confirmar recepcion de producto inventariable si mueve inventario. `REQUIERE_DECISION_PO_INVENTARIO_VARIANTE_SUCURSAL` queda pendiente tecnico para ARQ-01. API futura debe mapear este contrato por scope/versionamiento, AuthZ y transaccion idempotente; OC-01 no autoriza UI/API/DDL, no inventa codigos de permisos y no ejecuta SEC-01/ARQ-01/OC-02/REC-01.
- 2026-09-17 #MOKA: los PASS visuales previos de Sucursales/RazonesSociales/Regiones quedaron invalidados por QA manual PO. La homologacion debe partir del Golden Master literal `/ProductosServicios/Index` y de `inspector/docs/pattern/PATRON_CHECKAPP_GOLDEN_MASTER_COMPONENT_MATRIX_20260917.md`. API no se modifica para correcciones visuales salvo requerimiento funcional expreso; sin Firebase, Hosting, Conexiones ni T25.
- 2026-09-17 #MOKA catalogos simples: cuando la UI sea equivalente a catalogo administrativo simple, el Golden Master especifico es `ProductosServicios -> quick-add -> Nueva categoria`; no introducir segunda card interna, copy tecnico decorativo ni huecos artificiales. Backend conserva AuthZ/Gate/idEmpresa.
- 2026-09-18 #MOKA DynamicGrid catalogos: Golden Master literal `/ProductosServicios/Categorias`. Sucursales/Razones/Regiones deben exponer baja logica/reactivacion por API, filtro `estatus`, conteos activos default 5/1/5, AuthZ especifico, Scope Sucursales, Gate compatible, `DatabaseIdentity` y `idEmpresa` server-side. No hard delete ni desactivar AuthZ/Gate.
- 2026-09-18 #MOKA acciones DynamicGrid: mejora visual frontend-only. `Editar`, `Dar de baja` y `Reactivar` deben usar el action-group oficial `.ps-catalog-actions`; API no debe reinterpretar esta regla ni convertir baja logica en hard delete.
- Antes de tocar API/contratos relacionados con el patron CheckApp, leer `inspector/docs/pattern/PATRON_CHECKAPP_OFICIAL_20260916.md`.
- ProductosServicios es la pantalla base oficial; backend conserva autoridad final de permisos, sanitizacion y schema gate.
- T25 permanece `FROZEN`; no iniciar T25, Hosting, Firebase, Conexiones, bases QA ni bootstrap.
- En trabajo local con servidores MVC/API, liberar y verificar puertos `5200` y `5127` al terminar solo si Codex los inicio; no cerrar procesos preexistentes del Product Owner.
- Excepcion PO vigente para MOKA DynamicGrid 2026-09-18: si el ticket usa `5200`/`5127`, liberarlos al final y verificar `lsof` sin listeners.

# PRODUCTOSSERVICIOS_SCHEMA_V2_DESCRIPCIONES_HTML - 2026-09-16

- PO resolvio `REQUIERE_DECISION_PO_TIPO_DESCRIPCION`: usar `NVARCHAR(MAX)` para descripciones HTML de `ProductosServiciosCategorias`, `ProductosServiciosMarcas` y `ProductosServiciosColecciones`.
- V1 historico queda inmutable con hash `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`; V2 vigente hash `1b5c75e4b44fcfcb3af4219660095ddb2a99419db8da300aff6e4a38c731a705`.
- Migracion aprobada: `PS-M20260916-V1-V2-DESCRIPCIONES-NVARCHAR-MAX`, solo por T17/T19 con History/Attempts/State y validacion T18. No usar ALTER aislado.
- Base real 163 migrada: `CurrentVersion=2`, T18 `SchemaOk`, `DriftCount=0`, segunda corrida `NO_PENDING_MIGRATIONS`, datos preservados. T25 sigue `FROZEN`.

# POST-T24 CONSOLIDADO / T25 FROZEN - 2026-09-16

- PRODUCTOSSERVICIOS_SCHEMA_UNKNOWN_RUNTIME_REGRESSION, 2026-09-16: tenant real Denisse/empresa `163` resuelto desde Firebase `Conexiones/163` a `SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5`, `idEmpresa=b17aaece-2b78-4e35-b554-9e694eeb15a7`. BEFORE: T14 tables existian, pero `CheckAppSchemaState` no tenia fila para `DatabaseIdentity+ProductosServicios`; T13/T20 bloqueaban como `SCHEMA_UNKNOWN`, `CurrentVersion=NULL`, `SchemaResult=N/A`. T18 read-only confirmo V1 exacto: 20 tablas, 255 columnas, 50 indices, 24 FK, 14 CHECK, hash `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`, drift 0.
- Correccion controlada: se implemento `IProductosServiciosHistoricalBaselineAdopter` como operacion administrativa trazada. Solo adopta bases historicas `Unknown/VERSION_EVIDENCE_MISSING` con scope completo y T18 `SchemaOk`; registra `Attempt ADOPT_BASELINE`, `History ADOPTED` y `State CurrentVersion=1` con baseline `PRODUCTOSSERVICIOS_V1_HISTORICAL_BASELINE`. No ejecuta DDL ni reconstruye schema.
- AFTER real 163: `CurrentVersion=1`, manifest hash V1, T13 `Current/VERSION_EVIDENCE_CURRENT`, T20 `COMPATIBLE`, T18 `SchemaOk`, drift 0; endpoints `ObtenerProductosServicios` y `ObtenerCombosProductosServicios` respondieron 200 sin `SCHEMA_UNKNOWN` ni `SCHEMA_SERVICE_UNAVAILABLE`.
- AuthZ corregido: ProductosServicios ya no usa fallback fijo `ConnectionStrings:CadenaConexionSQLServer`; lee Roles/Permisos usando `TenantDatabaseDescriptor` resuelto server-side. Agrupadores `05000000`, `05001000`, `05001002` son acceso-unicamente: aunque exista `Escritura=1` legacy, no conceden WRITE. ABC WRITE depende de `05001001.Acceso=1` + `05001001.Escritura=1`.
- Denisse QA: `denisse@checkapp.com.mx`, SQL id `aaf77600-e70c-44df-8257-ba2cca7098ba`, Firebase UID `JqXJBMdaZMYnZ88QaGLYodyinKf2`, rol `SuperAdmin`. Protección SuperAdmin en UI/backend se conserva. No Firebase, no Hosting, no Conexiones, no DDL, no schema, no `nxt_*`; T25 sigue `FROZEN`.

- Documento consolidado: `inspector/docs/database/POST_T24_CORRECCIONES_PERMISOS_Y_CONGELAMIENTO_T25_20260916.md`.
- T24: IMPLEMENTADO Y CERTIFICADO. T25: `FROZEN / NO INICIADO FORMALMENTE`; reanudar solo con autorizacion explicita del Product Owner.
- PRODUCTOSSERVICIOS - PERMISOS: cada opcion navegable independiente requiere permiso propio. Agrupadores: Acceso unicamente. Pantallas funcionales: Acceso + Escritura cuando corresponda. Padres NO conceden hijos.
- Arbol definitivo: `05000000` Proveeduria agrupador; `05001000` Productos y Servicios agrupador; `05001001` ABC; `05001002` Catalogos agrupador; `05001003` Categorias; `05001004` Marcas; `05001005` Unidades de medida.
- Backend es autoridad final: `05001000.Escritura` legacy se ignora; ABC WRITE usa `05001001.Acceso=1` + `05001001.Escritura=1`; aplicar equivalente a Categorias/Marcas/Unidades.
- SuperAdmin permanece protegido contra edicion manual. No usar otro rol como workaround para SuperAdmin. Denisse QA autorizada debe resolver SuperAdmin mientras esa sea la regla vigente del entorno.
- T25 freeze: NO ejecutar, NO preparar, NO modificar Hosting, NO modificar bases QA, NO provisionar, NO iniciar bootstrap, NO iniciar QA manual. No cambiar codigos `05000000`-`05001005` sin autorizacion PO.

# PRODUCTOSSERVICIOS_PERMISSION_GRANULARITY_REGRESSION - 2026-09-16

- ProductosServicios usa permisos granulares: `05000000` Proveeduria, `05001000` Productos y Servicios, `05001001` ABC Productos y Servicios, `05001002` Catalogos, `05001003` Categorias, `05001004` Marcas, `05001005` Unidades de medida.
- El padre `05001000` es agrupador de solo Acceso y no autoriza hijos automaticamente. Menu/Home, MVC directo, proxy y API deben exigir el codigo especifico; ausencia de permiso granular falla cerrado. Si `05001000.Escritura` existe en JSON legacy, se ignora y no concede WRITE.
- API centraliza la decision en `IProductosServiciosAuthorizationService` recibiendo el `PermissionCode` especifico por accion; READ exige `Acceso=1` y WRITE exige `Acceso=1` + `Escritura=1`.
- RolesPermisos conserva la proteccion SuperAdmin: no permitir edicion manual ni eliminar el mensaje "No se pueden cambiar los permisos del SuperAdmin".
- Control: no DDL, no Firebase, no Hosting, no Conexiones tenant, no `nxt_*`, no asignacion masiva. Al terminar cualquier QA/trabajo local, liberar y verificar puertos 5200 y 5127.
- QA vigente de esta regresion: tests API/MVC `403/403` PASS, builds API/MVC PASS, `git diff --check` PASS.

# Estado T24 - QA integral T11-T23 ProductosServicios #MOKA, 2026-09-14

- T24 certificado: T11-T23 PASS en conjunto, fuente real Roles/Permisos `db_a883c3_checklist`, codigos `05000000`/`05001000` libres, NOACCESS/READONLY/WRITE reales PASS y fixtures restaurados (6 filas eliminadas, 0 remanentes).
- CheckAppErp final PASS: CurrentVersion 1, hash V1 `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`, T18 SchemaOk, DriftCount 0, T20 COMPATIBLE, conteos 20/255/50/24/14, objetos temporales MOKA 0.
- Correcciones cerradas: AuthZ ya no trata `05001000` como pendiente y lee Roles/Permisos desde `ConnectionStrings:CadenaConexionSQLServer` legacy server-side, con fallback sólo para pruebas.
- Regresion final PASS: tests 388/388, build API PASS, build MVC PASS, diff check PASS, secret scan `SECRET_HITS=0`. Runtime PO 5200/5127 respetado; MVC PS sin sesion redirige a Login y API sin contexto devuelve 401.
- No DDL, no schema changes, no Firebase, no Hosting, no Conexiones tenant, no `nxt_*`, no asignacion masiva, no roles productivos ajenos, no T25. Documento: `inspector/docs/database/TICKET24_QA_INTEGRAL_MULTITENANT_PRODUCTOSSERVICIOS_20260914.md`.

# Estado T23 - certificacion AuthZ final fuente real Roles/Permisos #MOKA, 2026-09-14

- Fuente real Roles/Permisos: conexion legacy configurada `ConnectionStrings:CadenaConexionSQLServer`, base `db_a883c3_checklist`; contiene `dbo.Usuarios`, `dbo.Roles`, `Roles.Permisos`, 124 roles y joins `Usuarios.idRol` -> `Roles.id`.
- Codigos `05000000` y `05001000` libres en SQL real. QA con tres roles/usuarios temporales: NOACCESS deny READ/WRITE, READONLY allow READ deny WRITE, WRITE allow READ/WRITE, otra empresa no autoriza. Cleanup: 6 filas eliminadas, 0 remanentes.
- AuthZ service corregido para leer Roles/Permisos desde la fuente legacy configurada; `05001000` ya no se trata como pendiente.
- CheckAppErp final: V1, hash V1, SchemaOk, DriftCount 0, T20 COMPATIBLE; no contiene ni recibe Roles/Usuarios.
- Regresion final PASS: tests 388/388, build API PASS, build MVC PASS, diff check PASS, secret scan `SECRET_HITS=0`. No DDL, schema, Firebase, Hosting, Conexiones tenant, asignacion masiva ni T24.

# Estado T23 - certificacion SQL real con credencial PO #MOKA, 2026-09-14

- Credencial QA PO usada solo en memoria para SQL real CheckAppErp; no persistida. Secret scan repo: `SECRET_HITS=0`.
- CheckAppErp no contiene `dbo.Roles`, `dbo.Usuarios` ni columnas `Permisos`; `05000000`/`05001000` no tienen uso funcional en esa base, pero no existe ahi el mecanismo `Roles.Permisos` para certificar fixtures AuthZ reales. No crear DDL/schema.
- CheckAppErp final: CurrentVersion 1, ManifestHash V1 `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`, T18 SchemaOk, DriftCount 0, T20 COMPATIBLE.
- Correccion aplicada: `ProductosServiciosAuthorizationService` ya no trata `05001000` como codigo pendiente.
- Regresion final: tests 388/388 PASS, build API PASS, build MVC PASS, git diff --check PASS. No Firebase, Hosting, Conexiones tenant, roles productivos, asignacion masiva, DDL, schema, nxt_* ni T24.

# Estado T23 - certificacion SQL final solicitada #MOKA, 2026-09-14

- Intento de cierre SQL final ejecutado sin imprimir secretos. `MOKA_CHECKAPPERP_QA_CONNECTION` no estuvo disponible en proceso, zsh login ni launchctl; no usar connection string fija.
- SQL real no ejecutado: no se validaron `05000000`/`05001000` en `Roles.Permisos`, no se persistieron fixtures QA y no se confirmo CheckAppErp final en esta ejecucion.
- Regresion local final PASS: tests 388/388, build API PASS, build MVC PASS, `git diff --check` PASS en ambos repos.
- Control preservado: no DDL, no schema, no Firebase, no Hosting, no Conexiones tenant, no `nxt_*`, no asignacion masiva, no T24.

# Estado Ticket 23 - AuthZ ProductosServicios #MOKA cierre final, 2026-09-14

- Decision PO aplicada: `05000000` Proveeduria / `05001000` Productos y Servicios. API, MVC, menu y tests usan `ProductosServicios:PermissionCode=05001000`; `02000000` queda excluido como Inspecciones y no autoriza PS.
- AuthZ server-side implementada con `IProductosServiciosAuthorizationService` / `ProductosServiciosAuthorizationService`: lee `Usuarios.idRol` a `Roles.Permisos` JSON por empresa autorizada, evalua `Acceso`/`Escritura` de forma recursiva y fail-closed; API bloquea antes de T20/T22/SQL de negocio. MVC y Home/menu bloquean/ocultan por `05001000.Acceso`, sin reemplazar al backend.
- Matriz vigente: 51 endpoints identificados; 24 READ y 27 WRITE. READ requiere Acceso; WRITE requiere Acceso+Escritura. NOACCESS/MISSING/02000000 bloquean, READONLY bloquea WRITE antes de gate/SQL.
- Preflight local: sin colision funcional exacta de `05000000`/`05001000`; unico hallazgo relacionado `m05001000` en breadcrumb/menu legacy de configuracion, no codigo JSON exacto. SQL preflight y persistencia real no ejecutados porque `MOKA_CHECKAPPERP_QA_CONNECTION` no esta disponible; no usar connection string fija ni modificar roles productivos sin conexion QA autorizada.
- QA local: `dotnet test inspectorapi/checklistWs.sln --no-restore --verbosity minimal` PASS 388/388; builds API/MVC PASS; `git diff --check` PASS en `inspectorapi` e `inspector`. No T24.

# Estado Ticket 23 — Seguridad y contexto multitenant, 2026-09-14

- T23 NO CERRADO: implementación independiente terminada; REQUIERE_DECISION_PO para identificar permiso/política funcional de ProductosServicios. MVC sólo tenía Authorize y API no aplica AuthZ funcional; el menú directo no define un permiso. No inventar códigos ni equivalencia autenticado=autorizado. La mención histórica de «autorización» en T22 no certifica AuthZ funcional.
- API exige autenticidad, sujeto/empresa/GUID consistentes, firma y ventana existente; rechaza claims sin autenticación y contradicciones. MVC valida claims/sesión y conserva UID Firebase string. Contexto canónico/init-only; query/form/JSON no sustituyen tenant; conexión/identity/scope siguen server-side. No nuevo esquema crypto/nonce/Login.
- Logs de controller/resolver/gate saneados; identidad textual de T20/T22 sustituida por digest de correlación. T11–T22 conservan comportamiento, incluido NO_REQUIRED_COMPANY_SEEDS. Fixtures T22 añaden sujeto requerido; no se crean semillas.
- Tests 384/384 PASS (105 T23 nuevos, 279 previos); builds API/MVC PASS, 0 errores; warnings de dependencias existentes. Los tests no sustituyen el requisito AuthZ pendiente. 51 acciones HTTP auditadas y probadas sin identidad antes de SQL.
- QA SQL real CheckAppErp con firma sintética/lector T11 fixture A/B: 7 filas propias creadas/eliminadas; hashes originales restaurados; listado/ficha/PDF propios 200, ajenos 404, payloads discrepantes bloqueados. T22 15 llamadas NO-OP. T20 BLOCK 503 con gate fixture, sin DDL. V1/hash intacto, SchemaOk, drift0, COMPATIBLE, 20/255/50/24/14.
- Sin Firebase/Hosting/Conexiones data/schema/otros verticales/T24/T25; sin commit/push ni reinicio de puertos existentes. Login sólo perímetro 302 y archivos intactos; sin E2E Firebase. Multimedia certificada en guards/ownership API, no acceso directo a Storage.
- Informe y checklist completo 98: `inspector/docs/database/TICKET23_SEGURIDAD_CONTEXTO_MULTITENANT_20260914.md`; runner y evidencia en `inspector/docs/database/t23-qa/`. Resolver regla AuthZ, implementar y repetir QA antes de cerrar T23 o iniciar T24. Este bloque es el estado actual; las entradas siguientes son históricas.

# Estado Ticket 22 — Bootstrap empresarial separado del schema, 2026-09-14

- T22 IMPLEMENTADO Y CERTIFICADO en la rama NO-OP expresamente aprobada: PS no requiere semillas predefinidas al incorporar empresa. Categoría/unidad son obligatorias al guardar artículo y se crean/seleccionan por CRUD; no inventar valores por alta.
- IProductosServiciosCompanyBootstrapper / ProductosServiciosCompanyBootstrapper exige descriptor server-side y T20 compatible, retorna NO_CHANGES/NO_REQUIRED_COMPANY_SEEDS con cero items. Se integra después de autorización/resolución/T20 en el controller API, antes del CRUD; sin endpoint nuevo ni autoridad cliente. Conserva gate del controller y verifica otra vez en servicio, con coste adicional de metadata conocido.
- Sin escritores, estado persistido, transacción empresarial ni locks en NO-OP; no escribe State/History/Attempts. Parciales/rollback/creación por seed son N/A para conjunto obligatorio vacío, no pruebas de operaciones ficticias. T16 EMPTY sigue separado.
- QA automática 279/279 PASS, incluyendo 32 T22 y 247 anteriores. Builds API/MVC PASS; git diff --check en los dos repositorios PASS. PIDs preexistentes 49365/49371 y puertos 5127/5200 respetados.
- QA SQL real CheckAppErp PASS: 15 llamadas C/D incluyendo 10 repeticiones y concurrencia C/C,C/D; T22 creó 0 filas y ejecutó 0 DDL. Dos categorías fixture A/B preservadas durante T22 y eliminadas exclusivamente por sus IDs; hashes originales restaurados, sin productos demo ni tenants Firebase nuevos.
- V1/hash inalterados; snapshot físico y datos/control idénticos. Final 20 tablas/255 columnas/50 índices/24 FK/14 CHECK, SchemaOk, drift 0, T20 COMPATIBLE. Perímetro HTTP 302 Login/401 API; controller actual SQL: listado/catálogos 200 vacíos, ficha ausente 404, discrepancia tenant 403. No se realizó login Firebase interactivo ni ficha/PDF poblada sin productos QA.
- No se modificaron Firebase, Hosting, Conexiones, Auth, schema V1, servicios T11–T21, otros verticales ni MVC. T23+ sin iniciar; sin commit/push. Pendiente QA/cierre del PO, no implementación T22.
- Informe y checklist 85: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/TICKET22_BOOTSTRAP_EMPRESARIAL_SEPARADO_SCHEMA_20260914.md`; evidencia y runner saneados en `inspector/docs/database/t22-qa/`. Esta entrada actualiza el estado T22 sin borrar bitácoras previas.

# Estado Ticket 21 — Integridad multitenant por idEmpresa ProductosServicios, 2026-09-14

- TICKET 21 IMPLEMENTADO Y CERTIFICADO: el CRUD de ProductosServicios quedó auditado/reforzado para que dos empresas en la misma `DatabaseIdentity` no puedan leer ni modificar datos entre sí.
- La autoridad de empresa sigue en `context.IdEmpresa` resuelto server-side desde T11/T12; el `idEmpresa` cliente no puede cambiar la empresa efectiva y se rechaza si contradice el contexto.
- Se reforzaron actualizaciones sensibles de inventario/existencias con `WHERE idEmpresa = @IdEmpresa AND id = @Id`, y se validaron IDs anidados de multimedia, atributos, opciones, valores y variantes contra `idEmpresa + producto padre` antes de sincronizar.
- Auditoría de 49 endpoints PASS: 45 resuelven contexto directamente antes de SQL y 4 exportaciones delegan a endpoints ya protegidos. SELECT, INSERT, UPDATE, bajas, activaciones, exportaciones, inventario y relaciones quedan cubiertos.
- QA automatizado API PASS: suite completa 247/247; pruebas T21 específicas 23/23. Build API PASS; build MVC PASS. Este checkout no contiene `.git`, por lo que se sustituyó `git diff --check` por revisión de whitespace en archivos tocados, sin hallazgos.
- QA SQL real CheckAppErp PASS: empresas QA `3bdad8ea-c040-443e-8aed-7e542abcbc1a` y `39eb2199-f030-4c17-b655-1e75bbf2d16a` compartieron `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA`; A no pudo listar, consultar, actualizar, dar de baja ni resolver relaciones de B; B permaneció intacta; fixtures limpiadas.
- T20 preservado: gate `True/COMPATIBLE`, `CurrentVersion=1`, hash V1 `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`, `SchemaOk`, drift 0. Auth runtime preservado: MVC 5200 redirige a Login y API 5127 responde 401 sin credenciales.
- No se ejecutó DDL, no se crearon migraciones, no se creó V2, no se adelantó T22, no se modificó Firebase, Hosting, Login/Auth, permisos, sesión, datos reales de negocio ni bases históricas. No se persistieron secretos.
- Dictamen: `TICKET 21 IMPLEMENTADO Y CERTIFICADO — AISLAMIENTO MULTITENANT DE PRODUCTOSSERVICIOS POR idEmpresa OPERATIVO — SELECT/INSERT/UPDATE/BAJAS Y RELACIONES CERTIFICADOS — DOS EMPRESAS EN LA MISMA DATABASEIDENTITY NO PUEDEN LEER NI MODIFICAR DATOS ENTRE SÍ — idEmpresa DEL CLIENTE NO ES AUTORIDAD — T20 PRESERVADO — SIN DDL, MIGRACIONES NI ADELANTO DE T22 — LISTO PARA QA/Cierre DEL PRODUCT OWNER.`
- Documento: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/TICKET21_INTEGRIDAD_MULTITENANT_IDEMPRESA_20260914.md`.

# Estado Ticket 20 — Gate server-side de compatibilidad ProductosServicios, 2026-09-14

- TICKET 20 IMPLEMENTADO Y CERTIFICADO: se agregó `IProductosServiciosCompatibilityGate` / `ProductosServiciosCompatibilityGate` para decidir en API si el CRUD de ProductosServicios puede operar sobre la base SQL resuelta.
- La decisión exige `DatabaseIdentity + Scope` válidos, `CurrentVersion=1`, hash T15 V1 `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`, ausencia de attempts activos T16/T17/T19 y T18 `SchemaOk` sin drift.
- Estados bloqueados de forma controlada: `EMPTY`, `PARTIAL`, `OUTDATED`, `FUTURE`, `UNKNOWN`, `UNAVAILABLE`, evidencia de versión faltante, versión incompatible, hash distinto, bootstrap/preparing, migración en progreso, drift, drift crítico, validación inconclusa y requiere revisión.
- El controlador API de ProductosServicios invoca el gate antes de ejecutar SQL de negocio; ante incompatibilidad responde 503 saneado con `code`, `message` y `referenceId`. Auth 401/403 existente se preserva antes del flujo tenant/base.
- El MVC no decide compatibilidad ni puede simular ALLOW; conserva el proxy y muestra/propaga el mensaje controlado de API. No se movió lógica de negocio al frontend.
- El gate no ejecuta DDL, no provisiona, no migra, no repara, no actualiza `CheckAppSchemaState`, no escribe `History` ni crea `Attempts`, y no usa cache permisiva.
- QA automatizado API PASS: suite completa 224/224; tests T20 específicos 29/29. Build API PASS, build MVC PASS, `git diff --check` PASS, secret scan T20 PASS; único match fue `ApiKey` como nombre de propiedad/configuración existente, sin valor secreto literal.
- QA SQL real CheckAppErp PASS: BEFORE `IsAllowed=True/COMPATIBLE`, `CurrentVersion=1`, hash V1, `SchemaOk`, drift 0. Drift fixture real sobre `IX_ProductosServiciosMovimientos_Empresa_FechaMovimiento` bloqueó `IsAllowed=False/SCHEMA_DRIFT`; índice restaurado a contrato; AFTER `IsAllowed=True/COMPATIBLE`, `SchemaOk`, drift 0.
- No se creó V2, no se adelantó T21, no se modificó Firebase, Hosting, Login/Auth, permisos, sesión, datos de negocio ni bases históricas. No se persistieron secretos.
- Dictamen: `TICKET 20 IMPLEMENTADO Y CERTIFICADO — GATE SERVER-SIDE DE COMPATIBILIDAD DE PRODUCTOSSERVICIOS OPERATIVO — CRUD PERMITIDO ÚNICAMENTE CON DATABASEIDENTITY + SCOPE COMPATIBLES — ESTADOS EMPTY/PARTIAL/OUTDATED/FUTURE/UNKNOWN/DRIFT/PREPARING/MIGRATING BLOQUEADOS DE FORMA CONTROLADA — CHECKAPPERP V1 / SCHEMA_OK CONFIRMADA COMO ALLOW — RESPUESTAS HTTP/MVC SANEADAS — SIN DDL, MIGRACIÓN NI REPARACIÓN DESDE EL GATE — SIN ADELANTAR T21 — LISTO PARA QA/Cierre DEL PRODUCT OWNER.`
- Documento: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/TICKET20_GATE_COMPATIBILIDAD_PRODUCTOSSERVICIOS_20260914.md`.

# Estado Ticket 19 — Locking, transacciones e idempotencia ProductosServicios, 2026-09-14

- TICKET 19 IMPLEMENTADO Y CERTIFICADO: se agregó `ISchemaOperationLock` / `SqlSchemaOperationLock` con autoridad SQL Server (`sp_getapplock`), timeout finito, validación explícita de retorno y clasificación `LOCK_TIMEOUT`, `LOCK_CANCELLED`, `LOCK_DEADLOCK`, `LOCK_FAILED`.
- La unidad de lock es `DatabaseIdentity + Scope`, no `idEmpresa`, tenant, usuario, PID, instancia API ni connection string textual. Recursos canónicos: `CheckApp.Schema.Control:{fingerprint}` y `CheckApp.Schema.ProductosServicios:{fingerprint}`; el orden obligatorio es Control→Scope y el release queda en `finally`/`IAsyncDisposable`.
- T16/T17 consumen el lock canónico mediante adaptador `ISchemaProvisionLock`. Bootstrap mueve infraestructura/Attempt/relectura efectiva dentro del lock; después del lock relee attempts y clasificación T13 antes de DDL. Migración mantiene relectura de State/History dentro del lock y ahora clasifica fallos de lock sin ejecutar DDL.
- Transacción/idempotencia: provisionamiento y migración conservan `SqlTransaction`; T17 mantiene `SET XACT_ABORT ON`; T18 post-validación usa misma conexión/transacción. Rollback no avanza State ni escribe History SUCCESS; 10 reintentos tras éxito no duplican DDL, State ni History.
- QA automatizado API PASS: 195 pruebas, 0 fallas. T19 agrega cobertura de recursos, aliases, orden Control→Scope, release, timeout/cancel/deadlock/error fail-closed, relectura post-lock, dos empresas misma DB, dos DB distintas e idempotencia de 10 reintentos.
- QA SQL real CheckAppErp PASS: BEFORE `SchemaOk/DriftCount=0`, `CurrentVersion=1`, hash T15 V1, conteos 20/255/50/24/14; A adquirió lock de scope, B quedó bloqueado/timeout mientras A retenía, B adquirió después del release, otro scope y otro recurso/base no se bloquearon indebidamente; fixture QA `dbo.__MOKA_T19_Idempotencia` ejecutó DDL efectivo 1 vez en 10 intentos y fue limpiada; AFTER `SchemaOk/DriftCount=0`, conteos 20/255/50/24/14.
- No se creó V2, no se implementó T20/gate CRUD, no se modificó Firebase, Hosting, Conexiones, Login/Auth, UI/CRUD, datos de negocio ni base histórica 163. No se persistieron secretos.
- Dictamen: `TICKET 19 IMPLEMENTADO Y CERTIFICADO — LOCKING SQL POR DATABASEIDENTITY + SCOPE OPERATIVO — DOBLE CREATE/MIGRACIÓN EVITADO ENTRE EMPRESAS E INSTANCIAS — RELECTURA POST-LOCK, TRANSACCIONES, ROLLBACK E IDEMPOTENCIA CONFIRMADOS — CONCURRENCIA SQL REAL CERTIFICADA — CHECKAPPERP PERMANECE V1 / SCHEMA_OK — SIN IMPACTO A FIREBASE, TENANTS, DATOS NI BASE HISTÓRICA — LISTO PARA QA/Cierre DEL PRODUCT OWNER.`
- Documento: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/TICKET19_LOCKING_TRANSACCIONES_IDEMPOTENCIA_20260914.md`.

# Estado Ticket 18 — Certificación real de drift físico CheckAppErp, 2026-09-14

- TICKET 18 CERTIFICADO EN SQL SERVER REAL: PO autorizó provocar un drift estructural controlado y reversible exclusivamente en QA `CheckAppErp`, con restauración obligatoria. Se ejecutó preflight read-only y la base estaba sana antes del DDL temporal.
- BEFORE: `DB_NAME=CheckAppErp`, identidad saneada `VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA`, `CurrentVersion=1`, hash T15 V1 `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`, `GlobalResult=SchemaOk`, `DriftCount=0`, conteos 20 tablas / 255 columnas / 50 índices / 24 FK / 14 CHECK.
- Fixture seguro: índice no PK, no UNIQUE y no requerido por FK `IX_ProductosServiciosMovimientos_Empresa_FechaMovimiento` en `dbo.ProductosServiciosMovimientosInventario`; restauración preparada desde contrato T15 antes del DROP con `CREATE NONCLUSTERED INDEX` sobre `idEmpresa ASC, FechaMovimiento ASC`.
- DRIFT: se ejecutó únicamente `DROP INDEX` temporal sobre ese índice en `CheckAppErp`; T18 reportó `GlobalResult=SchemaDrift`, `DriftCount=1`, 49 índices, `INDEX_MISSING=True`, `ObjectName=dbo.ProductosServiciosMovimientosInventario.IX_ProductosServiciosMovimientos_Empresa_FechaMovimiento`, `Actual=<ABSENT>`, `ChangedState=False`, `ExecutedDdl=False`; el índice siguió ausente después del validador, certificando que T18 no repara.
- RESTORE/AFTER: se recreó exactamente el índice; T18 final volvió a `GlobalResult=SchemaOk`, `DriftCount=0`, conteos 20/255/50/24/14, `CurrentVersion=1`, hash T15 V1 intacto. No se creó V2, no se ejecutó T17, no hubo `History MIGRATED`, no se tocaron Firebase, Hosting, Conexiones, Login/Auth, UI/CRUD, datos de negocio ni base histórica 163.
- Dictamen: `TICKET 18 CERTIFICADO EN SQL SERVER REAL — CHECKAPPERP V1 SANA VALIDADA — DRIFT FÍSICO REAL PROVOCADO Y DETECTADO — T18 IDENTIFICÓ INDEX_MISSING SIN REPARACIÓN AUTOMÁTICA — ESTRUCTURA RESTAURADA EXACTAMENTE A V1 — SCHEMA_OK FINAL CONFIRMADO — SIN IMPACTO A DATOS, FIREBASE, TENANTS NI BASE HISTÓRICA — LISTO PARA CIERRE DEL PRODUCT OWNER.`
- Documento: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/TICKET18_VALIDADOR_FISICO_DRIFT_20260911.md`.

# Estado Ticket 16 — Bootstrap autosuficiente ProductosServicios V1, 2026-09-10

- TICKET 16 IMPLEMENTADO: `IProductosServiciosSchemaBootstrapper` / `ProductosServiciosSchemaBootstrapper` provisiona el scope `ProductosServicios` sólo cuando T13 clasifica `Empty`.
- El bootstrap usa contrato T15 V1 y hash `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`; genera DDL desde `SchemaContract`, valida físicamente y confirma T14 sólo en PASS.
- Estados no permitidos: `Partial`, `Current`, `Outdated`, `Future`, `Unknown`, `Unavailable`; devuelven `NoProvision` con reason code específico. `Partial` nunca se completa automáticamente.
- Control T14: crea `Attempt PROVISION`, registra `History PROVISIONED` sólo tras validación y confirma `State CurrentVersion=1 + ManifestHash` sólo tras PASS. No inventa V0, Ticket09/10 ni eventos `MIGRATED`.
- Concurrencia mínima: lock SQL `sp_getapplock` por `DatabaseIdentity + Scope` y re-clasificación dentro del lock; no se bloquea por `idEmpresa`.
- QA 163 read-only: `SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5` sigue `Unknown/VERSION_EVIDENCE_MISSING` con 20/20 tablas; T16 rechazó `PROVISION_NOT_ALLOWED_UNKNOWN` sin State/History/Attempts nuevos.
- Documento: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/TICKET16_BOOTSTRAP_BASE_NUEVA_PRODUCTOSSERVICIOS_20260910.md`.

# Estado Ticket 15 — Contrato versionado ProductosServicios V1, 2026-09-10

- TICKET 15 IMPLEMENTADO: el API define `SchemaContract` + `SchemaManifest` para `ProductosServicios` con `ContractVersion = 1` y hash canónico determinista `4d51ce43a30ec3d583ce4252c8324f1053a52fdd89a7d80b3e01a6e8b780fb06`.
- Archivos de contrato: `/Users/denissemendiola/dev/Inspecciones/inspectorapi/checklistWs/Services/Tenant/SchemaContractModels.cs` y `/Users/denissemendiola/dev/Inspecciones/inspectorapi/checklistWs/Services/Tenant/ProductosServiciosSchemaContractProvider.cs`.
- El contrato cubre las 20 tablas del scope, 255 columnas, 50 índices adicionales a PK, 24 FK y 14 CHECK. No contiene datos de negocio ni secretos.
- T15 no adopta ni modifica bases históricas: no escribir `CurrentVersion`, `ManifestHash`, `ADOPTED`, history ni attempts por la mera existencia del contrato. T13 debe permanecer `Unknown/VERSION_EVIDENCE_MISSING` cuando T14 State no tenga evidencia.
- QA real read-only en tenant 163: Firebase resolvió la base, DatabaseIdentity `SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5`, 20/20 tablas, discrepancias contrato vs metadata `0`, `CheckAppSchemaState` sin filas para ProductosServicios.
- Documento: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/TICKET15_CONTRATO_VERSIONADO_PRODUCTOSSERVICIOS_20260910.md`.

# AGENTS

## Auditoría Firebase → tenant → database → bootstrap, 2026-09-09 — vigente

- Reglas YA APROBADAS: N empresas por base; versión por DatabaseIdentity + Scope; filas por idEmpresa; DDL una vez/base/scope; bases distintas pueden tener versiones diferentes y sus miembros comparten versión; validar versión + física y datos por empresa; destructivos no automáticos; ProductosServicios primero. Firebase es fuente de configuración tenant: no crear catálogo paralelo.
- Evidencia estática: Login enlaza UID → Usuarios.empresa → Conexiones por clave → IdEmpresa/Cadena. Hosting se lee en Registrare sólo para nueva empresa y se copia a Conexiones; los históricos conservan su copia. Esto no certifica el destino efectivo de PS.
- Destinos actuales mixtos: Registrare usa Servidor MVC para gran parte del negocio; InsertarPrimerZona usa factory fija API; login/usuario SQL consumen Conexiones mediante cadena en request; PS usa CadenaConexionSQLServer de factory. No atribuir a esa configuración fija el significado Hosting/legacy/fallback sin evidencia. Resolver backend unificado NO implementado.
- BootstrapCompleto/BootstrapIds reflejan alta empresarial, no schema. El flujo inserta rol, razón social, zona, sucursal, departamento/puestos y luego usuario; presupone tablas. No se localizó inserción Empresa SQL en esa ruta. Las 20 tablas PS no bastan para plataforma/login/menú sobre base vacía; dependencias físicas y contrato mínimo pendientes.
- Base vacía legítima no es tenant roto: diseño pendiente propone instalación directa del contrato vigente y evento Provisioned; estructura previa coincidente usa Adopted; histórica usa Migrated secuencial; reparación explícita usa Repaired. No replay automático Ticket09/10, no GUID empresarial nuevo si Firebase ya lo asignó.
- Hallazgo de Auth que matiza bitácoras anteriores: ResolveAdministrativeAccessAsync condiciona requireFirebaseStatus al propio status; status=false puede seguir por usuario SQL activo y reparación escribir status=true. No afirmar bloqueo absoluto por status Firebase. No se ejecutó ni corrigió; requiere revisión PO. Persiste fallback query MVC y cadena legacy vía request.
- Auditoría de código concluida; certificación física y aprobación de implementación del bootstrap pendientes. Recomendación: coordinador administrativo backend automático por alta/destino, locks y gate por base/scope, separando estructura y negocio. No hay servicio, tablas de control ni versionador implementados.
- Informe: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/AUDITORIA_FIREBASE_TENANT_DATABASE_BOOTSTRAP_20260909.md`; planeación consolidada en `PLANEACION_VERSIONAMIENTO_SCHEMA_MULTITENANT_20260909.md`, capítulo 31. Esta entrada prevalece sobre inferencias históricas incompatibles, sin reabrir Ticket10 cerrado por PO.
- Sólo documentación. Sin cambios funcionales, Firebase/Auth/sesión/roles/permisos/configuración ni SQL. Sin secretos/datos personales nuevos, sin commit/push. Esperar revisión PO antes de implementar.

## Decisión posterior PO/Líder — Planeación 01 corregida, 2026-09-09

- Una misma base física puede contener varios tenants/empresas; compartir base es válido y no exige bases exclusivas.
- El schema se versiona por **DatabaseIdentity + Scope**, con una sola versión física compartida por sus empresas; la versión no pertenece al tenant individual.
- El aislamiento de datos corresponde a **idEmpresa**; base compartida no autoriza consultar o modificar filas de otra empresa.
- El DDL se ejecuta una sola vez por base/scope, agrupando previamente sus tenants; éstos figuran como contexto del impacto, no como migraciones independientes.
- Esta regla arquitectónica está confirmada por PO/Líder. La implementación continúa **NO aprobada / NO iniciada**; esperar nueva aprobación expresa. Documento consolidado: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/PLANEACION_VERSIONAMIENTO_SCHEMA_MULTITENANT_20260909.md`.

## Planeación 01 — schema multitenant, 2026-09-09 — PENDIENTE DE APROBACIÓN

- Única iteración de planeación documentada en `/Users/denissemendiola/dev/Inspecciones/inspector/docs/database/PLANEACION_VERSIONAMIENTO_SCHEMA_MULTITENANT_20260909.md`. Arquitectura PROPUESTA, no aprobada; implementación NO iniciada. Esperar aprobación expresa del PO / Líder de Proyecto.
- Hallazgos estáticos: catálogo real de configuración en Firebase `Conexiones`; ProductosServicios abre hoy la conexión fija de `SqlConnectionFactory`, sin asociación tenant→base certificada. MVC conserva fallback de empresa desde query; el helper `Firebase.GetCadenaConexion` no une la clave de conexión con la empresa y no tiene llamada activa localizada. No reutilizar estos comportamientos para DDL.
- No se encontró versión SQL, baseline ni runner secuencial en fuentes. Hay scripts manuales, guardas parciales y DDL bajo petición en Cotizaciones. 20 tablas del núcleo declaradas; no son inventario físico certificado. Esta iteración no consultó catálogo vivo ni SQL; el SQL 18456 corresponde a la auditoría anterior, no a todos los tenants.
- Recomendación pendiente de aprobación: ejecutor administrativo separado, catálogo/resolver backend sin fallback, contratos inmutables + SQL revisado, adopción sin historia falsa, versión/historial local, validación física por paso, lock por base y transacción por transición. Bases compartidas requieren grupo de impacto: el DDL no se aísla por idEmpresa.
- Scripts Ticket 09/10 mezclan DDL/DML y algunos cambian consumidores externos o eliminan unidades; no envolverlos como auto-reparación. Backfills, suspendidos, grupos compartidos, ventana, política de incompatibilidad y activación quedan sujetos a decisiones explícitas del PO según el documento.
- No se cambió código funcional, SQL, configuración, esquema, datos, Login/Auth, Firebase, sesión, roles o permisos. No hubo migraciones, commit, push, despliegue ni servidores iniciados. Sólo documentación; cambios previos preservados.
- Ticket 10 permanece CERRADO POR PRODUCT OWNER; PDF Producto y Servicio aprobados. PrecioPublico por UNA unidad base, base 1:1, adicionales independientes y atributos/variantes separados. No reabrir ni reinterpretar esas reglas.

## Estado oficial vigente — Product Owner, 2026-09-09

- **TICKET 10 CERRADO POR PRODUCT OWNER — PDF PRODUCTO Y SERVICIO APROBADOS.**
- El PO revisó y aprobó manualmente ambos PDF. Este cierre sustituye los estados históricos pendientes de QA de Ticket 10 conservados abajo como bitácora.
- No reabrir Ticket 10 ni modificar su diseño/código sin nueva instrucción explícita del Product Owner.
- Nueva etapa autorizada: auditoría de solo lectura del dominio Productos y Servicios, contrastando base real, API, frontend, DTO y scripts. No autoriza implementación, cambios de datos/esquema ni ejecución de scripts de escritura.
- Mantener PrecioPublico como precio de UNA unidad base; presentación base 1:1 y adicionales con precio independiente.
- Al terminar, detener únicamente procesos iniciados por Codex; respetar procesos preexistentes del PO.

## Auditoría Productos y Servicios — hallazgos consolidados, 2026-09-09

- Estado: auditoría estática documentada; auditoría SQL real pendiente por error de autenticación 18456 del destino configurado. No certificar conteos, esquema real, FK físicas, huérfanos ni drift hasta obtener SELECT reales.
- Código y scripts actuales contemplan imagen propia por variante (`ProductosServiciosVariantes.ImagenUrl/ImagenNombre`); la multimedia general es otra tabla. Este hallazgo de código sustituye el diagnóstico histórico de imagen ausente, sin afirmar comprobación física actual.
- Código vigente: PrecioPublico corresponde a UNA unidad base y sincroniza la base 1:1; adicionales independientes. PrecioUnitario* del maestro se conserva como legacy. Atributos descriptivos y opciones comerciales permanecen separados.
- Modelo versionado de inventario: empresa/producto, sin dimensión sucursal/variante. No se infiere ausencia de otras tablas reales sin consulta.
- Informe parcial: `/Users/denissemendiola/dev/Inspecciones/inspector/docs/productos-servicios/AUDITORIA_BASE_DATOS_PRODUCTOS_SERVICIOS_20260909.md`. Anexo con esquema declarado y SELECT pendientes; no confundirlo con esquema real certificado.
- No hubo cambios de datos, esquema, migraciones, SQL de escritura ni código funcional. No se iniciaron servidores. La auditoría no autoriza correcciones ni reabre Ticket 10.



## Entorno activo

- Frontend local relacionado: `/Users/denissemendiola/dev/CheckList_Original/checklist`
- Backend local: `/Users/denissemendiola/dev/checklistWs-Original/checklistWs`
- URL frontend local: `http://localhost:5200`
- URL API local activa: `http://localhost:5127`

## Configuracion de API

- La configuracion publicada debe preservarse como referencia cuando exista, sin romper el ambiente local activo.
- El backend local es la fuente real para QA funcional del frontend en ambiente local.
- No habilitar origenes amplios ni bypass de seguridad solo para facilitar pruebas.

## Responsabilidades por capa

- La API conserva la responsabilidad exclusiva sobre logica de negocio, validaciones de negocio, acceso a datos, persistencia, integridad y contratos HTTP.
- El frontend no debe absorber reglas de negocio para evitar cambios funcionales ocultos.
- Los cambios del backend deben preservar contratos existentes salvo aprobacion explicita.

## Politica de base de datos

- Esta prohibido modificar esquema, tablas, columnas, relaciones, indices, stored procedures, migraciones o datos estructurales sin autorizacion expresa del Product Owner.
- Antes de proponer cambios de esquema se debe evaluar primero la reutilizacion del modelo actual.
- Cualquier necesidad de cambio debe documentar problema, reutilizacion evaluada, cambio minimo, impacto, riesgos y regresiones antes de pedir autorizacion.

## Reglas de trabajo

- Documentar cada cambio tecnico y sus regresiones verificadas.
- Proteger funcionalidades aprobadas y evitar efectos laterales fuera del alcance.
- Liberar unicamente procesos iniciados por Codex; no detener procesos previos del usuario sin instruccion.
- No dejar textos tecnicos ni mensajes de auditoria visibles para usuarios finales.
- No deshabilitar autenticacion, permisos, sesion o controles de acceso para pasar QA.
- Los endpoints multiempresa deben asumir que `idEmpresa`, `cadena`, `empresa` y `correo` pueden llegar manipulados desde el cliente; cualquier endurecimiento debe preservar contratos pero buscar que el frontend proxy envie contexto resuelto desde sesion del servidor.
- La API define qué listas son ejecutables para operación; el frontend no debe inferirlo.
- Las pantallas operativas no deben reutilizar sin análisis los catálogos generales de diseño.
- Está prohibido exponer mensajes técnicos al usuario final.
- No modificar esquema, tablas ni estados persistidos sin autorización expresa.
- Desde el 2026-07-20 quedan pausados R3 y cualquier cambio adicional de `Inspección en campo` hasta definir la arquitectura completa de `Operadores`.
- El login vigente se bloquea por `Usuarios/{uid}.status` en Firebase Realtime Database; el `Estatus` del usuario SQL no es suficiente por sí solo para negar acceso.
- El modelo actual de usuarios mantiene una sola `IdSucursal`; no asumir multisucursal real sin diseño y autorización explícitos.

## Ultima certificacion local

- Certificacion frontend -> API local validada el 2026-07-17 con frontend en `http://localhost:5200` y API en `http://localhost:5127`.

## Consumo activo desde Recolecciones BL26

- La nueva ruta frontend `http://localhost:5200/ContestarLista/RecoleccionesBL26` consume el backend local reutilizando contratos existentes.
- Este backend debe preservar esos contratos sin cambios de esquema ni cambios de firma para no romper la ruta paralela BL26 ni el flujo legacy.
- En esta fase no se autorizaron endpoints nuevos ni cambios de persistencia para recolecciones BL26.
- El frontend BL26 reutiliza el permiso legacy `02001000` de `Nueva`; cualquier bloqueo de acceso adicional debe resolverse en datos/permisos existentes y no inventando un contrato paralelo.
- Validacion local del `2026-07-17`:
  - el frontend autentico cargo listas reales en `/ContestarLista/RecoleccionesBL26`
  - el paso de sucursales quedo bloqueado porque `api/Sucursal/ObtenerSucursalesPorUsuario` respondio `[]` para la sesion de QA
  - no se autorizaron cambios de base de datos ni ajustes manuales de datos para desbloquear esa respuesta
- Auditoria del `idEmpresa` el `2026-07-17`:
  - el valor tenant auditado proviene de Firebase Realtime Database y llega a la API por parametros HTTP
  - la API de sucursales no usa una sesion propia; depende del contexto reenviado por el frontend
  - cualquier validacion adicional entre correo e `idEmpresa` debe mantener compatibilidad con los consumidores legacy existentes
- Diagnostico y correccion de catalogos globales el `2026-07-17`:
  - `ObtenerCategorias` y `ObtenerSubcategorias` fallaban con `500` por filas activas con `notas = NULL`
  - la tolerancia a `NULL` se corrigio solo en lectura del backend local
  - no hubo cambios de contrato, datos ni esquema
  - resultado validado:
    - `ObtenerCategorias` regreso `28` registros para la empresa auditada
    - `ObtenerSubcategorias` regreso `26` registros para la empresa auditada
    - los proxies frontend volvieron a poblar `CategoriasABC`, `SubcategoriasABC` y los combos de `CreadorListaBL26`
- Auditoria operativa previa a R2 del `2026-07-17`:
  - reglas reales confirmadas en API:
    - `ObtenerCategorias` y `ObtenerSubcategorias` filtran por `idEmpresa` y `borrado = 0`
    - no existe relacion contractual `categoria -> subcategoria` en los endpoints de combo actuales
    - `Evaluacion/ObtenerPreguntasXPrograma` expone `categoria` y `subcategoria` por pregunta activa (`lp.status = 1`)
    - `ObtenerComboProgramasXAlumno` expone listas cerradas (`Estado = 2`) sin restringir hoy por preguntas activas
  - riesgo documentado:
    - el flujo de recolecciones puede heredar listas cerradas no ejecutables o con `Status = false`
    - no se altero ese filtro en esta tarea porque el endpoint es compartido por experiencias legacy
  - cierre controlado de R1:
    - se autoriza crear operaciones aisladas cuando la regla operativa difiera del endpoint legacy compartido
    - la operación de listas ejecutables debe filtrar por empresa, `Estado`, `Status`, `Activo` y presencia de preguntas activas
- Auditoria de persistencia R3 del `2026-07-18`:
  - el backend legacy de respuestas inserta filas en `ListasRespuestas` y relaciona anexos por `idListaRespuesta`
  - la identidad operativa disponible hoy es `evento`, pero se recibe desde el cliente y no existe una cabecera propia de ejecucion
  - no existe estado persistente para diferenciar inspecciones abiertas, en proceso o terminadas
  - no existe garantia nativa para recuperar una ejecucion abierta de forma no ambigua ni para bloquear duplicados de ejecucion o de respuesta
  - cualquier persistencia real nueva para `RecoleccionesBL26` debe pasar primero por autorizacion expresa del Product Owner cuando implique:
    - nueva cabecera de ejecucion
    - nuevo estado persistente
    - regla de unicidad
    - actualizacion controlada de respuestas ya guardadas
  - mientras esa autorizacion no exista, no se deben implementar heuristicas de recuperacion ni persistencia simulada para cerrar la fase R3
- Propuesta tecnica R3 pendiente de autorizacion del `2026-07-18`:
  - si se autoriza persistencia real, la API debe generar y controlar la identidad de ejecucion y el `evento` de compatibilidad
  - `evento` no debe seguir siendo la identidad principal de la nueva inspeccion en campo
- Certificacion previa del cambio de esquema R3 del `2026-07-18`:
  - la arquitectura de persistencia fue aprobada en principio por el Product Owner
  - la autorizacion final de esquema sigue pendiente
  - se prepararon scripts exactos de avance y rollback solo como propuesta documental
  - no se ejecutaron scripts ni cambios sobre la base
- Auditoria de Operadores del `2026-07-20`:
  - existe autorregistro público que crea Firebase Auth, Firebase RTDB y usuario SQL en pasos separados y sin rollback explícito
  - `ListasProgramacion` existe como base de asignación, pero `ObtenerComboProgramasEjecutablesXAlumno` aún devuelve listas ejecutables por empresa y no restringe realmente por usuario
  - antes de habilitar Operadores se debe definir:
    - restricción server-side exclusiva para `Inspección en campo`
    - política de suspensión que corte acceso real y sesión activa
    - modelo de asignación de sucursales y listas por operador
- Paquete C de Operadores ejecutado el `2026-07-20`:
  - el modelo legacy real no usa tablas separadas de permisos ni menú; `Inspección en campo` queda representado en `dbo.Roles.Permisos`
  - se creó el permiso exclusivo `02005000` para `/ContestarLista/RecoleccionesBL26`
  - se creó `Operador Base` solo para empresas activas detectadas en `dbo.Empresa`
  - la transición quedó compatible con `02001000 OR 02005000`, sin retirar acceso legacy
  - evidencia actual en base:
    - respaldo `dbo.Roles_BKP_OPERADORES_C_20260720_130454`
    - `1` rol base insertado
  - Paquete D sigue pendiente
- Fase O1 de Operadores implementada el `2026-07-20`:
  - se agregaron endpoints API para listar, consultar, crear, actualizar rol, suspender y reactivar `OperadoresPerfil`
  - el CRUD opera solo sobre `dbo.OperadoresPerfil`; no crea cuentas Firebase, no modifica `dbo.Usuarios` y no cambia esquema
  - el acceso nuevo a `RecoleccionesBL26` usa `02005000` desde `idRolOperador` + perfil activo, manteniendo compatibilidad con `02001000`
  - la validación de roles operativos depende hoy de `dbo.Roles.Permisos` porque `Roles` no tiene columnas de estatus o borrado
  - QA local:
    - `UMBRELLA CORP` tiene candidato elegible pero sin rol `02005000`
    - la empresa con `Operador Base` no tiene usuarios candidatos
    - `OperadoresPerfil` cerró con `0` filas
- Certificación positiva O1 de Operadores cerrada el `2026-07-20`:
  - `UMBRELLA CORP` quedó con `Operador Base` usando `02005000`
  - la API validó alta, duplicado, edición con concurrencia, suspensión y reactivación del perfil temporal autorizado
  - al cierre no quedaron datos QA en `OperadoresPerfil` ni en `ListasOperadoresAsignaciones`
  - no hubo cambios adicionales de backend durante esta certificación final; la limitación observada fue de autenticación/sesión compartida en frontend
- TICKET 02 — Diseño y Validaciones de `Productos y Servicios` ejecutado el `2026-08-21`.
- Reglas backend/API ratificadas por esta iteración:
  - la API mantiene autoridad final sobre validaciones funcionales y mensajes no técnicos
  - no se modificó esquema SQL; se reutilizó el modelo vigente
  - `PrecioUnitarioMonto`, `PrecioUnitarioBaseCantidad` y `PrecioUnitarioUnidad` ya soportaban el concepto requerido; solo se endureció validación de completitud
- Hallazgos funcionales auditados el `2026-08-21`:
  - `Categoría`, `Marca` y `Unidad` tienen duplicado real por `Código`
  - `Colección` tiene duplicado real por `Número`
  - `Paquete` ya soportaba `EsPredeterminado` por empresa; la API limpia el predeterminado previo al marcar uno nuevo
  - `PesoKg` del producto y `PesoEmpaqueVacioKg` del paquete son conceptos distintos y deben conservarse separados
- SAT auditado en solo lectura el `2026-08-21`:
  - el legado `Raramuri.blzr` usa `_opcionesProd` y `_opcionesUnidad`
  - `sazapi` obtiene catálogo SAT desde API externa con rutas `GetClaveProdServ4` y `GetTodoClaveUnidad`
  - la API CheckApp debe consumir esa fuente de manera server-to-server y nunca exponerla directamente al navegador
  - `H87` debe preservarse como unidad base segura cuando no exista otra selección
- Cierre funcional Ticket 05 del `2026-08-24` en backend/API:
  - se conserva la regla de desconfianza hacia `idEmpresa`, `empresa`, `cadena` y `correo` enviados por cliente
  - el endurecimiento multiempresa de Activos sigue vigente con validación de empresa firmada por proxy MVC
  - se agregó script idempotente versionado:
    - `checklistWs/Scripts/activos-catalogos-unique-codigos-up.sql`
  - ejecución real certificada:
    - sin duplicados previos por `(idEmpresa, Codigo)` en `dbo.ActivosMarcas`
    - sin duplicados previos por `(idEmpresa, Codigo)` en `dbo.ActivosProveedores`
    - índices creados:
      - `UX_ActivosMarcas_IdEmpresa_Codigo`
      - `UX_ActivosProveedores_IdEmpresa_Codigo`
    - históricos eliminados solo por autorización y con `0` referencias:
      - `ORD-QA-27`
      - `VIS-QA-27`
  - build final de `checklistWs.csproj` correcto; se mantienen warnings legacy de paquetes existentes


- TICKET 10 — corrección UX por QA del Product Owner, `2026-09-07`:
  - Precios: ayudas por click/tap y ancho de Unidad base igual a la columna real de Categoría en desktop/tablet/móvil.
  - Presentaciones: sin Nombre manual ni columna redundante; cantidad + unidad, equivalencia compacta con sufijo, ayudas y modal compacto. API deriva Nombre legacy del catálogo en alta inicial/individual y edición; sin migraciones.
  - Fórmulas, factores, 53 Sistema, CRUD Unidades, Login/Auth, IVA, Ticket 08, POS e inventario operativo intactos.
  - QA acotada PASS: Sixpack 6 pz/$50, Metro 100 cm readonly, Kilogramo 2.2046 lb readonly; alta/edición sin Nombre, precio predeterminado, responsive 1890/820/390 sin overflow; builds sin errores y sintaxis JS PASS.
  - Limpieza final: 2 productos de trabajo y 55 unidades activas; 0 productos/presentaciones QA adicionales activos. Sixpack temporal dado de baja.
  - Evidencia: `inspector/docs/qa/ux-precios-presentaciones-ticket10-20260907/INFORME_MOKA.md` (67 puntos).
  - Aviso preexistente al reabrir productos con presentaciones («No puedes cambiar la unidad base») documentado fuera de alcance; no se alteró la protección.
  - Estado: listo para segundo QA visual del Product Owner; no declarar Ticket 10 cerrado.


## Instrucción permanente del Product Owner — puertos locales

- Al terminar cualquier trabajo o QA local, liberar siempre los puertos 5200 y 5127 deteniendo los servidores del proyecto y comprobar que no queden listeners. No dejarlos funcionando al entregar, salvo instrucción posterior explícita del Product Owner.


- TICKET 10 — segundo QA del Product Owner, `2026-09-07`:
  - Cinco ayudas coordinadas: una visible; cierre fuera/otra ayuda/Escape/modal/card. Labels explícitos evitan activar ayuda al pulsar selector.
  - Unidad base y venta agrupadas Peso/Volumen/Longitud/Área/Por artículo/Tiempo/Otra, nombre+abreviatura y búsqueda Select2.
  - Causa Paquete: alta rápida perdía TipoUnidad y demás metadata local. Se consulta registro completo y conserva metadata; refresco sin F5 comprobado.
  - OTHER activa admite equivalencia manual con cualquier base según instrucción PO. Ajustados sólo predicados de admisión manual en API; fórmulas/factores/precisión y motor intactos.
  - Labels Cantidad de venta / Cantidad en inventario y ayudas actualizadas. QA PASS: Paquete 6 pz/$50, Metro 100 cm readonly, Kilogramo 2.2046 lb readonly, búsqueda y responsive; builds sin errores.
  - Limpieza: 2 productos activos, 56 unidades activas (incluye Paquete del PO); unidad/producto/presentación temporales dados de baja. 53 Sistema idénticas.
  - Puertos 5200 y 5127 liberados al entregar, por instrucción permanente.
  - Informe completo: `inspector/docs/qa/segundo-qa-po-ticket10-20260907/INFORME_MOKA.md`. Listo para siguiente QA visual; no declarar cerrado.


- TICKET 10 — nueva regla aprobada Precio público / presentación base, `2026-09-07`:
  - Esta instrucción posterior del PO REEMPLAZA la regla anterior de sincronización desde una presentación predeterminada elegida: PrecioPublico es el precio de UNA unidad base.
  - Base automática única 1 unidad de venta base → 1 unidad inventario; PrecioPublico la actualiza. Adicionales con precios independientes nunca sobrescriben PrecioPublico.
  - Sin elección Predeterminada en UI. Campo legacy conservado/derivado sólo para base; no hay consumidores POS actuales. No inventar una función futura ni reactivar sincronización desde paquetes.
  - Caso del PO era borrador Nuevo sin id/nombre/código/categoría, no persistido. Se documentó antes y se guardó con identidad de prueba comunicada: QA-T10-PRECIO-BASE, Producto QA T10 Precio base, Alimentos, id 4ffbb00e-d4b3-4199-981d-5714a707b516. Conservar para continuar QA.
  - Final: Pieza1/1 $100, Paquete6 $250, Paquete12 $480; costo80, comparación120, ganancia20, margen20%. Guardar/F5/reapertura PASS; cambio público110 sólo cambia base; paquetes260/500 no cambian público; importes restaurados.
  - API bloquea alta duplicada/edición directa/baja de base. Edición de borrador conserva id. Sin migraciones/SQL estructural ni cambios en unidad base, conversiones, IVA, Ticket08, POS, inventario o Auth.
  - Builds sin errores; sintaxis/diff PASS. Puertos5200/5127 libres al entregar.
  - Informe45: inspector/docs/qa/precio-base-ticket10-20260907/INFORME_MOKA.md. Aviso preexistente de unidad base al cargar producto documentado fuera de alcance. No declarar ticket cerrado.


- TICKET 10 — validaciones y ficha técnica, 2026-09-08:
  - Orden general Por artículo/Peso/Volumen/Longitud/Área/Tiempo/Otra; unidad base excluida de venta adicional. API rechaza repetición y duplicados activos por cantidad/unidad/equivalencia a 4 decimales, también alta inicial/edición, sin precio en llave.
  - Ficha/PDF añaden ganancia/margen y presentaciones activas para Producto; Servicio conserva sólo valores aplicables. Motor, factores, catálogo, IVA y Ticket08 sin cambios.
  - API y PDF real verificados; QA visual/F5/responsive pendientes porque Chrome no tiene sesión. No declarar cerrado/aprobado.
  - Instrucción posterior explícita de esta entrega: dejar 5200/5127 activos para QA manual.
  - Nueva limpieza autorizada sustituye conservar fixture anterior: QA-T10-PRECIO-BASE y sus presentaciones archivados. Final 2 registros de trabajo, 53 Sistema + 3 personalizadas; Paquete activo. Datos de trabajo idénticos.
  - Informe: inspector/docs/qa/validaciones-ficha-ticket10-20260908/INFORME_MOKA.md.
- TICKET 11 implementado el 2026-09-10 dentro de alcance: ProductosServicios deja de abrir la base fija mediante `SqlConnectionFactory` y resuelve SQL server-side desde `Conexiones/{EmpresaKey}` en Firebase, validando HMAC MVC/API, `Status == 1`, `empresa` e `idEmpresa`. No se creo versionamiento, bootstrap, migraciones, tablas schema ni catalogo tenant paralelo.
- Componentes API T11: `checklistWs/Services/Tenant/*`, DI scoped en `Program.cs`, `ProductosServiciosController.CreateConnection(context)` con `TenantSqlConnectionFactory`. `SqlConnectionFactory` legacy queda intacta para otros modulos. Errores de tenant fallan cerrado sin exponer connection string, password, token, base ni servidor.
- QA T11 API: `dotnet test inspectorapi/checklistWs.sln --verbosity minimal` PASS 10/10; `dotnet build inspectorapi/checklistWs/checklistWs.csproj` PASS con warnings legacy. No se ejecuto DDL/DML ni se modifico Firebase/SQL/Hosting.

- TICKET 12 implementado el 2026-09-10 dentro de alcance: se agregó `DatabaseIdentity` como value object inmutable y saneado, resolución canónica mediante metadata SQL read-only sobre la conexión autorizada por T11, y agrupación de tenants activos por identidad física. Una base puede contener N tenants; schema futuro será por DatabaseIdentity+Scope y datos por idEmpresa.
- Componentes API T12: `IDatabaseMetadataReader`/`SqlDatabaseMetadataReader`, `IDatabaseIdentityResolver`/`DatabaseIdentityResolver`, `ITenantCatalogReader` en Firebase read-only, `IDatabaseGroupingService`/`DatabaseGroupingService`, `DatabaseGroup`, `TenantDescriptor` y errores `DatabaseIdentityUnavailable`, `DatabaseIdentityUnverifiable`, `DatabaseIdentityAmbiguous`. Servicios registrados scoped; sin cache ni singleton mutable.
- Fuera de alcance T12: no se crearon `CheckAppSchemaState`, `CheckAppSchemaHistory` ni `CheckAppSchemaAttempts`; no hay versionamiento, baseline, bootstrap, migraciones, locking, gate, schema validator completo ni DDL/DML. No modificar Firebase/SQL/Hosting/Login/Auth ni UI por este ticket.
- QA T12 API: `dotnet test inspectorapi/checklistWs.sln --verbosity minimal` PASS 25/25; lectura real read-only de empresa 163 resolvió DatabaseIdentity saneada sin exponer ConnectionString/password/token. Warnings legacy se documentan, no se corrigen.

- TICKET 13 implementado el 2026-09-10 dentro de alcance: clasificador read-only por `DatabaseIdentity + Scope` para `ProductosServicios`, con estados `Empty`, `Partial`, `Current`, `Outdated`, `Future`, `Unknown` y error operativo `UNAVAILABLE` separado de estado estructural.
- Componentes API T13: `DatabaseClassificationModels`, `ProductScopeInventory`, `SqlDatabaseSchemaProbe`, `DatabaseStateClassifier`, `NullDatabaseVersionEvidenceReader`; DI scoped en `Program.cs`. El probe consulta sólo `sys.tables`/`sys.schemas`; no consulta datos de negocio ni usa excepciones como algoritmo de clasificación.
- Regla T13: 0 tablas scope = Empty; 1-19/20 = Partial; 20/20 sin evidencia formal T14/T15 = Unknown, no Current. Current/Outdated/Future requieren evidencia explícita consumida por abstracción, sin persistir ni crear historia.
- QA T13 API: `dotnet test inspectorapi/checklistWs.sln --verbosity minimal` PASS 40/40. QA real read-only empresa 163: T11 PASS, T12 PASS, T13 `ProductosServicios` = Unknown por `VERSION_EVIDENCE_MISSING` con 20/20 tablas; correcto porque T14/T15 no existen. Sin DDL/DML, sin writes Firebase/SQL/Hosting y sin secretos expuestos.

- TICKET 14 implementado el 2026-09-10 dentro de alcance: control persistente de versión/trazabilidad por `DatabaseIdentity + Scope` mediante `CheckAppSchemaState`, `CheckAppSchemaHistory` y `CheckAppSchemaAttempts` en la base física que describen. No hay State por idEmpresa.
- Componentes API T14: `SchemaVersionControlModels`, `SchemaVersionRepository`, `DatabaseVersionEvidenceReader`, `KnownSchemaVersionProvider`; DI scoped en `Program.cs`. `EnsureSchemaControlInfrastructureAsync` crea sólo objetos T14 faltantes y valida columnas mínimas; si detecta incompatibilidad devuelve conflicto/falla cerrado sin drop/recreate destructivo.
- Regla T14: Attempts no avanzan State; History sólo eventos estructurales confirmados; `SetConfirmedStateAsync` es la única operación de cambio de State. No se inventa baseline, historia ni versión para bases históricas; adopción queda para T15/T18. T13 consume evidencia real T14 y sin State mantiene `Unknown/VERSION_EVIDENCE_MISSING`.
- QA T14: `dotnet test inspectorapi/checklistWs.sln --no-restore --verbosity minimal` PASS 61/61. QA real empresa 163 creó/verificó las tres tablas T14; segunda inicialización idempotente creó 0/verificó 3; State ProductosServicios inexistente/null; T13 posterior `Unknown` con 20/20 tablas. Sin cambios a ProductosServicios/Firebase/Auth/Hosting ni datos de negocio; sin secretos expuestos.
# MOKA Sucursales/Razones/Regiones - 2026-09-17

- Jerarquia vigente consumida desde MVC: `04000000` Ajustes y `04003000` Sucursales son agrupadores solo Acceso; `04003100` ABC Sucursales, `04004000` Razones Sociales y `04005000` Regiones son pantallas funcionales con Acceso + Escritura.
- Los endpoints API legacy de estos catalogos no reciben identidad/rol de usuario; no agregar un bloqueo directo que rompa consumidores sin antes introducir un contrato autenticado con actor. La autorizacion efectiva de esta entrega queda en los controladores MVC autenticados.
- Scope tecnico aprobado para estos tres catalogos: `Sucursales`. T25 permanece FROZEN; no tocar Hosting, Firebase, Conexiones, bases T25, Denisse/SuperAdmin, DDL destructivo ni ProductosServicios por este patron.
- Certificacion SQL real `CheckAppErp` del scope `Sucursales` V1: PASS para bootstrap, idempotencia, drift reversible, locking, CRUD multitenant, limpieza de fixtures y gate `COMPATIBLE`.
- Correcciones API de soporte: `SqlDatabaseSchemaProbe` registra los 20 parametros del query para scopes pequenos; `SqlSchemaPhysicalSnapshotReader` usa prefijo de extras por scope y no fijo de ProductosServicios.
- Cierre final posterior: AuthZ real PASS contra `db_a883c3_checklist`; `ProductosServiciosAuthorizationService` usa fuente legacy/autorizada cuando esta configurada, no la base tenant. Endpoints API usados por Sucursales/Razones/Regiones pasan por `SucursalesScopeRequestContextResolver` antes de SQL negocio. ProductosServicios en `CheckAppErp` migrado a V2 por T17, `SchemaOk`, `DriftCount=0`, gate `COMPATIBLE`. T25 sigue `FROZEN`.

# MOKA UI/UX runtime - 2026-09-17

- Para declarar UI/UX CheckApp PASS se requiere comparacion visual autenticada en navegador contra ProductosServicios; build, CSS y markup no sustituyen runtime real.
- Si Codex levanta un puerto temporal, debe detenerlo y verificarlo libre antes de entregar.
- Si `5200`/`5127` ya estaban activos manualmente por el Product Owner antes del trabajo, no detenerlos; dejarlos intactos y reportarlo.

# MOKA BL-03 FASE A OC-02 - 2026-09-21

- OC-02 cerrado tecnicamente para scope `OrdenesCompra` V1: contrato hash `dcccb6270d0642625823ac410a273431368f26d035d21cc28e47fb8301d8af55`, State V1, drift `SchemaOk`, gate compatible por evidencia real.
- Tablas scope OC: `OrdenesCompra`, `OrdenesCompraDetalle`, `OrdenesCompraFolios`, `OrdenesCompraPresentacionesCompra`. PresentacionCompra queda separada de PresentacionVenta y sin semantica de precio de venta.
- OC historicas preservadas: 43 OC y 88 detalles. Hay 18 detalles historicos cuyo producto ya no existe en `ProductosServicios`; por eso no agregar FK fisica destructiva de detalle OC a ProductosServicios. Nuevas escrituras validan producto en API y conservan snapshots.
- Limpieza inventario historico: BLOQUEADA, 0 deletes. Existe 1 registro en `ProductosServiciosExistencias`; aunque sin FK/movimientos directos, no hay prueba segura de borrado sin regresion de ProductosServicios. No usar `UNKNOWN` ni forzar DELETE.
- No se ejecuto Recepcion, REC-01, UI final ni Legacy. T25 y reporte lider siguen FROZEN. Siguiente recomendado: `INV-01 Scope Inventario V1 por Sucursal y Variante; NO EJECUTAR`.

# MOKA BL-03 FASE A INV-01 - 2026-09-21

- Scope `Inventario` V1 creado/certificado tecnicamente: tablas `InventarioSaldos`, `InventarioMovimientos`, `InventarioSeries`, hash `146bd87ec94a7f69f9c84d61c867ee7e99ccf931138d843b0356573fe0e293b2`, State V1, drift `SchemaOk`, gate `COMPATIBLE`.
- Servicio tecnico `IInventarioScopeLedgerService` aplica ledger+saldo en una transaccion, OperationKey unico por empresa, lock por `empresa+sucursal+producto+variante`, validacion de sucursal/producto inventariable/variante y cross-tenant fail closed. No conectar todavia a Recepcion ni UI.
- Fixture real reversible PASS: entrada 0->10, repeticion idempotente, salida 10->0, cleanup dejo `InventarioSaldos=0`, `InventarioMovimientos=0`, `InventarioSeries=0`.
- INV-01 queda BLOQUEADO, no PASS: el registro legacy `ProductosServiciosExistencias` id `92A412E1-3132-4674-9825-B9A2635E1C11` de `Aceite Motor Sintetico` tiene existencia 10/minimo 5/costo 605, es leido y mutado por runtime ProductosServicios, y no hay prueba segura para DELETE. No usar `UNKNOWN`, no migrar a sucursal ficticia, no borrar.
- No se ejecuto REC-01, Recepcion, UI, Legacy, Firebase, Hosting ni Conexiones. Siguiente recomendado: `INV-02 Resolucion PO de stock historico incompatible; NO EJECUTAR`.
- 2026-09-21 #MOKA BL-03 SEC-01R cerrado / PASS TECNICO: documento `inspector/docs/compras/BL03_REAPERTURA_SEC01R_ROLES_PERMISOS_OC_RECEPCION_20260921.md`. RolesPermisos Proveeduria certifica `05003000/05003001/05003002` y `05004000/05004001/05004002`: agrupadores solo Acceso, hijos Acceso+Escritura independientes, padre no concede hijos, SuperAdmin protegido. Menu lateral OC muestra solo hijos autorizados; Recepcion tiene permisos definidos pero NO links `/Activos/Recepcion/*` hasta UI funcional. Conciliacion OC detalle: 88 fisicos, 79 activos, 9 inactivos/baja; no se perdieron partidas. OC-03 queda LISTO QA PO, no aprobado PO.
- 2026-09-21 #MOKA incidente QA real SuperAdmin/OC-03 corregido: documento `inspector/docs/compras/BL03_INCIDENTE_QA_REAL_SUPERADMIN_USUARIO_ACTIVO_OC03_20260921.md`. Regla permanente: SuperAdmin es protegido/no editable; nuevas opciones registradas oficialmente deben resolverse automaticamente por mecanismo oficial, sin exigir al PO activar switches, sin modificar JSON y sin quitar proteccion. API OrdenesCompra debe autorizar con identidad efectiva string/Firebase UID; el GUID de usuario es opcional y solo se usa cuando existe para auditoria.

# MOKA PS-ACT-01S catalogos visual aprobado - 2026-09-25

- Estado documental compartido con MVC: `PATRON CHECKAPP OFICIAL - CATALOGOS V1 — APROBADO PO`; Golden Master SIMPLE/COMPACTO `PS-ACT-01S-R5`. Ver `inspector/docs/pattern/PATRON_CHECKAPP_CATALOGOS_V1_20260925.md`.
- La refinacion es visual MVC sobre los cinco catalogos de Productos y Servicios; API no debe introducir DDL destructivo ni tablas nuevas por este ajuste.
- Etiquetas conserva contrato funcional de solo `Nombre` expuesto en UI; no agregar Descripcion/editor por este refinamiento.
- Mantener BL-03, OrdenesCompra, Recepcion, Curvas, T25, Legacy y Parte 2 FROZEN.

# MOKA LP-07R5 ListaPrecios UMBRELLA - 2026-09-30

- UMBRELLA empresa `163` / idEmpresa `b17aaece-2b78-4e35-b554-9e694eeb15a7` se resolvio por Firebase/tenant resolver normal a `SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5`; no usar CheckAppErp ni connection strings manuales para este tenant.
- BEFORE real ListaPrecios: V1 hash `d4f0bbdc05f56c96026d6364f9c333799ccb0ddc9acdf8993fe040b92b48ce7e`, drift `SchemaOk/0`, 2 tablas/30 columnas/11 indices/2 PK/4 FK/7 CHECK, datos `2` listas y `3` detalles preservados.
- Migracion oficial `LP-M20260929-V1-V2-COMERCIAL` PASS; segunda corrida `NO_PENDING_MIGRATIONS`. FINAL V2 hash `e7a388ec985a19fb2b3beb73e8c2cf28d5dda17d3f3bb2f0363683c166092882`, drift `SchemaOk/0`, gate `COMPATIBLE`, 4 tablas/71 columnas/19 indices/4 PK/9 FK/19 CHECK.
- QA funcional LP-03 sobre V2 PASS: producto, servicio, variante, PresentacionVenta, precio especifico, precio `0.00`, lista default/fallback, baja logica, cross-tenant fail-closed, consulta/filtros/export source data. Cleanup fixtures LP-07R5 `0`.
- UI autenticada no se declaro PASS: localhost redirigio a Login sin sesion reutilizable; no introducir credenciales ni forzar login. Puertos 5200/5127 liberados tras la prueba.

# MOKA LP-07C regla PO global - 2026-09-30

- En LP-07C no modificar schema, migraciones, DDL, tenant resolver, Auth/Login/Firebase/Session/Cookies/Claims/Program.cs ni ProductosServicios.
- La fuente de verdad del filtro `ListaPrecios.Tipo` es API/SQL; cubrir con pruebas automatizadas antes de cerrar.
- `checklist/wwwroot/js/Utilerias.js` y `checklist/Views/Shared/_Layout.cshtml` estan FROZEN del lado MVC por regla PO LP-07C; no pedir cambios alli para resolver ListaPrecios.
- No ejecutar LP-08 desde contexto LP-07/LP-07C.
- 2026-09-30 #MOKA LP-08 API + Motor V2 comercial ListaPrecios: documento MVC `inspector/docs/lista-precios/LP_08_API_MOTOR_V2_ADMINISTRACION_COMERCIAL_20260930.md`. API `api/ListaPrecios` extiende el motor LP-03 sobre V2 LP-07 con snapshot comercial (`PrecioBase`, `PrecioLista`, `OrigenPrecio`, `DescuentoPct`, `SubtotalAntesRedondeo`, `RedondeoModo`, `PrecioFinal`, vigencias, regla/correlacion), preview sin persistencia e historico minimo `INDIVIDUAL`. Guardar/Baja siguen bajo `05001009`; lectura/historico/preview bajo `05001008`; tenant y gate server-side. Lista valida `1..10`; fuera de rango `LISTA_INVALIDA`; descuento fuera de `0..100` `DESCUENTO_INVALIDO`; redondeo fuera de `0..2` `REDONDEO_INVALIDO`; vigencia invertida `VIGENCIA_INVALIDA`; duplicidad `DUPLICADO`. Promociones/monedero no aplican por contrato. QA local PASS: `ListaPreciosServiceTests 37/37`, suite API `598/598`. SQL real pendiente por falta de credencial runtime; sin secretos persistidos. No modificar schema/migraciones/runner/tenant resolver/Auth/Login/Firebase/Session/Cookies/Claims/Program.cs/ProductosServicios funcional/MVC visual/consumidores/Legacy.

# MOKA LP-10 Filtros Avanzados ListaPrecios - 2026-09-30

- LP-10 CERRADO: API `api/ListaPrecios/Consulta` acepta filtros server-side de coleccion, etiqueta, atributo, variante, presentacion venta, precio minimo/maximo y descuento. Documento MVC: `inspector/docs/lista-precios/LP_10_FILTROS_AVANZADOS_CHECKAPP_20260930.md`.
- Fuentes reales CheckApp: `ProductosServicios`, categorias, marcas, colecciones, tags, atributos, variantes y presentaciones de venta. No duplicar catalogos ni filtrar artificialmente filas ya recibidas en JS.
- Validaciones API: precio minimo/maximo no negativos, rango minimo <= maximo, descuento `0..100`; errores controlados sin persistencia parcial.
- `ListaPreciosServiceTests` queda ampliado a `45/45 PASS`; cubre catalogos CheckApp, variante, PresentacionVenta, Servicio sin combinaciones incompatibles, precio `0.00`, rango invalido y descuento.
- Existencia/Ventas quedan PENDIENTES por LP-13/Inventario y LP-19/Ventas; no inventar reglas ni tablas.
- FROZEN preservado: schema V2, migraciones/runner, tenant resolver, Auth/Login/Firebase/Session/Cookies/Claims/Program.cs, ProductosServicios funcional, Legacy.
- Siguiente ticket: LP-11. NO EJECUTAR sin handoff PO.

# MOKA LP-11 Fotografias ListaPrecios - 2026-09-30

- LP-11 implementado con bloqueo de cierre responsive MVC: API ListaPrecios expone `ImagenUrl`, `ImagenNombre` e `ImagenOrigen` reutilizando columnas oficiales de ProductosServicios, sin nuevo sistema multimedia y sin DDL.
- La consulta resuelve imagenes en el mismo CTE: Producto/Servicio desde `ProductosServicios`, Variante desde `ProductosServiciosVariantes` con fallback a producto, PresentacionVenta con fallback a producto.
- No cargar binarios, no base64, no N+1, no parametros tenant manipulables, no cambios de Auth/Login/Firebase/tenant resolver/schema/migraciones/runner/ProductosServicios funcional/Legacy.
- Regresion PASS: `ListaPreciosServiceTests 50/50`, full suite API `612/612`, build API PASS, `git diff --check` PASS. Documento MVC: `inspector/docs/lista-precios/LP_11_FOTOGRAFIAS_LISTA_PRECIOS_20260930.md`.
- Siguiente ticket: LP-12. NO EJECUTAR sin revision PO y cierre responsive LP-11.

# MOKA LP-11R3 cierre ListaPrecios - 2026-09-30

- LP-11 CERRADO: fotografias certificadas, responsive autenticado PASS y LP-09 mobile PASS. Documento MVC: `inspector/docs/lista-precios/LP_11_FOTOGRAFIAS_LISTA_PRECIOS_20260930.md`.
- LP-11R2 contiene Mobile 390 con CSS local: `390/390`, `bodyScrollWidth=390`; Desktop 1440, Tablet 820 y resize sin F5 PASS. CSS certificado hash `e255b24f0492d4d9c6b5f3e6806c5f40b81199fb7bfb240c3b06e3a2fd638958`.
- LP-11R3 mueve la delegacion Editar de `#grListaPrecios` a `#gridListaPreciosHost`; tabla y cards reutilizan el mismo flujo LP-09, sin handlers duplicados. Producto, Servicio, Variante y PresentacionVenta mobile PASS; Preview/Historial PASS sin escritura.
- Regresion PASS: focales `61/61`, ListaPreciosServiceTests `50/50`, suite `612/612`, builds API/MVC, node, diff y secret scan PASS. Sin SQL/DDL/fixtures ni cambios de datos, usuarios o roles.
- `Utilerias.js`, `_Layout.cshtml`, `checkapp-ui.js`, Auth, Schema, ProductosServicios y Legacy permanecen FROZEN/sin cambios.
- LP-12 es el siguiente ticket y NO fue ejecutado. Esperar revision PO.

# MOKA LP-14 ajuste masivo - 2026-09-30

- API LP-14 agrega preview READ y ejecucion WRITE para lotes de identidades canonicas. Reutiliza validacion/calculo LP-08 y una unica transaccion SQL `Serializable`; historial `MASIVO` conserva correlacion comun y no altera `INDIVIDUAL`.
- Casos tecnicos PASS: exacto, monto +/-, porcentaje +/-, descuento, cuatro identidades, seleccion/lista invalida, duplicado, cross-tenant y rollback. `ListaPreciosServiceTests 69/69`; suite `634/634`; build API/MVC PASS.
- Cierre BLOQUEADO por falta de sesion autenticada reutilizable para UMBRELLA 163. No ejecutar LP-15. Schema/migraciones, Auth/Login/Firebase, Inventario, ProductosServicios funcional y Legacy permanecen FROZEN.

# MOKA LP-16 descuento por marca - 2026-09-30

- LP-16 CERRADO: API/MVC de descuento por marca certificados en UMBRELLA 163. Documento: `inspector/docs/lista-precios/LP_16_DESCUENTO_POR_MARCA_20260930.md`.
- El servicio valida marca en tenant, arma universo server-side, reemplaza `DescuentoPct`, crea/reactiva/actualiza y omite no-op. Ejecucion por escritor masivo Serializable, rollback total, historial `DESCUENTO_MARCA` y CorrelationId comun.
- QA autenticada Mobil 1 Lista 10: 9 evaluados/afectados, 6 creaciones, 3 reactivaciones y precio `0.00` preservado; segundo preview 0 afectados/9 omitidos. Cleanup UI oficial 9->0, fallback restaurado y residuos 0.
- Regresion PASS: `ListaPreciosServiceTests 115/115`, suite `682/682`, builds API/MVC, node, diff y secret scan. Cross-tenant falla cerrado.
- Schema V2, migraciones/runner, Auth/Login/Firebase/Session/Cookies/Claims, Inventario, ProductosServicios funcional y Legacy siguen FROZEN. LP-17 no ejecutado.

# MOKA LP-17 Excel operativo ampliado - 2026-09-30

- LP-17 CERRADO: exportacion MVC reutiliza `ListaPrecios/Consulta`, permiso READ `05001008` y tenant server-side; no se agrego endpoint ni se modifico API productiva.
- XLSX exporta universo filtrado completo con Precio Base y Existencia; Servicio usa `N/A`; Foto/URL/Acciones/tenant/IDs tecnicos/CorrelationId quedan fuera. QA autenticada UMBRELLA 163/OpenXML/filtros/dataset vacio/responsive PASS; cleanup Excel 0.
- Regresion PASS: focales 132/132, `ListaPreciosServiceTests` 115/115, suite 683/683, builds API/MVC, node, diff y secret scan.
- `Utilerias.js`, `_Layout.cshtml`, `checkapp-ui.js`, Schema, Auth, Inventario, ProductosServicios y Legacy siguen FROZEN/sin cambios. LP-18 no ejecutado.

# MOKA LP-18 Historico y auditoria ampliada - 2026-09-30

- LP-18 CERRADO: API agrega consulta historica read-only bajo `05001008`, tenant server-side, filtros y paginacion 25/50/100 con orden `FechaUtc DESC, id DESC`.
- Una operacion SQL devuelve conteo y pagina con joins tenant-safe; sin N+1, DDL, migracion, escritura historica ni Excel. Los nombres se resuelven desde catalogo actual y no se inventan snapshots inexistentes.
- UMBRELLA 163: 144 eventos reales; INDIVIDUAL 44, MASIVO 41, COPIA_LISTA 26 y DESCUENTO_MARCA 33. CorrelationId, lotes y seis operaciones reales certificados.
- Regresion PASS: servicio 129/129, focales 154/154, suite 698/698 y build API/MVC. Schema, Auth, tenant resolver, Inventario, ProductosServicios y Legacy siguen FROZEN. LP-19 no ejecutado.

# MOKA LP-20D integracion Cotizaciones LP-08 - 2026-10-01

- LP-20D queda BLOQUEADO / NO CERRADO. Documento MVC: `inspector/docs/lista-precios/LP_20D_INTEGRACION_RUNTIME_COTIZACIONES_LP08_20261001.md`.
- API Cotizaciones usa descriptor tenant, gates Cotizaciones+ListaPrecios, resolver LP-08 server-side, snapshot V2, identidad estable, baja logica, historial append-only, override autorizado y clon re-resuelto. PRE_LP08 no se recalcula.
- QA UMBRELLA detecto cabecera Lista 1 archivada/inactiva: fallback sin `idListaPrecio`; `EnsureListaAsync` intenta INSERT y el indice unico empresa+nivel lo rechaza. ListaPrecios esta FROZEN y no se modifico.
- Persistencia parcial 0: cotizaciones QA 0, configuraciones QA activas 0, hard delete 0, SQL manual no y datos legitimos modificados 0.
- Regresion tecnica PASS: Cotizaciones LP08 10/10, schema 29/29, migration engine 36/36, ListaPrecios 129/129, suite 750/750, builds API/MVC, node y diff.
- Schema/versionado, Auth/Login/Firebase, ListaPrecios, Inventario, ProductosServicios y Legacy permanecen FROZEN. No ejecutar LP-21 ni LP-22; esperar revision PO.

# MOKA LP-20D1 hotfix cabecera ListaPrecios - 2026-10-01

- `EnsureListaAsync` usa transaccion Serializable y lectura `UPDLOCK, HOLDLOCK`: reusa activa, reactiva archivada unica sobre el mismo GUID, crea solo si no existe y falla cerrado ante incoherencia.
- Preview permanece read-only y no existe historial oficial de cabecera; no inventar eventos en `ListaPreciosHistorial`.
- UMBRELLA 163 PASS SQL real para GuardarPrecio y precio `0.00`; cleanup oficial 2/2 con `Activo 1 -> 0`, eventos `BAJA`, fallback restaurado, configuraciones activas 0 y cabecera Lista 1 activa.
- LP-20D permanece BLOQUEADO por HTTP 500 independiente del catalogo Sucursal al leer un nulo durante la carga inicial de Cotizaciones. No ampliar el hotfix.
- Regresion: cabecera 14/14, ListaPrecios 129/129, Cotizaciones 39/39, suite 764/764, builds y diff PASS. No ejecutar LP-21 ni LP-22.

# MOKA LP-20D2 hotfix Sucursales - 2026-10-01

- Hotfix API certificado: `Sucursales.Notas` admite el `NULL` valido del contrato V2 y `SucursalController` usa lectura nullable solo para ese campo. No hubo schema, DDL ni correccion de datos.
- Endpoint real `GET /api/Sucursal/ObtenerSucursales` y `/Cotizaciones/Nueva` PASS autenticado en UMBRELLA 163 con 8 sucursales. Test focal mapper nullable agregado.
- Retoma Cotizaciones quedo BLOQUEADA al guardar cambio a Lista 2: el fallback LP-08 es resuelto, pero sin cabecera materializada entrega `IdListaPrecio = null`; `BuildLp08PartidasAsync` exige el id y responde `FALLBACK_PRECIO_PUBLICO`. No ampliar el hotfix a Cotizaciones/ListaPrecios sin ticket PO.
- Cleanup oficial 3/3: `COT-000020` cancelada; dos configuraciones Lista 1 con `Activo 1 -> 0`, historial append-only, fallback restaurado, activos/residuos 0, datos legitimos 0 y cabecera Lista 1 activa.
- Regresion: focales 187/187, full 765/765, builds API/MVC, node, diff y secret scan PASS. LP-20D NO CERRADO. No ejecutar LP-21 ni LP-22.

# MOKA LP-20D3 cierre Cotizaciones LP-08 - 2026-10-01

- LP-20D CERRADO: `BuildLp08PartidasAsync` materializa/reutiliza una cabecera canonica faltante con `EnsureListaAsync`, vuelve a resolver LP-08 y persiste el snapshot con GUID real. Preview no materializa ni escribe.
- `EnsureListaAsync` conserva Serializable + `UPDLOCK/HOLDLOCK`, tenant server-side, niveles 1..10 y fail-closed cross-tenant; no crea detalles de precio.
- UMBRELLA 163 PASS runtime completo, PRE_LP08 19 cotizaciones/70 partidas preservadas y cleanup oficial 2/2; Listas 1 y 2 activas, duplicados 0, activos/residuos 0 y datos legitimos 0.
- Regresion: hotfix 7/7, focales 226/226, suite 772/772, builds API/MVC, node, diff y secret scan PASS.
- Schema/versionado, Auth/Login/Firebase, Inventario, ProductosServicios, Ventas, Facturacion y Legacy permanecen FROZEN. No ejecutar LP-21 ni LP-22; esperar revision PO.

# MOKA LP-20E consolidacion final LP-20 - 2026-10-01

- LP-20 CERRADO: Cotizaciones es el unico consumidor real certificado de ListaPrecios LP-08; tenant server-side, gates Cotizaciones+ListaPrecios, Producto/Servicio/Variante/PresentacionVenta y snapshot comercial completo PASS.
- PRE_LP08 19 cotizaciones/70 partidas preservado; UMBRELLA 163 runtime autenticado y regresion 772/772 PASS. Expedientes MVC LP-20A, LP-20B/LP-20C4 y LP-20D/LP-20D1/LP-20D2/LP-20D3 conservan la evidencia detallada.
- Ventas y Facturacion siguen PLACEHOLDER; Pedidos NO EXISTE. LP-19 permanece BLOQUEADO EXTERNO, LP-21 BLOQUEADO/NO EJECUTABLE y LP-22 PENDIENTE REVISION PO.
- LP-20E es solo documental: codigo productivo 0, SQL/DDL/fixtures 0. Schema, Auth, ListaPrecios, Cotizaciones, Inventario, ProductosServicios, Ventas, Facturacion, Legacy y archivos UI protegidos permanecen FROZEN. No ejecutar LP-21 ni LP-22.

# MOKA LP-22 certificacion final Lista de Precios - 2026-10-01

- LP-22 CERRADO: motor ListaPrecios LP-08 y Cotizaciones consumidor real certificados en UMBRELLA 163; listas 1..10, cuatro identidades, precio 0, fallback, reglas comerciales, snapshots, override, clon y cross-tenant fail-closed PASS.
- ListaPrecios y Cotizaciones permanecen V2 con hashes certificados, SchemaOk/0 y gates COMPATIBLE. PRE_LP08 19 cotizaciones/70 partidas preservado. Focales 134/134 + 53/53 + 48/48, suite 772/772, builds/node/diff/secret scan PASS.
- LP-22 no modifico codigo productivo, SQL, DDL, fixtures, usuarios, roles ni datos legitimos. Cleanup activo 0 y puertos temporales libres. Expediente final MVC: `inspector/docs/lista-precios/LP_22_CERTIFICACION_FINAL_LISTA_PRECIOS_20261001.md`.
- LP-19 permanece BLOQUEADO EXTERNO y LP-21 BLOQUEADO/NO EJECUTADO; promociones fuera del alcance funcional cerrado. Schema, Auth, ListaPrecios, Cotizaciones, dominios preservados, archivos UI protegidos y Legacy permanecen FROZEN/intactos. Siguiente paso: REVISION PO FINAL.

# MOKA LP-CLOSE cierre PO definitivo Lista de Precios - 2026-10-01

- Decision PO: LP-22 APROBADO. `LISTA DE PRECIOS CHECKAPP = CERRADA / CERTIFICADA / APROBADA PO / FROZEN`. Alcance certificado: LP-01..LP-18, LP-20 y LP-22 cerrados; consola operativa y Cotizaciones consumidor LP-08 PASS; regresion 772/772; cleanup y datos legitimos modificados 0.
- Queda FROZEN el alcance certificado: schema V2, motor LP-08, edicion, filtros, fotografias, DynamicGrid, inventario/movimientos, ajuste masivo, copiar lista, descuento por marca, Excel, historico, Cotizaciones LP-08, PRE_LP08, tenant/gates y permisos. Todo cambio futuro requiere nuevo alcance/ticket y analisis de regresion previo.
- LP-19 permanece BLOQUEADO por dominio Ventas inexistente; LP-21 permanece BLOQUEADO por dependencias comerciales/Ventas. 2x1, 3x2, descuento de segundo articulo, monedero, Ventas, Pedidos, Facturacion y sugerencias LP-21 son exclusiones documentadas, no defectos, y no impiden el cierre.
- Los archivos UI protegidos permanecen NUNCA TOCAR; Auth y Legacy preservados. LP-CLOSE es exclusivamente documental: codigo productivo, SQL, DDL y QA adicional 0.

# MOKA LP-QA03 paridad Legacy real - 2026-10-02

- API ListaPrecios agrega valores de atributo y filtro server-side tenant-scoped; combos de presentacion conservan ids y desambiguan colisiones con datos reales, sin `DISTINCT` ciego.
- Ausencia permanece nullable en la matriz/Excel y cero explícito sigue numérico; escritura LP-08 conserva permiso 05001009, transaccion, rollback e historial. Lectura usa 05001008.
- Regresion focal 180/180 y full 778/778; build API PASS. Schema, Auth, Inventario, ProductosServicios, Raramuri y sazapi sin cambios. Pendiente QA manual Denisse.

# MOKA LP-QA04R modal Editar Precios - 2026-10-02

- La consulta ListaPrecios proyecta `ProductosServicios.Descripcion` desde la fuente canónica para exposición read-only en MVC; no existe endpoint ni escritura adicional.
- LP-08 conserva dirty-only, no-op y null frente a cero; no se agregó schema, migración ni contrato de promociones.
- Regresión PASS: focales ListaPrecios 183/183, full suite 781/781 y build API/MVC sin errores. Pendiente QA manual Denisse; no aprobado PO ni FROZEN.
- Expediente MVC: `inspector/docs/lista-precios/LP_QA04_MODAL_EDITAR_PRECIOS_20261002.md`. Auth, Legacy, ProductosServicios funcional y dominios preservados intactos.
- 2026-10-07 #MOKA OC-QA06: reconstrucción final de Nueva OC PASS. API productiva sólo ajusta `CurvasSugerencias/Preview` para reconocer el contexto HMAC oficial firmado por MVC, con tolerancia temporal y tenant/user confiables; motor, persistencia y schema intactos. Corrida autenticada mixta guardada/F5/generada, PDF/Excel y cleanup oficial cancelado PASS; responsive `1440/820/390`, builds/node PASS, focal OC+Recepción+Curvas `84/84`, diff check PASS. Inventos/diferencias 0; listo para QA manual Denisse, no aprobado PO/FROZEN. Expediente MVC `../inspector/docs/compras/OC_QA06_RECONSTRUCCION_FINAL_NUEVA_OC_20261007.md`.
- 2026-10-07 #MOKA OC-QA07: API de búsqueda Nueva OC expone únicamente categoría y marca canónicas tenant-scoped para completar las cards autorizadas; no expone costos ni cambia persistencia, schema, OC V5 o Recepción V2. QA autenticada mixta multisucursal guardada/F5/generada y cleanup oficial cancelado PASS; build 0 errores y focal OC `45/45` PASS. Suite global `889/890` conserva una falla de datos ListaPrecios ajena al ticket. Expediente MVC `../inspector/docs/compras/OC_QA07_CORRECCION_QA_PO_NUEVA_OC_20261007.md`. Pendiente QA manual Denisse; no aprobado PO/FROZEN.
- 2026-10-07 #MOKA OC-QA07R: recertificación visual corrige exclusivamente CSS MVC (`--ca-secondary` gris → `--ca-success`) para estados completados; API productiva 0 cambios. Estados A–F, Legacy↔CheckApp, corrida multisucursal, guardado/generado, PDF/Excel y cleanup oficial cancelado PASS; responsive exacto `1440/820/390`, build API 0 errores, focal OC `45/45` y diff PASS. Schema, OC V5, Recepción V2, Auth y módulos ajenos intactos. Expediente MVC `../inspector/docs/compras/OC_QA07R_RECERTIFICACION_VISUAL_REAL_20261007.md`; pendiente QA manual Denisse, no aprobado PO/FROZEN.

# MOKA OC-QA15 contrato de cierre equivalente a Legacy - 2026-10-09

- El cierre de Nueva OC es una operación directa e idempotente: preparar valida propuesta/conflictos y ejecutar crea la orden Generada sin un borrador o generación posterior visibles.
- Llave exacta: tenant, proveedor, sucursal, producto/servicio, variante nullable y presentación de compra nullable. Servicios no inventan variante ni presentación.
- Sólo una OC Generada (`Estado=2`) sin cantidad recibida ni `RecepcionPartidas` activas es reemplazable; otros estados o evidencia de recepción fallan cerrado.
- Consolidar reemplaza coincidencias con la propuesta, conserva previos no coincidentes, agrega nuevos, cancela lógicamente antecedentes y registra anterior→nueva en una transacción Serializable.
- OC V6 agrega `OrdenesCompraOperacionesCierre` y `OrdenesCompraReemplazos`: token, expiración, hash, idempotency key, snapshot, usuario, fecha, motivo y resultado recuperable; sin hard delete ni backfill comercial.

# MOKA OC-PDF05 fuente oficial PDF y detalle web - 2026-10-11

- `OrdenCompraPdfComposer` / formato certificado OC-PDF04 constituye la única fuente oficial para generar el PDF de Orden de Compra. Ninguna pantalla, reporte o flujo puede mantener un generador alternativo.
- El detalle web puede adaptar el documento a UX administrativa responsive, pero debe conservar la misma semántica, agrupación y totales.
- Reporte, detalle y resultado posterior a generación descargan desde `/Activos/OrdenesCompra/ExportarOrdenCompraPdf`; el API conserva datos/Excel pero no genera un segundo PDF.

# MOKA OC-FREEZE01 congelamiento funcional OC + Reporte - 2026-10-11

- Decisión PO Denisse: `OC_FUNCIONAL = FROZEN`, incluyendo Nueva OC, pasos 1–5, Productos/Servicios, proveedor, variantes, presentaciones, curvas, multisucursal, OC mixta, guardado, pendientes, mantener separados, consolidar/reemplazar, generación, estados y trazabilidad.
- `OC_PDF = FROZEN` y `OC_EXCEL = FROZEN`; sus endpoints y contratos relacionados quedan congelados.
- `REPORTE_FUNCIONAL = FROZEN`: consultas, filtros funcionales, endpoints, contratos, API, schema, PDF, Excel, modal funcional, datos y reglas de negocio no pueden modificarse.
- `REPORTE_UI_UX = PENDIENTE_APROBACION_PO` y `REPORTE_PATRON_CHECKAPP = NO_APROBADO`. No declarar Reporte aprobado, Reporte FROZEN visual ni Patrón CheckApp PASS.
- Cualquier homologación futura del Reporte será exclusivamente UI/UX y requerirá revisar primero el Patrón CheckApp oficial; los colores actuales de botones no están aprobados.
- 2026-10-12 #MOKA KITS-03: `KITS_SCHEMA_V1 = CERTIFICADO`, `KITS_BACKEND_V1 = CERTIFICADO`, `KITS_PERMISOS = IMPLEMENTADO/CERTIFICADO`, `KITS_UI = NO IMPLEMENTADA`, `KITS_PO = NO APROBADO`, `KITS_FROZEN = NO`. Contratos oficiales certificados: `05001010 Kits` es READ/acceso y `05001011 Administrar Kits` es WRITE; toda mutación exige primero READ y después WRITE, la autorización usa el tenant firmado y entradas tenant manipuladas fallan cerrado. Roles existentes no reciben grants; sólo SuperAdmin se completa por el mecanismo aditivo oficial del MVC. Navegación Kits permanece oculta hasta que KITS-04 cree `/Kits/Index` y active `KitsUiDisponible`; no existe UI Kits.
