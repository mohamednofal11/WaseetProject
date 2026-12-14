namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class PropertyImageViewModel
    {
        public int Id { get; set; }
        public string Url { get; set; } = null!;
        public bool IsMain { get; set; }
        public int SortOrder { get; set; }
    }
}
