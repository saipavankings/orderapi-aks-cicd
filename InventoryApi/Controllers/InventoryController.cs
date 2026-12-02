using Microsoft.AspNetCore.Mvc;

namespace InventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private static readonly InventoryItem[] Items =
    [
        new(1, "Keyboard", 42),
        new(2, "Mouse", 17),
        new(3, "Monitor", 5)
    ];

    [HttpGet]
    public ActionResult<IEnumerable<InventoryItem>> GetInventory() => Ok(Items);
}

public record InventoryItem(int Id, string Name, int Stock);
