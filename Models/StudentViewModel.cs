namespace ProductManagement.Models
{
    public class StudentViewModel
    {
        public int StudentID { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public decimal Fees { get; set; }

        public bool IsActive { get; set; }
    }
}
