namespace ELearning_Management_System.ViewModels
{
    public class GetStudentsVM
    {
        public List<GetStudentViewModel> StudentViewModel { get; set; } = new();
        public string Color { get; set; } = string.Empty;
        public string Msg { get; set; } = string.Empty;
    }
    public class GetStudentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? ImageUrl { get; set; }
    }
}
