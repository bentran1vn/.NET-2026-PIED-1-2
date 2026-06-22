using piedteam_net1_2_hocmienphi.repository.abstraction;

namespace piedteam_net1_2_hocmienphi.repository.entity;

public class Booking : BaseEntity<Guid>
{
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    // Khi nào đến bài xử lí chênh lệc múi giờ thì anh sẽ demo
    
    public Guid UserId { get; set; }
    public User User { get; set; }
    
    public Guid MentorId { get; set; }
    public Mentor Mentor { get; set; }
}