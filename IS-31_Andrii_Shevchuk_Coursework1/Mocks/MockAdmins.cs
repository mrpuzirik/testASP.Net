using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.Models;

namespace IS_31_Andrii_Shevchuk_Coursework1.Mocks
{     
    public class MockAdmins : IAdmins
    {
        private readonly List<Admin> _admins; 
        public MockAdmins()
        {
            _admins = new List<Admin> { 
                new Admin {login = "admin", password = "Qwerty123"},
            };

        }
        public IEnumerable<Admin> Admins => _admins;
    }
}
