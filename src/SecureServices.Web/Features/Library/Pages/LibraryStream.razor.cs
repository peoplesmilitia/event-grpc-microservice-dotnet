using Microsoft.AspNetCore.Components;
using SecureServices.Shared.Protos;

namespace SecureServices.Web.Features.Library.Pages;

public partial class LibraryStream
{
    [Inject]
    public LibraryService.LibraryServiceClient LibraryServiceClient { get; set; } = default!;
}
