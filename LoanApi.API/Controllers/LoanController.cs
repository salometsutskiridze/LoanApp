
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/loan")]
public class LoanController : ControllerBase
{
    [Authorize(Roles = "User")]
    [HttpPost]
    public IActionResult CreateLoan()
    {
        return Ok("Loan created. Status: Processing");
    }

    [Authorize(Roles = "Accountant")]
    [HttpPut("{id}/status")]
    public IActionResult ChangeStatus(int id)
    {
        return Ok("Loan status updated");
    }
}
