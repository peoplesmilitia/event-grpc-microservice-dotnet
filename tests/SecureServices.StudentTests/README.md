# Student Tests

This project is where you write your own unit tests. Your instructor tests (in `SecureServices.Tests/`) check your service from the outside; **your** four tests here check the same four cases, written by you.

## Requirements: your four tests (rubric row A2)

Write **four tests for your own service**, one for each case below. Each passing test earns 2 points. A test counts when:

- it is in a file **you wrote** (most of the file's lines are your commits on `main`), and
- its **name ends with the ending in the table**, so the grader can match it to the case, and
- it passes.

| Case | Your test name ends with | Example (`Product`) |
|---|---|---|
| Get a row that exists | `_WithSeededId_ReturnsThatRow` | `GetProduct_WithSeededId_ReturnsThatRow` |
| Get an Id that does not exist | `_WithNonExistentId_ThrowsNotFound` | `GetProduct_WithNonExistentId_ThrowsNotFound` |
| Stream every row (no filter) | `_WithNoFilter_WritesEverySeededRow` | `StreamProducts_WithNoFilter_WritesEverySeededRow` |
| Stream with your filter | `_With<YourFilter>Filter_WritesOnlyMatchingRows` | `StreamProducts_WithCategoryFilter_WritesOnlyMatchingRows` |

Your service page (Step 10) names your own four tests. Put them in one file, for example
`<YourService>CaseTests.cs` in a folder named for your service, so the file is yours.

The examples below use the `Product` catalog example from the course, not a lab
service, so every team starts from the same example. Swap in your own service, repository,
request and message names.

## A unary test: get a row that exists

Follow the **AAA pattern** (Arrange-Act-Assert):

```csharp
using Grpc.Core;
using SecureServices.Shared.Protos;
// Add the namespace of your own service under SecureServices.GrpcServer.Services
using SecureServices.Tests;

public class ProductCaseTests
{
    [Fact]
    public async Task GetProduct_WithSeededId_ReturnsThatRow()
    {
        // Arrange: the repository's fixed list is the test data
        var service = new ProductCatalogService(new ProductRepository());
        var request = new GetProductRequest { Id = 2 };

        // Act
        var response = await service.GetProduct(request, TestHelpers.CreateMockCallContext());

        // Assert
        Assert.Equal("USB-C Hub", response.Product.Name);
    }
}
```

For the unknown Id, use `Assert.ThrowsAsync<RpcException>(...)` and check `ex.StatusCode` is `StatusCode.NotFound`.

## A stream test: stream every row

Your stream method writes to an `IServerStreamWriter<T>`. Pass the pre-built
`TestServerStreamWriter<T>` (in `SecureServices.Tests`) instead, then check what it collected
in `writer.Messages`:

```csharp
[Fact]
public async Task StreamProducts_WithNoFilter_WritesEverySeededRow()
{
    // Arrange
    var repository = new ProductRepository();
    var service = new ProductCatalogService(repository);
    var writer = new TestServerStreamWriter<Product>();

    // Act
    await service.StreamProducts(new StreamProductsRequest(), writer, TestHelpers.CreateMockCallContext());

    // Assert
    Assert.Equal(repository.Products.Count, writer.Messages.Count);
}
```

For the filter test, set your filter in the request (in the `Product` example,
`Category = ProductCategory.Books`) and check that every message in `writer.Messages` matches it.
Your service page (Step 10) names your filter.

## Test Naming Convention

Use the pattern: `MethodName_Scenario_ExpectedResult`. Your four A2 tests must use the endings
in the table above; any extra tests you write can use any name in this pattern.

## Running Tests

Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`).

- Right-click your service's namespace under **SecureServices.Tests** (for example
  `SecureServices.Tests.<YourService>`) and choose **Run** to run the instructor tests for your service.
- Right-click the **SecureServices.StudentTests** project and choose **Run Tests** to run only
  the student tests (the tests you and your teammates wrote).
- Right-click a single test and choose **Debug** to step through it. Put a breakpoint in your
  service method first — that is the quickest way to see what a failing test actually expects.

## Tips

- Create your service with its repository, the way the `Product` example does:
  `new ProductCatalogService(new ProductRepository())`. Your repository in `Data/` holds a
  fixed list, so you know every Id and value your test can expect
- Use `TestHelpers.CreateMockCallContext()` for a mock gRPC ServerCallContext
- Test both success and failure cases (valid ID vs. invalid ID)
- For stream tests, use the pre-built `TestServerStreamWriter<T>` and read `writer.Messages`
