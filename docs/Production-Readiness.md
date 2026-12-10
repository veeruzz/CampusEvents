# CEMS production readiness

| Configuration | Development | Production decision and owner |
|---|---|---|
| DefaultConnection | Windows-authenticated LocalDB or user secrets | Hosting operator and DBA configure an encrypted, restricted runtime connection through protected settings. |
| SeedAccounts | Distinct fictional accounts in local secrets | Development-only. The Identity/security owner authorizes production privilege assignments separately. |
| ASPNETCORE_ENVIRONMENT | Development launch profile | Hosting operator sets Production and verifies generic HTTP 500 recovery. |
| ApplicationTime:Zone | America/La_Paz for verification | Course owner decides the deployed zone and existing wall-time interpretation. Deployment policy remains undecided. The app rejects ambiguous and missing wall times for editable events. |
| Identity session | HttpOnly, SameSite Lax, eight-hour non-sliding expiry, HTTPS-only outside Development | Hosting/security owner reviews lifetime and session revocation against campus policy. |
| Data Protection key ring | Local profile | Hosting/security owner selects protected persistent storage, key encryption, access and custody. Rehearse session continuity across restart. |
| Proxy, TLS and SQL reachability | Local HTTPS | Infrastructure operator confirms trusted host/proxy boundaries and limits SQL access to required networks. |

## Authority

| Authority | Responsibility | Boundary |
|---|---|---|
| Runtime SQL principal | Required Identity/CEMS reads and DML | No instance administration or schema migration. |
| Migration principal | Apply reviewed migration under change approval | Separate credential custody. |
| SQL Server DBA | Principals, network, backups and restore | Its administrator principal stays outside the application process. |
| Identity/security owner | Privileged assignment approval and session response | CEMS roles govern application access. |
| Data/privacy owner | Approve disclosure, retention and handling | Decisions span rosters, evidence, backups, and logs. |

Exercise the runtime principal with real registration, Identity, category, and administration operations. Inspect the effective grants and verify a non-destructive permission check for absent schema authority before promotion.

## Diagnostics and data

| Data | Authorized purpose and audience | Custody decision |
|---|---|---|
| User display name and email | Account, permitted Organizer roster, and authorized role administration | The data owner decides retention and export rules. Screenshots and evidence use fictional accounts. |
| Membership and Event organizer ID | Server authorization and scoped role management | Identity/security owner monitors assignments and safeguards role diagnostics. |
| Registration association and time | Personal current registrations, capacity, and authorized oversight | The data owner defines post-event retention. CEMS tracks current associations. |
| SQL backups and diagnostic exports | Restore and restricted operations | DBA and security owner approve encryption, access, retention and disposal. |

**OPS-HTTP-LOG.** The HTTP middleware records method, path, status, and duration. Paths can contain record IDs. Restrict access and keep contact data out of path segments. Security action records contain UTC time, server-resolved actor, action, target, outcome, and correlation reference. Configured Production error handling records the error type and reference. Assign the deployment sink, access and retention to the hosting/security owner before enabling collection on the host.

The Production configuration disables diagnostic categories by default and enables app-owned messages, metadata-only HTTP logs and host lifetime logs. Keep EF Core connection, command, query and update diagnostics disabled in the deployed sink. Recheck any host override or extra telemetry provider with a synthetic SQL connection failure before approving collection. The HTTP client and application diagnostics must agree on the recovery reference.

Organizer endpoints consult current SQL Server membership when authorizing each request. A removal committed before the next authorization check denies that request even with a previously issued cookie. The account remains signed in for Participant access. A request already authorized before the removal can still finish. Treat other session and administrator revocation policies as separate operational controls.

**OPS-ABUSE.** The lab budget is five account POSTs per canonical MVC action and remote peer in one minute with no queue. Using the canonical action shares a budget across route variations. Shared NAT users share a budget. The operator should measure legitimate traffic and use a trusted upstream or distributed policy if multiple hosts need a common limit. Identity preserves the inherited non-lockout decision to avoid account-targeted lockout. Deploy only after reviewing abuse monitoring with the Identity owner.

## Release decisions

The local package uses .NET 10, ASP.NET Core MVC and Razor, Identity with EF Core 10.0.15, and SQL Server. The dependency audit of both projects reported zero advisories from the configured NuGet sources on December 9, 2026. Recheck advisory feeds, effective runtime versions, workflow references, and artifact digest at release. The [Windows runner inventory](https://github.com/actions/runner-images/blob/main/images/windows/Windows2025-Readme.md) lists the SQL LocalDB runtime component.

Production time policy, SQL principal grants, proxy/TLS, key custody, retention, recovery objectives, and cloud authorization are pending with the responsible owners above. See the [SOP](Operations-SOP.md), [recovery runbook](Recovery-and-Incident-Response.md), and [traceability evidence](../RTM.MD).
## Initial administrative access

Apply all reviewed migrations with the separately authorized migration principal. If necessary, prepare the intended account through Identity registration during an operator-controlled setup window. The operator must verify the account ownership and exact Identity user ID before granting access. Run the following from the published application directory with protected runtime SQL configuration and the approved application time zone available to the process.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Production'
$env:Bootstrap__AdministratorUserId = Read-Host 'Verified Identity user ID'
try {
    dotnet CampusEvents.dll --bootstrap-administrator
    if ($LASTEXITCODE -ne 0) { throw 'Administrative initialization failed.' }
} finally {
    Remove-Item Env:Bootstrap__AdministratorUserId
}
```

The command creates the Administrator and Organizer roles as needed and establishes the first Administrator membership. It exits after provisioning. Run it again with the same verified ID to check idempotence. Once another identity holds administrative membership, subsequent nominees require the normal administrative workflow. Sign in again, open user administration, grant Organizer to a fictional account, and confirm the membership with a separate sign-in.

When applying reviewed migration scripts with SQL Server's classic `sqlcmd`, enable quoted identifiers and stop on error (`sqlcmd -I -b -S <server> -d <database> -i <reviewed-script>`). Use the operator's approved authentication mechanism.
