# CEMS demonstration checklist

Use fictional data, separate browser sessions, and the recorded release and database identity. Keep passwords, cookies, connection strings, and participant contact information out of shared captures.

## Required scenarios

- [ ] Browse search, Category, paging, a Published Details page, and a Cancelled direct link. Show the retained query criteria and public eligibility.
- [ ] Sign in as a Participant, register, open My Registrations, cancel, and verify the committed availability change.
- [ ] As an Organizer, create, edit, publish, cancel, or delete an eligible owned Event. Show a controlled refusal and its unchanged SQL record.
- [ ] As an Organizer-only account, open an owned Draft preview and then request a foreign Draft ID through the same preview route. Show the generic HTTP 404 and absence of the foreign Event's details. Trace the role gate, owner predicate, and reason for masking existence.
- [ ] Show Administration oversight and an authorized role or Category change. Compare ordinary Organizer roster access, Administrator-only oversight, and the allowed dual-role foreign roster read.

## Bonus scenarios

- [ ] **Final seat.** Start with one future Published Event and one remaining place. Sign in separately as two Participants. Submit both valid Register requests together. Show one confirmation, one full-capacity response, and one persisted new Registration. Explain the shared SQL Event lock and authoritative count from the [Lesson 07 evidence](../RTM.MD#lesson-07-evidence).
- [ ] **Safe unexpected error.** Use only an isolated local Production run with a temporary controlled fault, or the test-only integration host. Show HTTP 500, the neutral page and recovery link, and the matching reference in restricted logs. Explain the absence of the exception message and connection data. Confirm the restored source and tested Release package from the [Lesson 09 evidence](../RTM.MD#lesson-09-evidence).

## Release evidence after approval

- [ ] Record the approved HTTPS URL, source revision, CI/CD run links, ZIP SHA-256, and SQL migration history.
- [ ] Repeat the public and protected smoke checks on the approved host, then verify data persistence after normal restart or redeploy.
- [ ] Record reproducible evidence for accessibility, permissions, and representative performance. Keep the graded deployment available for the evaluation window.
