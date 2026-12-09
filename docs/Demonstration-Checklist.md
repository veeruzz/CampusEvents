# CEMS demonstration checklist

Use fictional data, separate browser sessions, and the recorded release and database identity. Keep passwords, cookies, connection strings, and participant contact information out of shared captures.

## Demo video — 5–7 minutes

- [ ] Show clone, restore, build, test, the successful hosted CI run and the CD deployment.
- [ ] UC-001. Browse, search, filter, page and open Published Details on the deployed URL.
- [ ] UC-002. Create an account, sign in, exercise protected access and sign out.
- [ ] UC-003. Register as a Participant and show the availability change.
- [ ] UC-004. Open My Registrations, cancel a registration and show the released place.
- [ ] UC-005. List owned events, create and publish a Draft, edit and cancel a Published Event, and delete an eligible separate Draft.
- [ ] UC-006. Open an owned roster and show current count and remaining capacity.
- [ ] UC-007. Grant and remove Organizer membership. Create, edit and delete an unused Category.
- [ ] UC-008. Show cross-owner oversight, paging and cancellation of an eligible Published Event.

## Code walkthrough — 10–15 minutes

- [ ] Trace a successful authenticated registration from routing, Identity and antiforgery through the SQL Event lock, commit, redirect and count.
- [ ] Prepare two valid forms in separate tabs of the same participant session. Submit the second after the first succeeds. Show duplicate feedback, one persisted row, and the SQL unique pair index.
- [ ] Use an Organizer-only account to open an owned Draft and request a foreign Draft ID through the preview route. Show the generic 404 and absence of foreign details. Trace the live role policy and owner predicate.
- [ ] Show your face in webcam picture-in-picture alongside a readable IDE and browser. Use the checklist as prompts and explain the behavior in your own words.

## Bonus scenarios

- [ ] **Final seat.** Start with one future Published Event and one remaining place. Sign in separately as two Participants. Submit both valid Register requests together. Show one confirmation, one full-capacity response, and one persisted new Registration. Explain the shared SQL Event lock and authoritative count from the [Lesson 07 evidence](../RTM.MD#lesson-07-evidence).
- [ ] **Safe unexpected error.** Use only an isolated local Production run with a temporary controlled fault, or the test-only integration host. Show HTTP 500, the neutral page and recovery link, and the matching reference in restricted logs. Explain the absence of the exception message and connection data. Confirm the restored source and tested Release package from the [Lesson 09 evidence](../RTM.MD#lesson-09-evidence).

## Release evidence after approval

- [ ] Record the approved HTTPS URL, source revision, CI/CD run links, ZIP SHA-256, and SQL migration history.
- [ ] Repeat the public and protected smoke checks on the approved host, then verify data persistence after normal restart or redeploy.
- [ ] Record reproducible evidence for accessibility, permissions, and representative performance. Keep the graded deployment available for the evaluation window.
- [ ] Verify readable audio/video and selectable, reviewed closed captions on both videos. Validate the public GitHub link and public or unlisted YouTube links in a private browser window.
