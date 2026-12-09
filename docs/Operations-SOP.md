# CEMS release operations

| Stage | Operator action | Evidence to retain |
|---|---|---|
| Approve | Identify approved environment, cost, change reviewer, deployment window, and rollback owner. Match the source commit, test result, and artifact hash. | Approval and release record |
| Preflight | Confirm SQL target and migration history. Verify runtime and migration privileges, encryption, protected host settings, clock, backup and restore readiness. | Redacted schema history and configuration owner decisions |
| Change | Apply the reviewed EF migrations with the deployment principal. Promote the exact tested ZIP after checksum comparison. | Schema version, verified hash and promotion timestamp |
| Verify | Check HTTPS startup, public search and Details, sign-in, role and ownership boundaries, registration availability, and persistence through a host restart. | URL, actual statuses, database readback, restricted correlation references |
| Respond | Stop promotion on failures. Use the previous compatible ZIP only after comparing the actual schema. Escalate data recovery to the DBA and incident owner. | Failing check, rollback decision and preserved diagnosis |

Do not start production migration until the backup and compatibility review passes. The hosting operator approves the host and database. The course and privacy owners decide application time and data handling. [Production readiness](Production-Readiness.md)
