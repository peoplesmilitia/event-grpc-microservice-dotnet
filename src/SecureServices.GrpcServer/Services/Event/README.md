# Event Service -- Architecture Notes

**Written by:** Aviral Singh Chhachhiya

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 11 of your service page,
**Lab 2 — Event Service**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## gRPC contract (Get and Stream)
`GetEvent` searches `EventRepository.Events` using `FirstOrDefault` to return the event matching `request.Id`. `StreamEvents` starts with all events and filters them by `Category` (ignoring upper or lower case) when `request.Category` is not empty. Before sending each item, the loop checks `context.CancellationToken.ThrowIfCancellationRequested()` so the stream stops right away if the user cancels.

## Auth handler
`EventOrganizerHandler` checks that the user is signed in and has the `events:manage` permission claim before calling `context.Succeed(requirement)`. It checks this directly on the server rather than relying on the navigation link's role check because hiding a link only changes the menu, and someone could still open the URL or call the service directly.

## Error handling
Callers can get `StatusCode.NotFound` if an event ID does not exist, `StatusCode.Unauthenticated` if they are not signed in, `StatusCode.PermissionDenied` if they lack the `EventOrganizer` permission, and `StatusCode.Cancelled` if they stop a stream early. On `/events`, the Find by Id box displays a not-found message for missing IDs while the table loop skips them, and `Unauthenticated` or `PermissionDenied` shows a message explaining they need to sign in or lack access. On `/event-stream`, `Unauthenticated` or `PermissionDenied` stops the stream with those same clear messages, while `Cancelled` ends the stream cleanly without showing an error.

## One decision
I chose to match `Category` in `StreamEvents` without caring about upper or lower case (`StringComparison.OrdinalIgnoreCase`). I avoided an exact case-sensitive match because typing `technology` instead of `Technology` in the filter box would show zero results even when matching events exist.