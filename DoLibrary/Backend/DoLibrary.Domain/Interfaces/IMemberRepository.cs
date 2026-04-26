namespace DoLibrary.Domain.Interfaces;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(Guid id);
    Task<Member?> GetByEmailAsync(string email);
    Task<IEnumerable<Member>> GetAllAsync();
    Task<IEnumerable<Member>> GetActiveMembersAsync();
    Task AddAsync(Member member);
    Task UpdateAsync(Member member);
    Task DeleteAsync(Member member);
    Task<bool> ExistsByEmailAsync(string email);
}
