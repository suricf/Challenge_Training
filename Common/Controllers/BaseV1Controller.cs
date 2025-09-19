using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
namespace DotNetTraining.Common.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BaseV1Controller
    {

    }
}
