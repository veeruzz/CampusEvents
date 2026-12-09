# Lesson 10 deployment handoff

**Status** — Prepared locally. No live URL or hosted workflow run exists for this checkpoint. AC-012 remains pending.

## Selected procedure

Use the hybrid course path. Provisioning, SQL identity separation, and applying reviewed migrations require an approved operator. The deployment workflow reuses CI to build and run .NET 10 against real SQL Server, then deploys the ZIP from that same workflow run. The locally verified source checkpoint is `7426eeb`. The local ZIP digest is recorded in the [RTM](../RTM.MD); record a fresh digest for each package produced by hosted CI.

### Approval and configuration

1. Confirm the owner-approved subscription, approved Azure SQL and App Service tiers, region, cost controls, actual .NET 10 runtime availability, and cleanup plan. Verify the production campus time-zone policy.
2. Configure the existing Web App for Production, HTTPS, a protected runtime SQL connection, and the approved application time zone. Review Data Protection storage, restore and cookies on restart. Keep Development classroom credentials outside production. Before the demo, an authorized operator must verify the created Identity account's exact user ID, provision the intended Administrator role and membership through the approved Identity/DBA procedure, and validate the role with a fresh sign-in. Use the application to grant Organizer and create the fictional demo data. Record who approved each privileged membership and exclude credentials from the release record. See the [production readiness register](Production-Readiness.md).
3. Review the migration SQL, database target, history and backup with the DBA. Apply approved changes as the migration principal. Verify application runtime reads and writes with its separate restricted SQL credential before promotion. Keep the release and recovery order in the [SOP](Operations-SOP.md).
4. Configure the GitHub `production` environment with its designated approver and `main` deployment restriction. Bind Azure OIDC to the **actual GitHub environment subject** and repository identifiers, with permissions scoped to the approved Web App. Protect `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, and `AZURE_SUBSCRIPTION_ID`. Set `AZURE_WEBAPP_NAME` to the approved resource name. Keep `CEMS_DEPLOY_ENABLED` unset until authorization is recorded. Review any portal-generated workflow so this CI-gated workflow is the active promotion path. [Microsoft App Service deployment documentation](https://learn.microsoft.com/en-us/azure/app-service/deploy-github-actions)
5. Enable or dispatch the workflow only under the recorded approval. Confirm CI round-trip evidence, same revision ZIP, checksum and HTTPS smoke check. The workflow uses the Web App URL returned by the deploy action and checks for the public CEMS catalog, including when Azure assigns a hashed default hostname. Record the URL, migration history, commit, workflow links, and approved cost in README and RTM once verified.

### Failed release and recovery

A failed test prevents the CI job from publishing a ZIP and prevents its dependent deployment job from running. A temporary failing branch can demonstrate the hosted failure gate after repository hosting is approved. A failed migration is a separate stop condition in the operator preflight. Investigate in an isolated target before trying again. If a package is rejected, select the previous tested ZIP, verify its hash and SQL schema compatibility, and confirm backups with the DBA. The local restore rehearsal is documented in the [recovery runbook](Recovery-and-Incident-Response.md). Azure recovery remains pending.

| Approach | Provisioning and migrations | Application and verification | Advantage | Limitation |
|---|---|---|---|---|
| Manual | Operator provisions and applies migrations | Operator uploads and checks the site | Direct control over each step | Repeated commands and checks can drift |
| Hybrid, selected | Operator provisions and migrates | CI tests and packages; OIDC job deploys and checks HTTPS | Tested artifact and clear operator approval | Infrastructure and schema still require operator coordination |
| Infrastructure as code | Reviewed pipeline provisions and migrates after approval | Pipeline promotes and verifies | Repeatable environment setup | Broader authority and cost controls |
| Agent assisted | Operator reviews and authorizes agent-generated changes | Approved automation or operator deploys and verifies | Drafts and diagnoses across components | Human ownership, cost and evidence still need explicit review |

Three workflow controls to show in review are the `needs: ci` prerequisite, the disabled-by-default `CEMS_DEPLOY_ENABLED` gate and protected environment, and the deploy-only OIDC permission. Review them locally before granting any Azure trust.
