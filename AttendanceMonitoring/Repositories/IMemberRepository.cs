using System.Collections.Generic;
using AttendanceMonitoring.Models;

namespace AttendanceMonitoring.Repositories
{
    public interface IMemberRepository
    {
        IEnumerable<Member> GetAllMembers();
    }
}
