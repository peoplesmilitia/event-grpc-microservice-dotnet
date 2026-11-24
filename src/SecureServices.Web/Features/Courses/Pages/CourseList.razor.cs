using SecureServices.Shared.Protos;
using Microsoft.AspNetCore.Components;

namespace SecureServices.Web.Features.Courses.Pages
{
    public partial class CourseList
    {
        [Inject]
        private CourseService.CourseServiceClient CourseServiceClient { get; set; } = default!;
    }
}
