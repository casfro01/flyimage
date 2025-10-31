using Api.DTOs;
using Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ObjectController(ObjectService objectService) : ControllerBase
{
    [HttpPost(nameof(PostPicture))]
    public async Task PostPicture([FromBody] PostPicDTO dto)
    {
        using (var stream = new MemoryStream(dto.jens.GetBytes().ToArray()))
        {
            await objectService.uploadObject(stream);
        }
    }
}
