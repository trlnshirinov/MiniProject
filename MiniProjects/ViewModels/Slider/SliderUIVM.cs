namespace MiniProjects.ViewModels.Slider
{
    public class SliderUIVM
    {
        public string Image { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }  // DB-də doldurduğun column
        public string Link { get; set; } = "#";  // default #
    }
}
