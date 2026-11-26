using Microsoft.AspNetCore.Components;
using SecureServices.Shared.Protos;

namespace SecureServices.Web.Features.Courses.Pages
{
    public partial class CourseStream
    {
        [Inject]
        private CourseService.CourseServiceClient CourseServiceClient { get; set; } = default!;
    }
}
