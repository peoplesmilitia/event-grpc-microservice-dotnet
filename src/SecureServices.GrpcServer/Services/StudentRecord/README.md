# Student Record Service -- Architecture Notes

**Written by:** Joao Giacomin Oliveira

This file is yours. Nobody else on the team edits it. Answer each heading in 2 to 4 sentences,
about your own code, then delete the prompt text in *italics*. Step 11 of your service page,
**Lab 2 — Student Record Service**, explains what each heading needs. It is read with your code,
together with your part of the team `README.md`.

## gRPC contract (Get and Stream)

*Explain how `GetStudentRecord` finds the student record it returns. Then explain how `StreamStudentRecords` applies the
`student_id` filter, and what your method does when the caller cancels the stream.*

- GetStudentRecord finds the student record by defining the existing repository result held on the ```record``` variable and searches through ```FirstOrDefault```,  matches the id in student records with the request id. Then if the Ids are null, GetStudentRecord throws an ```RpcException``` with the ```StatusCode``` not found and displays the message assigned. If found it returns a response with an object and all its fields.

- StreamStudentRecords
In stream records the filter logic falls into the the IsNullOrEmpty code block, the method check if there's any calls for a ```student_id```, in studentRecord.cs student id is an empty string so it'll never be null meaning if the user doesn't type any student Id it streams every row in the page, while when typing student id in the input box and clicking start it streams every row that matches the given id. The cancellation method is located inside a foreach loop meaning every row it writes the method checks if there's a cancellation token requested. If not the ```responseStream``` keeps writing rows. lastly during the task delay the method passes ```context.CancellationToken```meaning if there's any cancellation token while the method is waiting it cancels the operation before writing a new row.



## Auth handler

*Explain what `RecordsAccessHandler` checks before it succeeds, and why it checks that instead of the role
your menu link uses.*
RecordsAccessHandler checks if the user is authenticated and if the role ```records:read``` is met meaning users can be authenticated but not have the permission to access records, there fore if all conditions are met the user can access the page. 

## Error handling

*Name each `StatusCode` a caller of your service can receive, and when each one happens. Say what
your pages show the user for each.*

- StatusCode.NotFound: happens when ID is null and throws an error message mentioning the Id was not found.

- StatusCode.Unauthenticated: happens when the user is not login and tries to access a protected route, it receives an message alerting the user is not signed in or their authentication token has expired

- StatusCode.PermissionDenied: happens when user is logged in but their log in role does not match or have permission to access the student record.

- StatusCode.Cancelled: happens when user clicks on the stop button in the stream page, there's no message attached to it and its purpose is to stop the stream immediately.

## One decision

*Describe one choice you made and one alternative you rejected, with the reason.*
