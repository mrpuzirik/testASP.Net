using IS_31_Andrii_Shevchuk_Coursework1.Models;
using System.Collections;

namespace IS_31_Andrii_Shevchuk_Coursework1.interfaces
{
    public interface IAdmins
    {
        IEnumerable<Admin> Admins { get; }
    }
}
