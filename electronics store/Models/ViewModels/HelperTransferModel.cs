using System.ComponentModel.DataAnnotations;

namespace electronics_store.Models.ViewModels
{
    public class HelperTransferModel
    {
        public string Info1 { get; set; } = "";
        public string Info2 { get; set; } = "";
        public string Info3 { get; set; } = "";
        public string Info4 { get; set; } = "";
        public string Info5 { get; set; } = "";
        public string Info6 { get; set; } = "";
        public bool Bool { get; set; } = false;
        public bool Bool1 { get; set; } = false;
        public bool Bool2 { get; set; } = false;
        public bool Bool3 { get; set; } = false;
        public int Number1 { get; set; } = 0;
        public int Number2 { get; set; } = 0;
        public int Number3 { get; set; } = 0;
        public List<string> List1 { get; set; } = new List<string>();
        public List<string> List2 { get; set; } = new List<string>();
        public List<string> List3 { get; set; } = new List<string>();
        public DateTime date { get; set; } = DateTime.UtcNow;
    }
}
