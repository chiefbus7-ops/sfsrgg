using System;
using System.Collections.Generic;

namespace Glory77.Models
{
    public class AccountTransfersIndexVm
    {
        public List<object> TreeData { get; set; } = new List<object>();
        public List<AccountTransfer> Transfers { get; set; } = new List<AccountTransfer>();
    }
}