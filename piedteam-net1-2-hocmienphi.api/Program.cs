var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();

// Kiến trúc 3 Layer (Tầng).

// Tầng API
    // Chịu trách nhiệm khai báo các endpoint,
        // nhận request, trả response
    // Config hệ thống
    // Tầng API gọi tới Service
// Tầng Service
    // Chịu trách nhiệm xử lý nghiệp vụ
    // Tương tác với tầng Repository để lấy dữ liệu
    // Tầng Service gọi tới Repository
// Tầng Repository
    // Chịu trách nhiệm tương tác với Database
    // Cấu hình những thứ liên quan tới Database
    
// A có 1 cái Req là đăng nhập vào hệ thống
    // Tầng API: Muốn đăng nhập vào hệ thống á
        // Chui vô đây nè: POST /api/auth/login
            // Nhận request body {email: "tan", password: "123"}
    // Tầng API lúc này gọi xuống tầng Service có cái hàm là
        // Xử lí login: LoginHandler(email, password)
        // Lúc này hàm login trong Service hãy chạy như sau
            // Kiểm tra email | người có tồn tại trong database hay không
            // người dùng này có bị banned hay không
            // Nếu có lỗi thì trả về lỗi
            // Nếu không có lỗi thì trả về Token đăng nhập
    // Tầng Service lúc này gọi xuống tầng Repository có cái hàm là
        // GetUserByEmail(email)
        // Hàm này sẽ chạy câu lệnh SQL để
            // lấy thông tin người dùng ra khỏi database