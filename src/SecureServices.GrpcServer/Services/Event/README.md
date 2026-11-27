# Event Service -- Architecture Notes

**Written by:** Aviral Singh Chhachhiya

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 11 of your service page,
**Lab 2 — Event Service**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## gRPC contract (Get and Stream)

`GetEvent` looks through the list in `EventRepository.Events` using `FirstOrDefault` to find the event that matches `request.Id`. `StreamEvents` starts with all events and filters them by `Category` (ignoring upper or lower case) if `request.Category` is not empty. Before sending each event to the stream, the loop checks `context.CancellationToken.IsCancellationRequested` and stops early if the caller cancels.

## Auth handler

`EventOrganizerHandler` checks the user's claims and permissions on the server before calling `context.Succeed(requirement)`. It checks this directly on the server instead of relying on the menu link role because hiding a menu link only changes what shows up in the browser, and a user could still type the URL or call the gRPC service directly.

## Error handling

Callers can get `StatusCode.NotFound` when `GetEvent` cannot find the ID, `StatusCode.Unauthenticated` when no valid login token is sent, and `StatusCode.PermissionDenied` when the user is not allowed by the `EventOrganizer` policy. On `/events`, `NotFound` shows a message saying no event was found for that ID, while `Unauthenticated` or `PermissionDenied` shows a message saying the user does not have access. On `/event-stream`, `Unauthenticated` or `PermissionDenied` stops the stream and shows the same no-access message.

## One decision

I chose to match `Category` in `StreamEvents` without worrying about upper or lower case (`StringComparison.OrdinalIgnoreCase`). I decided against an exact case-sensitive match because typing `technology` instead of `Technology` in the filter box would return nothing even when matching events exist.