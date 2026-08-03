namespace piedteam_net1_2_hocmienphi.api.Middlewares;

public class GlobalExceptionHandlerMiddleware : IMiddleware
{
    public  async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
            // Anh tạo ra 1 cái try catch.
            // Sau đó anh ngồi chờ kết quả của cái Request này trả ra.
            // Req lúc này tại vì bị next rồi, req sẽ đi xuống controller, service, repo.
            // Vì await ở đây nên mình có thể nhận được Response của Req
            // Response của Req ở đây có 2 trường hợp:
                // Data bình thường
                // 1 Exception Error
                    // Catch nó.
                    
            // Theo ae tại sao phải có Global Exception.
                // Hạn chế duplicate logic try-catch
                // Mình không thể cover hết tất cả các Exception được
                // Tránh bị crash app vì nếu có 1 Ex không được bắt thì app nổ
                
        }
        catch (Exception ex)
        {
            Console.WriteLine("Loi tu middleware");
            Console.WriteLine(ex.Message);
        }
    }
}