using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.CategoryService;

namespace piedteam_net1_2_hocmienphi.api.Controllers;

[ApiController]
[Route("[controller]")] 
public class CategoryController : ControllerBase
{
    // Dependency Injection: Core, không biết = rớt pv
    // 1 buổi Bàn luận về cái này
    private readonly AppDbContext _dbContext;
    
    public CategoryController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    // Khai báo cho a các API sau
    // Get All Category
    // Có Query param, phân trang trang và cho phép search
    // Get Category By Id
    // Create Category
        // Yêu cầu có body, là Name và ParentID
    // Update Category By Id
    // Delete Category By Id
    
    [HttpGet("")]
    public IActionResult GetAllCategories()
    {
        var query = _dbContext.Categories.Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.ParentId == null);

        query = query.OrderBy(x => x.Name);
        
        var selectedQuery = query
            .Select(x => new Response.GetAllParentCategoryResponse()
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        
        var result = selectedQuery.ToList();
        // Mục đích của tạo GetAllParentCategoryResponse
        // Api này chỉ cần 2 field Id và Name thôi, nhưng mà trong database lúc nào 
        // cũng quăng ra full (id, name, parentId) nhưng api chỉ cần 2 field
        // Quăng ra mà ko xài thì phí lắm ai ơi !
        
        // Lấy tất cả User trong database
        return Ok(result);
    }
    
    [HttpPost("")] 
    // Body: Dữ liệu sẽ được truyền qua body,
    // nên không cần phải đặt tham số trong URL
    public IActionResult CreateCategory(Request.CreateCategoryRequest requestBody)
        //Request.CreateUserRequest request
    {
        // requestBody nó body do FE truyền cho mình, khi FE gọi API
        // có nghĩa rằng là, nó muốn tạo 1 Record - 1 Dòng dưới Database của mình
        // 1 Dòng dưới Database sẽ có các field: Id, Name, ParentId
        
        // Lúc này Backend phải tạo ra 1 object từ class Category và insert vào Database
        // Bởi vì Category Table dưới Database nó được tạo từ class Category,
        // thế nên để mà add dữ liệu vào Table Category thì mình phải new mới
        // 1 object Category thì mới add được.

        var newCategory = new Category()
        {
            Id = Guid.NewGuid(),
            Name = requestBody.Name,
            ParentId = requestBody.ParentID
        };
        
        _dbContext.Categories.Add(newCategory);

        _dbContext.SaveChanges();
        
        // Lấy tất cả User trong database
        
        return Ok("Đây là tất cả Category trong database");
    }
    
    [HttpGet("{id}")] // Route Param: Id sẽ thay đổi khi FE truyền vào
    public IActionResult GetChildrenCategoryById(Guid id)
    {
        var query = _dbContext.Categories.Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.ParentId != null && x.ParentId == id);

        query = query.OrderBy(x => x.Name);
        
        var selectedQuery = query
            .Select(x => new Response.GetAllParentCategoryResponse()
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();
        
        var result = selectedQuery.ToList();
        // Mục đích của tạo GetAllParentCategoryResponse
        // Api này chỉ cần 2 field Id và Name thôi, nhưng mà trong database lúc nào 
        // cũng quăng ra full (id, name, parentId) nhưng api chỉ cần 2 field
        // Quăng ra mà ko xài thì phí lắm ai ơi !
        
        // Lấy tất cả User trong database
        return Ok(result);
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteCategoryById(Guid id)
    {
        // Có Id rồi, thì bây giờ mình phải móc (lấy) thằng category trong Database ra, sau đó xoá nó
        var query = _dbContext.Categories.Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.Id == id);
        
        var category = query.FirstOrDefault();

        if (category != null)
        {
            _dbContext.Categories.Remove(category);
            _dbContext.SaveChanges();
        }
        
        return Ok("Đây là Category có id là " + id);
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateCategoryById(Guid id, Request.UpdateCategoryRequest requestBody)
    {
        var query = _dbContext.Categories
            .Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.Id == id);
        
        var category = query.FirstOrDefault();

        if (category != null)
        {
            // _dbContext.Categories.Remove(category);
            // _dbContext.SaveChanges();
            category.Name = requestBody.Name;
            category.ParentId = requestBody.ParentID;
            
            _dbContext.Categories.Update(category);
            _dbContext.SaveChanges();
        }
        return Ok("Đây là Category có id là " + id);
    }
}