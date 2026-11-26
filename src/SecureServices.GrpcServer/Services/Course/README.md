# Course Service -- Architecture Notes

**Written by:** Mark

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 11 of your service page,
**Lab 2 — Course Service**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## gRPC contract (Get and Stream)

- ```GetCourse``` finds the course it returns by comparing ```request.Id``` against the IDs stored in the repository.
It takes the single matching result and unpacks its values in a ```ToMessage``` call.
- ```StreamCourses``` applies the ```department``` filter in a similar way, by passing ```request.Department``` into a string comparison filter.
It then takes all matching results and puts them into a list. Those values in the list are then looped through and unpacked in a ```ToMessage``` call.
- When the caller cancels the stream, an ```RpcException``` is thrown with a ```StatusCode.Cancelled``` error message.

## Auth handler

*Explain what `CourseAdminHandler` checks before it succeeds, and why it checks that instead of the role
your menu link uses.*

- ```CourseAdminHandler``` checks if the user is authenticated, as well as whether or not they have the ```courses:manage``` permission.
- It checks this because 

## Error handling

- Callers of ```GetCourse``` can receive ```NotFound```, which happens when the ID passed through the request is not found in the repository.
- Callers of ```StreamCourses``` can receive ```Cancelled```, which happens when the cancellation token receives a request to cancel the stream.
It can also receive ```NotFound```, which happens when the Department passed through the request is not found in the repository.

For both pages, an error message shows at the bottom of the page, whose text corresponds to the caught exception's ```StatusCode``` and message.

## One decision

I initially wanted to manually check for ```courses.Count``` on the course list in both ```CourseList``` and ```CourseStream```.
However, this would not correctly implement the ```RpcException```s found in the service methods called.
Using the caught exceptions was a much more graceful implementation.
