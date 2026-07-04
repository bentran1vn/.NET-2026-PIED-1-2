using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.UserService;
using piedteam_net1_2_hocmienphi.service.Utils.JwtService;

namespace piedteam_net1_2_hocmienphi.api.Controllers;

[ApiController]
[Route("[controller]")] 
// Note | Annotation
public class UserController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly JwtOptions _jwtOptions = new();

    public UserController(AppDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        configuration.GetSection(nameof(JwtOptions)).Bind(_jwtOptions);
    }

    // Endpoint goi ten khac la cac API
    // VD: POST /api/auth/login //Login
    // VD: POST /api/auth/register //Đăng kí
    // VD: GET /api/users/{id} //Lấy thông tin của 1 User
    // VD: PUT /api/users/{id} //Cập nhật thông tin của 1 User
    // VD: DELETE /api/users/{id} //Xóa 1 User
    
    // Những Endpoint này làm thế nào nó xuất hiện -> Khai báo trong Controller
    
    // Có mấy phương thức | Method của 1 Request
    // GET, POST, PUT, DELETE, PATCH
    // GET: Lấy dữ liệu
    // POST: Tạo mới dữ liệu
    // PUT | PATCH: Cập nhật dữ liệu
    // DELETE: Xóa dữ liệu
    
    //1. Tại sao lại xinh ra các METHOD này
    //2. 1 METHOD mà mình chơi hết cho tất cả được không. VD: 1 POST mình chơi hết, từ Lấy, Tạo, Update, Xoá
    
    // GET khác với POST, PUT, DELETE ở chỗ nào
    // GET: Thường sẽ không có request body, dữ liệu sẽ được truyền qua query hoặc route
    
    // Theo ae có mấy cách để Frontend truyền dữ liệu sang cho BE.
        // Biết là sẽ call API rồi, nhưng mà những cái data mà FE gửi, thì nó sẽ nằm ở đâu trong request
        
    // Thông thường FE sẽ truyền Data qua 3 cách:
        // Query Param: /api/users?name=tan&age=18
            // Là những Param được nằm trên URL và sau dấu ?
            // Như URL ở trên thì chúng ta có 2 Query Param là name = tan và age = 18
        // Route Param: /api/user/{id} | /api/users/1234
            // Là những Param được nằm trên URL và sau dấu /
            // Như URL ở trên thì chúng ta có 1 Route Param là id = 1234
        // Body: Thường sẽ dùng cho POST, PUT, PATCH, DELETE
        
    // Vì GET thông thường sẽ không có BODY, nên chúng ta hạn chế sử dụng cho các API cần bảo mật
    // GET để login: GET /api/auth/login?email=tan&password=123
    // Thông thường khi Login chúng ta thường xài Method là POST /api/auth/login, data sẽ được giấu ở trong body
    
    // Request là gì, 1 yêu cầu xuống server, mong muốn server làm gì đó, và trả về kết quả
    // Ví dụ: 1 HTTP Request Login, mong muốn server xác thực thông tin đăng nhập, và trả về kết quả là Token hoặc lỗi
    // Trong 1 HTTP Request thì sẽ có những thành phần sau:
        // URL: Địa chỉ của API mà chúng ta muốn gọi
        // Method: GET, POST, PUT, DELETE, PATCH
        // Header: Chứa các thông tin về request, như là Content-Type, Authorization, v.v.
        // Body: Chứa dữ liệu mà chúng ta muốn gửi lên server (thường dùng cho POST, PUT, PATCH, DELETE)
        
    // RestFul API: Nó là 1 tiêu chuẩn dùng để thiết kế API,
    // dựa trên các phương thức HTTP và các quy tắc về URL,
    // để tạo ra các API dễ hiểu, dễ sử dụng, và dễ bảo trì
    
    // GetAll: GET /api/user -> Theo chuẩn thì phải đặt các tham số vô để truy vấn
        //  GetAllUsers: GET /api/user/getall
        //  GetAllStaff: GET /api/user/getall-staff
        //  GetAllStudent: GET /api/user/getall-student
    // GetById: GET /api/user/{id}
    // Create: POST /api/user
        // Create User: POST /api/user/create-user
    // Update: PUT /api/user/{id}
    // Delete: DELETE /api/user/{id}
    
    [HttpGet("")] // Query Param: pageIndex, pageSize sẽ thay đổi khi FE truyền vào
    public IActionResult GetAllUsers(string? searchTerm, int pageIndex = 1, int pageSize = 10)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            var sanitizerText = searchTerm.Trim().ToLower();
            
            query = query
                .Where(x => 
                    x.FirstName.ToLower().Contains(sanitizerText) ||
                    x.LastName.ToLower().Contains(sanitizerText) ||
                    x.Email.ToLower().Contains(sanitizerText)
                );
            
            // FirstName: Tan, SearchTerm: an -> Tan.Contains(an) -> True
        }
        
        query = query.OrderBy(x => x.Email);

        var selectedQuery = query.Select(x => new Response.GetUserResponse()
        {
            FirstName = x.FirstName,
            LastName = x.LastName,
            Age = x.Age,
            Email = x.Email
        });
        
        selectedQuery = selectedQuery
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize);
        
        var result = selectedQuery.ToList();
        
        // Lấy tất cả User trong database
        return Ok(result);
    }
    
    [HttpPost("register")] // Body: Dữ liệu sẽ được truyền qua body, nên không cần phải đặt tham số trong URL
    public IActionResult CreateUser(Request.CreateUserRequest requestBody)
    //Request.CreateUserRequest request
    {
        var newUser = new User()
        {
            Id = Guid.NewGuid(),
            FirstName = requestBody.FirstName,
            LastName = requestBody.LastName,
            Age = "",
            Email = requestBody.Email,
            Password = requestBody.Password,
            Phone = "",
            Role = "Student"
        };
        
        _dbContext.Users.Add(newUser);

        _dbContext.SaveChanges();
        return Ok("Add User thành công");
    }
    
    [HttpGet("{id}")] // Route Param: Id sẽ thay đổi khi FE truyền vào
    public IActionResult GetUserById(Guid id)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.Id.Equals(id));

        var selectedQuery = query.Select(x => new Response.GetUserResponse()
        {
            FirstName = x.FirstName,
            LastName = x.LastName,
            Age = x.Age,
            Email = x.Email
        });
            
        var result = selectedQuery.FirstOrDefault();
        
        return Ok(result);
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteUserById(Guid id)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.Id == id);
        
        var user = query.FirstOrDefault();

        if (user != null)
        {
            _dbContext.Users.Remove(user);
            _dbContext.SaveChanges();
        }
        
        return Ok("Đây là User có id là " + id);
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateUserById(Guid id, Request.UpdateUserRequest requestBody)
    {
        var query = _dbContext.Users
            .Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.Id == id);
        
        var user = query.FirstOrDefault();

        if (user != null)
        {
            // _dbContext.Categories.Remove(category);
            // _dbContext.SaveChanges();
            user.FirstName = requestBody.FirstName;
            user.LastName = requestBody.LastName;
            user.Age = requestBody.Age;
            user.Email = requestBody.Email;
            user.Phone = requestBody.Phone;
            user.Password = requestBody.Password;
            
            _dbContext.Users.Update(user);
            _dbContext.SaveChanges();
        }
        return Ok("Đây là User có id là " + id);
    }
    
    [HttpPost("Login")]
    public IActionResult Login(string email, string password)
    {
        /*
         * // Lấy tất cả User trong database
           // Theo ae tại sao phải Login
           // Giới hạn quyền hạn được gọi đến các resource
           // Ví dụ: Bạn phải là User (Đã đăng kí hệ thông) thì bạn mới được mua hàng
           
           // Authentication và Authorization
           
           // Authen: Bạn có được quyền vào hệ thống của tôi không
           // Author: Sau khi vào hệ thống của tôi rồi, thì bạn có quyền gì
               // Admin thì có quyền tạo
               // Mentor thì có quyền tạo lịch rảnh
               
           // Vậy thì thông thường, chúng ta thường dùng kĩ thuật gì để xác thực và phân quyền
           // Thông thường mình hay sử dụng JWT để xác thực và phân quyền
           
           // JWT là gì: Json Web Token: Là 1 chuỗi token được mã hoá,
               // truyền giữa Client (Frontend) và Server (Backend)
               // để xác thực và phân quyền cho người dùng
           
           // JWT thường gồm 3 phần
           // Header: Chứa thông tin về thuật toán mã hoá và loại token
           // Payload: Chứa thông tin về người dùng và các quyền hạn của người dùng
           // Signature: Chứa chữ ký số để xác thực token (sign(header+payload, secret))
         */
        
        /*
         * // Đầu tiên tìm kiếm cái tài khoản với email đó, có tồn tại hay không
           // Nếu mà có, thì mình mới tình tiếp được
               // TIếp tục so sánh với password người dùng nhập vào, với password có trong database
                   // Nếu mà trùng, ok bạn chính là chủ nhân của tài khoản, tôi sẽ trả ra Jwt token cho bạn
                       // để xác thực và phần quyền
                   // Nếu mà không trùng, mày không phải chủ nhân của tài khoản, cút
           // Nếu mà không tồn tại email thì cút    
         */
        
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);
        
        query = query.Where(x => x.Email == email);

        var user = query.FirstOrDefault();
        
        if(user == null)
        {
            return BadRequest("Email không tồn tại");
        }
        
        if(user.Password != password)
        {
            return BadRequest("Password không đúng");
        }
        
        // Claims đại diện cho các thông tin nằm trong payload của Jwt
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            // Quan trọng: Claim này (new Claim(ClaimTypes.Role, user.Role),)
            // sẽ giúp mình phân quyền,
            new Claim("email", user.Email),
            new Claim("userId", user.Id.ToString()),
            new Claim("role", user.Role),
        };
        
        var token = JwtService.GenerateToken(claims, _jwtOptions);
        
        // Phần này chỉ là phần cách mà server tạo ra 1 cái Token
        // Nhưng mà, ... Chưa đủ
        
        // Chúng ta còn phải cấu hình cách mà server xử lí 1 cái Token
        // Liệu rằng Token này có thực sự là của mình hay không
        
        return Ok(token);
    }
    
    [HttpPost("ForgotPassword")]
    public IActionResult ForgotPassword()
    {
        // Lấy tất cả User trong database
        return Ok("Đây là tất cả User trong database");
    }
}

// Tạo mới User,
// GetAll User theo phân trang, và Search, Orderdy các thứ
// Get User By Id
// Update User
// Delete User