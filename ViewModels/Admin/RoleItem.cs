using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShop.ViewModels.Admin
{
    public class RoleItem
    {
        public string DisplayName { get; set; }  // На русском (отображается в интерфейсе)
        public string Value { get; set; }        // На английском (сохраняется в БД)
    }
}
