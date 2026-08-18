using Microsoft.EntityFrameworkCore;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.Utils.Mail;
using Quartz;

namespace piedteam_net1_2_hocmienphi.service.Utils.BackgroundJob;

[DisallowConcurrentExecution]
// Tôi bắt buộc Job trước đó hoàn thành xong, thì mới chạy tiếp theo.
public class SendAdvertisingJob : IJob
{
    private readonly AppDbContext _appDbContext;
    private readonly IService _mailService;

    public SendAdvertisingJob(AppDbContext appDbContext, IService mailService)
    {
        _appDbContext = appDbContext;
        _mailService = mailService;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        DateOnly todayDate = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTime(
                DateTimeOffset.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")
            ).DateTime
        );
        // Ae hiểu như thế nào về các múi giờ UTC trong lập trình.
        // var batchSize = 50;
        var batchSize = 1;
        var notSendTodayUsers = await GetBatchUsersNotSendMailToDay(todayDate, batchSize);

        try
        {
            await SendBatchMail(notSendTodayUsers, todayDate);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        
        _appDbContext.Users.UpdateRange(notSendTodayUsers);
        await _appDbContext.SaveChangesAsync();
    }

    public async Task<List<User>> GetBatchUsersNotSendMailToDay(DateOnly today, int batchSize)
    {
        var query = _appDbContext.Users
            .Where(u => u.IsDeleted == false);

        query = query.Where(u => u.SendDate < today);

        query = query
            .OrderBy(u => u.Id)
            .Take(batchSize);

        var result = await query.ToListAsync();

        return result;
    }

    public async Task SendBatchMail(List<User> users, DateOnly today)
    //2026-08-12 
    //2026-08-12
    {
        // -> mang user -> 1 mang cong viec can gui
        // Hanh dong nay goi la anh xa
        // -> Select
        // var taskList = new List<Task>();
        //
        // foreach (var x in users)
        // {
        //     var mailContent = new MailContent()
        //     {
        //         To = x.Email,
        //         Body = "HI",
        //         Subject = "HI"
        //     };
        //
        //     var userTask = Task.Run(async () =>
        //     {
        //         await _mailService.SendMail(mailContent);
        //     });
        //     
        //     taskList.Add(userTask);
        //     x.SendDate = today;
        // }
        
        var tasks = users.Select(async user =>
        {
            try
            {
                var mailContent = new MailContent { To = user.Email, Body = "HI", Subject = "HI" };
                await _mailService.SendMail(mailContent);
                user.SendDate = today; // chỉ set khi gửi THÀNH CÔNG
            }
            catch (Exception ex)
            {
                // log lỗi, KHÔNG set SendDate -> lần chạy job sau sẽ tự động thử lại user này
                Console.WriteLine(ex.Message);
            }
        });
        
        await Task.WhenAll(tasks);
    }
}


public static class TimeZoneUtils
{
    public static TimeZoneInfo GetVietnamTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"); // Windows
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh"); // Linux/macOS
        }
    }
}
// Background Job:
        // Là 1 tác vụ được thực thi ngầm,
        // Tách biệt khỏi luồng xử lí chính  
        // Tác vụ này do hệ thống thực thi
        
        // Khi nào server mình sẽ chạy công việc này:
            // Setup định kỳ (CronJob)
                // + Cứ mỗi 7h sáng là gửi thư quảng cáo cho khách hàng
                // + Xoá mềm (IsDeleted = true), theo thời gian
                // những record xoá mềm sẽ tăng lên,
                // những dòng record này là những dòng chúng ta ko động đến
                // => Dữ liệu dư thừa, database nặng lên,
                // định kì phải xoá nó đi, 1 tuần xoá 1 lần.
            // Là mình sẽ nhờ nó thay mình làm công việc này giúp mình
                // (Bận quá) (Hơi nâng cao)
                // Anh có 1 hàm là Register
                    // Xuống DB Kiểm tra Email tồn tại (5ms)
                    // Tính toán để tạo Mật khẩu Hashing (2ms)
                    // Lưu User này nào Database (5ms)
                    // Gửi email thông báo verify tài khoản. (10s)
                // Logic gửi email là 1 Logic rất là nặng,
                    // và tốn nhiều thời gian để hoàn thành
                    // mình có thể chọn khi user bấm register khỏi cho đợi email, trả ra response luôn
                    // cái việc mà gửi email thông báo sẽ do luồng Background Job gửi
    
        // Bây giờ tôi muốn gửi mail cho tất cả các user trong hệ thống vào lúc 7 sáng.
            // Đối với user ít, tầm 20 thằng thì ngon ơ rồi.
                // Cứ 7h sáng mình gọi 20 thằng đó ra gửi mail thôi
            // Đối với 1.000.000 user thì sao, 1.000.000 * 20s.
            // Xài Task.WhenAll để tối ưu
                // (Trong vòng 20s đó, sẽ có 1000 thằng được gửi mail)
                // (Vậy thì trong vòng 5giờ, sẽ gửi xong mail cho 10000000 thằng)
            // À anh ơi, tại sao mình không trong vòng 20s mình gửi 1tr thằng luôn đi
            // Một 1 Task được ra, giống như mở thêm 1 luồng bất đồng bộ chạy
            // Server xử lí 1tr luồng cùng 1 lúc không nổi !
            // Nên là mình mới đánh đổi thời gian lại, dài hơn 1 xíu, 1 lần gửi 1000 thằng thôi
            // Nhưng server vẫn chịu được và sống tốt
            
            // Thêm 1 problem nữa, bây giờ mình chỉ gửi mail 1 lúc 1000 thằng thôi,
                // vậy thì bây giờ chúng ta phải có 1 cái gì đó để đánh dấu
                // là user nào đã gửi, user nào chưa gửi
                // À, tôi nghĩ ngay isSend, ngon lành luôn, siêu System Design.
                // Cái IsSend này chỉ ngon lành khi dòng dữ liệu này đụng đến 1 lần rồi thôi
                // Ví dụ trạng thái của đơn hàng, isPending,
                // nếu như mà trong vòng 1h không thanh toán, thì mình chuyền thành iFail
                // rồi thôi, không đụng tới nữa
                
                // Vậy thì IsSend thì sao, nếu để IsSend ở User, mình sẽ không biết được
                // là ngày nào đã gửi hay chưa, Ngày 6 em để IsSend = true,
                // qua ngày 7, IsSend cũng bằng True luôn, vậy hệ thống biết kiểu gì gửi