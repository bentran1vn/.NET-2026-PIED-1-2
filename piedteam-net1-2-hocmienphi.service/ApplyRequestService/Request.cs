namespace piedteam_net1_2_hocmienphi.service.ApplyRequestService;

public class Request
{
    public class CreateApplyRequestRequest
    {
        public string Description { get; set; }
        public string CvLink { get; set; }
        public Guid UserId { get; set; }
        public List<Guid> CategoryIds { get; set; }
        // Mảng CategoryIds
        // Khi người dùng tạo đơn đăng ký trở thành Mentor
            // thì họ cũng phải đề cập tới
            // những Lĩnh vực mà họ có thể Mentor
    }
}