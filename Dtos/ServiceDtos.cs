using System.Collections.Generic;

namespace Glory77.Dtos
{
    public class ServiceUpsertDto
    {
        public string name { get; set; }
        public decimal? price { get; set; }
        public int? currid { get; set; }
        public decimal? pricer { get; set; }
        public decimal? priced { get; set; }
        public decimal? empprice { get; set; }
        public string lblbtn { get; set; }
        public string detail { get; set; }
        public string uniqcode { get; set; }
        public string linkid { get; set; }
        public decimal? amountlink { get; set; }
        public string typedisplay { get; set; }
        public string color { get; set; }
        public string backcolor { get; set; }
        public string textcolor { get; set; }
        public string textbackcolor { get; set; }
        public string icon { get; set; }
        public string network_id { get; set; }
        public int? amount_account_id { get; set; }
        public int? commission_account_id { get; set; }
        public string extra_amount { get; set; }
        public string extra_programming { get; set; }
        public string extra_slices { get; set; }
        public List<string> selectedFields { get; set; }
        public string path { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool success { get; set; }
        public string message { get; set; }
        public T data { get; set; }
    }
}
