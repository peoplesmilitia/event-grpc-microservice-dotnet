# Facility Service -- Architecture Notes

**Written by:** [Your name]

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 11 of your service page,
**Lab 2 — Facility Service**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## gRPC contract (Get and Stream)

*Explain how `GetFacility` finds the facility it returns. Then explain how `StreamFacilities` applies the
`building` filter, and what your method does when the caller cancels the stream.*

## Auth handler

*Explain what `FacilityManagerHandler` checks before it succeeds, and why it checks that instead of the role
your menu link uses.*

## Error handling

*Name each `StatusCode` a caller of your service can receive, and when each one happens. Say what
your pages show the user for each.*

## One decision

*Describe one choice you made and one alternative you rejected, with the reason.*
