namespace Calculator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnHistoryTabClicked(object sender, EventArgs e)
        {
            HistoryView.IsVisible = true;
            MemoryView.IsVisible = false;
        }

        private void OnMemoryTabClicked(object sender, EventArgs e)
        {
            HistoryView.IsVisible = false;
            MemoryView.IsVisible = true;
        }
    }
}
