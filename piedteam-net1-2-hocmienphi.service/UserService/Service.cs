using Microsoft.EntityFrameworkCore;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;

using MailService = piedteam_net1_2_hocmienphi.service.Utils.Mail;

namespace piedteam_net1_2_hocmienphi.service.UserService;

public class Service : IService
{
    private readonly AppDbContext _dbContext;
    private readonly MailService.IService _mailService;

    public Service(AppDbContext dbContext, MailService.IService mailService)
    {
        _dbContext = dbContext;
        _mailService = mailService;
    }

    public async Task<List<Response.GetUserResponse>> GetAllUser(string? searchTerm, int pageIndex, int pageSize)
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
        
        var result = await selectedQuery.ToListAsync();

        return result;
    }

    public async Task<string> CreateUser(Request.CreateUserRequest requestBody)
    {
        var existUser = await _dbContext.Users.AnyAsync(x => x.Email == requestBody.Email);

        if (existUser) throw new Exception("User Exist");
        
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

        await _dbContext.SaveChangesAsync();

        var mailContent = new MailService.MailContent()
        {
            Body = MailService.MailTemplates.GetHelloMailTemplate(newUser.FirstName + " " + newUser.LastName),
            To = newUser.Email,
            Subject = "Welcome to Hoc Mien Phi System"
        };

        await _mailService.SendMail(mailContent);

        return "Add User thành công";
    }
}