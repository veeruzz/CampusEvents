# CEMS recovery and incident response

## Outage or HTTP 500

1. Record UTC time, affected workflow, status, and shared Error reference. In restricted logs, correlate the reference, current deployed commit and ZIP digest. Verify normal TLS and startup health.
2. Check database reachability using the approved runtime connection, then independently confirm the database identity and migration history. Keep credentials and raw participant data out of the incident record.
3. If the reviewed current schema supports the prior binary, the release owner can promote the previous checksum-verified ZIP. Otherwise stop and request the DBA's compatibility or data recovery plan. Replacing a ZIP changes application code and leaves SQL migrations and stored rows in place.
4. If restore is indicated, the DBA restores an approved backup or point in time to a separate isolated database. Validate Identity users and roles, Category and Event relationships, current Registration counts, and `__EFMigrationsHistory` before any promotion decision.
5. Verify a private smoke test and capture outcome, elapsed times, remaining risk and responsible operators. The DBA and course owner define approved recovery point and recovery time objectives.

## Unexpected privileged roster access

1. Preserve bounded UTC action, actor, target, outcome and trace records. Establish the actual source and impacted workflow.
2. Security operators contain the affected account, revoke unauthorized memberships, invalidate its sessions, and review related changes and OIDC/SQL authorities as applicable.
3. The privacy owner evaluates affected participant data and decides disclosure handling. Security decides whether credentials or Data Protection keys need rotation, and coordinates the impact on other accounts and hosts.
4. Revalidate role assignments, deny an ordinary Organizer foreign access, and confirm permitted workflows. Record decisions and conduct a follow-up review. Privileged roles and data ownership retain separate authorities.

On December 9, 2026, the local DBA exercise restored a checksum-verified COPY_ONLY LocalDB backup into a separate disposable database. It preserved 500 Events, 2,000 Registrations, five users, one Category, and four migrations. Local cleanup removed both databases and the backup. Deployment recovery and the institutional incident exercise remain pending. See the [RTM](../RTM.MD).
