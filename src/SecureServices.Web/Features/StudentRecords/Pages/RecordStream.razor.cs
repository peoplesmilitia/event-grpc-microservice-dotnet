using SecureServices.Shared.Protos;
using Microsoft.AspNetCore.Components;

namespace SecureServices.Web.Features.StudentRecords.Pages
{
    public partial class RecordStream
    {
        [Inject]
        private StudentRecordService.StudentRecordServiceClient StudentRecordServiceClient { get; set; } = default!;
    }
}
