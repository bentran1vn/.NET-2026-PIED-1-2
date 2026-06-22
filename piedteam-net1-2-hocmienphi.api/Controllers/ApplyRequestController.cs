using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.repository.enums;
using piedteam_net1_2_hocmienphi.service.ApplyRequestService;

namespace piedteam_net1_2_hocmienphi.api.Controllers;

[ApiController]
[Route("[controller]")] 
public class ApplyRequestController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    
    // Flow thiết kế API như thế nào
        // Xác định có những API nào
            // API này sẽ làm nhiệm vụ gì
            // Xác định các endpoint (Method, Url)
            // Ai sẽ gọi API này
            // Ngay lập tức chui zô Controller khai luôn
                // Để nó ra 1 cái Swagger cho An Tâm
        // Để làm hành động này thì cần những yêu cầu gì (Input)
            // Ngay lập tức List ra luôn
            // Đi vào Entity ngắm nghía xem có field gì
            // Sau khi xác định được input rồi, tức tốc đi vào Service
                // chui ngay vào folder Request tạo luôn
            // Sau đó lắp đồ chơi này vào cái API mà nó cần ở Controller
            // Sau khi mà xác định được input là gì
            // Quay ra hỏi thằng FE, Eh cu, mày có cần tao trả thêm gì không
            // Nếu cần => ĐI ngay vào Service và tạo class Response
            // Nếu không => Thì thôi
        // Sau khi Controller đủ đồ chơi rồi, có Input và Output rồi
            // Implement logic xử lí bên trong
            
    public ApplyRequestController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpPost("")] 
    public IActionResult CreateApplyRequest(
        Request.CreateApplyRequestRequest requestBody
    ) {
        var request = new ApplyRequest()
        {
            Id = Guid.NewGuid(),
            UserId = requestBody.UserId,
            Description = requestBody.Description,
            CvLink = requestBody.CvLink,
            Status = ApplyRequestStatus.Pending
        };
        
        _dbContext.ApplyRequests.Add(request);
        _dbContext.SaveChanges();
        
        // Apply Request Category là bảng lưu trữ những lĩnh vực
            // mà người Mentor apply
        
        // FE:  public List<Guid> CategoryIds { get; set; }
        // Trong Database thì lưu trữ bằng Entity ApplyRequestCategory
        /*
         * public class ApplyRequestCategory : BaseEntity<Guid>
           {
               public Guid ApplyRequestId { get; set; }
               public ApplyRequest ApplyRequest { get; set; }
               
               public Guid CategoryId { get; set; }
               public Category Category { get; set; }
           }
         */
        // Làm sao để biến 1 List<Guid> thành 1 List<ApplyRequestCategory>
        // Dùng Select để ánh sạ, x lúc này tượng trưng cho 1 CategoryId
        // FE chỉ truyền cho mình 1 list requestBody.CategoryIds
        // Nhưng mà những dữ liệu mà mentor mong muốn được mentoring category thì nó nằm
        // ở bảng ApplyRequestCategory.
        // Vậy nên mình phải ánh xạ từ list requestBody.CategoryIds sang list ApplyRequestCategory
        // Ánh xạ thì dùng hàm Select
        var applyRequestCategories = requestBody.CategoryIds.Select(
            x => new  ApplyRequestCategory()
            {
                Id = Guid.NewGuid(),
                ApplyRequestId = request.Id,
                CategoryId = x
            }
        );
        // req1 | cate1 (kinh tế)
        // req2 | cate2 (phần mềm)
        
        _dbContext.ApplyRequestCategories.AddRange(applyRequestCategories);
        _dbContext.SaveChanges();
        
        return Ok();
    }
    
    [HttpGet("")]
    public IActionResult GetAllApplyRequest(
        string? searchTerm = null,
        ApplyRequestStatus? status = null)
    {
        var query = _dbContext.ApplyRequests
            .Where(x => x.IsDeleted == false);

        if (searchTerm != null)
        {
            query = query.Where(x => 
                x.Description.Contains(searchTerm) ||
                x.User.FirstName.Contains(searchTerm) ||
                x.User.LastName.Contains(searchTerm));
        }
        // Đó giờ chúng ta chỉ tìm kiếm điều kiện ở table hiện tại thôi
        // x.Description.Contains(searchTerm) ||
        // Còn 2 thằng sau thì nó update lên 1 tí:
        //x.User.FirstName.Contains(searchTerm) ||
        // x.User.LastName.Contains(searchTerm))
        // Lúc này thì nó sẽ tự động join sang table User để tìm kiếm

        if (status != null)
        {
            query = query.Where(x => x.Status == status);
        }
        
        var selectedQuery = 
            query.Select(x => 
            new Response.GetApplyRequestResponse()
            {
                Id = x.Id,
                Description = x.Description,
                CvLink = x.CvLink,
                Status = x.Status,
                RejectReason = x.RejectReason,
                User = new service.UserService.Response.GetUserResponse()
                {
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Age = x.User.Age,
                    Email = x.User.Email
                },
                Categories = x.ApplyRequestCategories.Select(apC => 
                    new service.CategoryService.Response.GetAllParentCategoryResponse()
                {
                    Id = apC.Category.Id,
                    Name = apC.Category.Name
                }).ToList() 
            });
        
        var result = selectedQuery.ToList();
        
        return Ok(result);
    }
    
    [HttpGet("me")]
    public IActionResult GetMyApplyRequest()
    {
        return Ok();
    }
    
    [HttpGet("{id}")]
    public IActionResult GetApplyRequestDetail(Guid id)
    {
        return Ok();
    }
    
    [HttpPost("{id}/review")] 
    public IActionResult ReviewApplyRequest(Guid id)
    {
        return Ok();
    }
}