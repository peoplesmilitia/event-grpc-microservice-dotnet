# Your First Pull Request

This guide walks you through the team Git workflow for this lab. Follow these steps for every feature you build.

---

## Step 1: Clone the Repository

```bash
git clone <repo-url>
cd <repo-folder>   # the folder git just created, named after your team's repo
```

## Step 2: Create a Branch for ONE Task

**A branch is for one task, not for your whole service.** Do not build all of CourseService on one
branch and merge it at the end. Split your service into small tasks. Each task gets its own branch
and its own pull request, and it is merged in a day or two.

Start every branch from an up-to-date `main`:

```bash
git checkout main
git pull
git checkout -b feature/course-get-rpc
```

Name the branch after the task. Use a type prefix, then lowercase words joined by hyphens:

| Task | Branch |
|------|--------|
| `GetCourse` unary RPC on the server | `feature/course-get-rpc` |
| `StreamCourses` server-streaming RPC | `feature/course-stream-rpc` |
| `[Authorize]` policy on the service | `feature/course-authorize` |
| Course list page in the Web client | `feature/course-list-page` |
| Unit tests for the RPCs | `test/course-rpcs` |

Why small branches: small pull requests are fast to review, your work reaches `main` early so
teammates build on it, and merge conflicts in shared files like `Program.cs` stay small.

## Step 3: Make Your Changes

Work in your service's files across multiple projects:

| Project | Your Files |
|---------|-----------|
| `Shared/Protos/` | Your `.proto` file (already provided) |
| `GrpcServer/Services/YourService/` | gRPC server implementation |
| `GrpcServer/Authorization/` | Custom auth handler (Team members 2 & 4 only) |
| `Web/Features/YourFeature/Pages/` | Blazor client pages |
| `StudentTests/` | Your unit tests |

On a task branch, change **only what this task needs**. Commit frequently with descriptive messages:

```bash
git add src/SecureServices.GrpcServer/Services/Course/CourseGrpcService.cs
git commit -m "feat: implement GetCourse unary RPC with repository lookup"

git add src/SecureServices.GrpcServer/Services/Course/CourseGrpcService.cs
git commit -m "fix: return NotFound when the course id does not exist"
```

The streaming RPC, the page and the tests are **different tasks**. Each gets its own branch from
`main`. While one waits for review, start the next.

### Commit Message Convention

Use this format: `type: short description`

| Type | When to Use |
|------|-------------|
| `feat` | New feature or functionality |
| `fix` | Bug fix |
| `test` | Adding or updating tests |
| `refactor` | Code restructuring (no behavior change) |
| `docs` | Documentation changes |

## Step 4: Push Your Branch

```bash
git push -u origin feature/course-get-rpc
```

## Step 5: Create a Pull Request

1. Go to the repository on GitHub
2. You should see a banner saying your branch was recently pushed -- click **"Compare & pull request"**
3. Fill in the PR description:

```markdown
## What I Built
- `GetCourse` unary RPC: looks the course up in `CourseRepository`
- Returns gRPC `NotFound` for an unknown course id

## How to Test
1. Open Test Explorer and run `SecureServices.Tests.Course` -- the `GetCourse` tests pass.
   Tests for the parts I have not built yet are still red; those are my next branches.
```

4. Request a review from a teammate (`main` needs one approval before it will merge)

## Step 6: Review a Teammate's PR

When a teammate creates a PR:

1. Go to their PR on GitHub
2. Click the **Files changed** tab
3. Review their code -- look for:
   - Is the `[Authorize]` attribute present with the correct policy?
   - Are gRPC status codes used correctly (`NotFound` for an Id that is not in the repository)?
   - Is the `.proto` file unchanged from the starter?
   - Are bearer tokens being validated server-side?
   - Do tests follow the AAA pattern?
   - Is the entity-to-response mapping correct?
4. Leave at least one comment (question, suggestion, or approval)
5. Click **"Review changes"** and select **Approve** (or **Request changes** if needed)

## Step 7: Merge After Review

After a teammate has approved your PR:

1. Click **"Merge pull request"** on GitHub and keep **Create a merge commit** (the default). Do not choose **Squash and merge**: it collapses your commits into one, and your commit history is part of your mark.
2. Delete the feature branch on GitHub (it will prompt you)
3. Locally, switch back to main and pull:

```bash
git checkout main
git pull
```

## Step 8: Start Your Next Task

Go back to **Step 2** and create a new branch for the next task, from the `main` you just pulled.
Never keep working on a branch after it has been merged.

Waiting on a review? Start your next task on a new branch from `main`. Pick a task that does not
need the waiting code. Keep at most two pull requests open at a time.

---

## Common Issues

### Merge Conflicts

If your branch conflicts with main (common in shared files like `Program.cs`):

```bash
git checkout main
git pull
git checkout feature/your-task
git merge main
# Resolve conflicts in your editor
git add .
git commit -m "fix: resolve merge conflicts with main"
git push
```

### CI Failing

Check the **Actions** tab on GitHub for build/test results. Common fixes:
- Missing `using` statements
- Entity-to-response field mapping mismatch
- gRPC status code not matching test expectations
- `[Authorize]` attribute missing or wrong policy name
- Repository data (`Data/*Repository.cs`) mismatch with test assertions

### Token Issues

If gRPC calls return `Unauthenticated`:
- Check that your `Oidc:Audience` matches between Web and GrpcServer
- Verify the access token is being passed via `AddCallCredentials`
- Check GrpcServer logs for JWT validation errors
- Ensure the AuthServer is running on `https://localhost:7300` and the `campushub.api` scope is requested

### Someone Else's Tests Failing

Don't worry about tests for other services. Each service's tests are independent. Focus on making your service's tests pass.

---

## Quick Reference

| Action | Command |
|--------|---------|
| Create branch | `git checkout -b feature/your-task` |
| Stage files | `git add src/SecureServices.GrpcServer/Services/YourService/` |
| Commit | `git commit -m "feat: description"` |
| Push | `git push -u origin feature/your-task` |
| Switch to main | `git checkout main` |
| Update main | `git pull` |
| Build | **Build > Build Solution** (`Ctrl+Shift+B`) |
| Run tests | Test Explorer (`Ctrl+E, T`) > right-click `SecureServices.Tests.<YourService>` > **Run** |
