using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedingVouchersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public FeedingVouchersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public class WalletTxnRowDto
        {
            public long Id { get; set; }
            public string Number { get; set; } = "";
            public string Date { get; set; } = "";
            public string Customer { get; set; } = "";
            public string Network { get; set; } = "";
            public decimal Amount { get; set; }
            public string Currency { get; set; } = "YER";
            public string TransferNo { get; set; } = "";
            public string Sender { get; set; } = "";
            public string Receiver { get; set; } = "";
            public string VoucherNo { get; set; } = "";
            public string Status { get; set; } = "جديد";
            public string Time { get; set; } = "";
            public string Code { get; set; } = "";
            public string Response { get; set; } = "";
            public string Cashier { get; set; } = "";
            public decimal? ActualAmount { get; set; }
            public string Period { get; set; } = "";
        }

        [HttpGet]
        [HttpGet]
        public IActionResult Get()
        {
            var data = _context.FeedingVouchers
                .OrderByDescending(v => v.CreatedAt)
                .Select(v => new WalletTxnRowDto
                {
                    Id = v.Id,
                    Number = v.Number ?? "",
                    Date = v.Date.ToString("MM-dd-yyyy"),
                    Customer = v.Account ?? "",
                    Network = v.CostCenter ?? "",
                    Amount = v.Amount,
                    Currency = "YER",
                    TransferNo = v.Reference ?? "",
                    Sender = v.Account ?? "",
                    Receiver = "",
                    VoucherNo = v.Number ?? "",
                    Status = v.Status ?? "جديد",
                    Time = v.CreatedAt.ToLocalTime().ToString("HH:mm"),
                    Code = v.Number ?? "",
                    Response = v.Statement ?? "",
                    Cashier = v.CreatedBy ?? "",
                    ActualAmount = v.Amount,
                    Period = $"{v.Date:yyyy}.{v.Date:MM}"
                })
                .ToList();

            return Ok(new { data });
        }
    }
}
