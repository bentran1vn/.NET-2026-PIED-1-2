using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.service.CategoryService;
using Response = piedteam_net1_2_hocmienphi.service.Mentor.Response;

namespace piedteam_net1_2_hocmienphi.api.Controllers;

[ApiController]
[Route("[controller]")] 
public class MentorController : ControllerBase
{
    // Lấy tất cả các Mentor có trong hệ thống
    // Response trả ra
    // Tên của họ, email, organizeName, level, categories
    private readonly AppDbContext _dbContext;

    public MentorController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("")]
    public IActionResult GetAllMentor(
        string? searchTerm = null,
        int pageIndex = 1,
        int pageSize = 10)
    {
        var query = _dbContext.Mentors
            .Where(x => x.IsDeleted == false);

        if (searchTerm != null)
        {
            query = query.Where(x => 
                x.User.FirstName.Contains(searchTerm) ||
                x.User.LastName.Contains(searchTerm));
        }
        
        var selectedQuery = 
            query.Select(x => 
            new Response.MentorResponse()
            {
                Id = x.Id,
                FirstName = x.User.FirstName,
                LastName = x.User.LastName,
                Email = x.User.Email,
                OrganizeName = x.OrganizationName,
                CurrentPosition = x.CurrentPosition,
                Categories = x.MentorCategories
                    .Select(mc => 
                        new service.CategoryService.Response.GetAllParentCategoryResponse()
                    {
                        Id = mc.Category.Id,
                        Name = mc.Category.Name
                    }).ToList()
            });
        
        selectedQuery = selectedQuery
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize);
        
        var result = selectedQuery.ToList();
        
        return Ok(result);
    }
}