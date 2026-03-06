using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class CustomerPrintVm
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string StoreName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
        public string Username { get; set; }
        public bool InsuranceLinked { get; set; }
        public string DeviceType { get; set; }
        public string DeviceIds { get; set; }
        public bool IsBranch { get; set; }
        public int AgentNumber { get; set; }
        public string GroupName { get; set; }
        public int GroupNumber { get; set; }
        public string TraderPermission { get; set; }
        public string AgentName { get; set; }
        public bool Connected { get; set; }
        public DateTime? LastConnectedAt { get; set; }
        public string Currency { get; set; }
        public string SecretCode { get; set; }
        public bool DeleteLoan { get; set; }
        public string AppVersion { get; set; }
        public string CardImageUrl { get; set; }
        public IEnumerable<SelectListItem> Distributors { get; set; }
        public IEnumerable<SelectListItem> PriceGroups { get; set; }
        public IEnumerable<SelectListItem> Agents { get; set; }
    }
}