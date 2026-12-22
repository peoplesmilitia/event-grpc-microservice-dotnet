# Contributing & Pull Request Workflow

This guide walks through the Git workflow for this repository. Follow these steps for every feature you build.

---

## Step 1: Clone the Repository

```bash
git clone <repo-url>
cd <repo-folder>
```

## Step 2: Create a Branch for One Task

Each branch should cover a single task rather than an entire service. Split each service into small tasks, each with its own branch and pull request.

Start every branch from an up-to-date `main`:

```bash
git checkout main
git pull
git checkout -b feature/course-get-rpc
```

Name the branch after the task using a type prefix and lowercase hyphenated words:

| Task | Branch |
| :--- | :--- |
| `GetCourse` unary RPC on the server | `feature/course-get-rpc` |
| `StreamCourses` server-streaming RPC | `feature/course-stream-rpc` |
| `[Authorize]` policy on the service | `feature/course-authorize` |
| Course list page in the Web client | `feature/course-list-page` |
| Unit tests for the RPCs | `test/course-rpcs` |

Keeping branches small makes pull requests faster to review, gets work merged into `main` earlier, and reduces merge conflicts in shared files like `Program.cs`.

## Step 3: Make Your Changes

Work in your service's files across the solution:

| Project | Files |
| :--- | :--- |
| `Shared/Protos/` | `.proto` service contract |
| `GrpcServer/Services/<Service>/` | gRPC server implementation |
| `GrpcServer/Authorization/` | Custom authorization handler |
| `Web/Features/<Feature>/Pages/` | Blazor client pages |
| `StudentTests/` | Unit and integration tests |

On a task branch, change only what the task needs and commit frequently with descriptive messages:

```bash
git add src/SecureServices.GrpcServer/Services/Course/CourseGrpcService.cs
git commit -m "feat: implement GetCourse unary RPC with repository lookup"

git add src/SecureServices.GrpcServer/Services/Course/CourseGrpcService.cs
git commit -m "fix: return NotFound when the course id does not exist"
```

Keep streaming RPCs, UI pages, and tests on separate branches created from `main`.

### Commit Message Convention

Use the format `type: short description`:

| Type | When to Use |
| :--- | :--- |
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

1. Go to the repository on GitHub.
2. Click **Compare & pull request**.
3. Fill in the PR description:

```markdown
## What I Built
- `GetCourse` unary RPC: looks the course up in `CourseRepository`
- Returns gRPC `NotFound` for an unknown course id

## How to Test
1. Open Test Explorer and run `SecureServices.Tests.Course` to verify the `GetCourse` tests pass.
```

4. Request a review from a teammate (`main` requires one approval before merging).

## Step 6: Review a Teammate's PR

When reviewing a pull request:

1. Open the PR on GitHub and go to the **Files changed** tab.
2. Check for:
   * Is the `[Authorize]` attribute present with the correct policy?
   * Are gRPC status codes used correctly (e.g., `NotFound` for an unknown ID)?
   * Is the `.proto` contract consistent?
   * Are bearer tokens validated server-side?
   * Do tests follow the AAA pattern?
   * Is the entity-to-response mapping accurate?
3. Leave at least one comment (question, suggestion, or approval).
4. Click **Review changes** and select **Approve** (or **Request changes** if updates are needed).

## Step 7: Merge After Review

1. Click **Merge pull request** on GitHub and keep **Create a merge commit** (the default) to preserve commit history.
2. Delete the merged branch.
3. Locally, switch back to `main` and pull:

```bash
git checkout main
git pull
```

## Step 8: Start Your Next Task

Return to **Step 2** and create a new branch from `main` for the next task. Avoid continuing work on a branch that has already been merged.

---

## Common Issues

### Merge Conflicts

If your branch conflicts with `main` (common in shared files like `Program.cs`):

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

Check the **Actions** tab on GitHub for build/test results. Common causes include:
* Missing `using` statements
* Entity-to-response field mapping mismatches
* gRPC status code not matching test expectations
* Missing `[Authorize]` attribute or incorrect policy name
* Repository data (`Data/*Repository.cs`) mismatch with test assertions

### Token Issues

If gRPC calls return `Unauthenticated`:
* Verify `Oidc:Audience` matches between `Web` and `GrpcServer`
* Confirm the access token is passed via `AddCallCredentials`
* Check `GrpcServer` logs for JWT validation errors
* Ensure the AuthServer is running on `https://localhost:7300` and the `campushub.api` scope is requested

### Unrelated Service Tests Failing

Each service's test suite is independent. Focus on keeping tests green for the service you are modifying.

---

## Quick Reference

| Action | Command |
| :--- | :--- |
| Create branch | `git checkout -b feature/your-task` |
| Stage files | `git add src/SecureServices.GrpcServer/Services/<Service>/` |
| Commit | `git commit -m "feat: description"` |
| Push | `git push -u origin feature/your-task` |
| Switch to main | `git checkout main` |
| Update main | `git pull` |
| Build | **Build > Build Solution** (`Ctrl+Shift+B`) |
| Run tests | Test Explorer (`Ctrl+E, T`) > right-click `SecureServices.Tests.<Service>` > **Run** |
