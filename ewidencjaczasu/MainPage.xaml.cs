namespace ewidencjaczasu
{
    public partial class MainPage : ContentPage
    {
      

        public MainPage()
        {
            InitializeComponent();
           



        }

       private void RegisterEntry(object? sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
           string formatedDate = now.ToString("hh:mm");

            EnterDate.Text = formatedDate;
            WorkProgressBar.Progress = WorkProgressBar.Progress+0.1;


            if (WorkProgressBar.Progress == 1)
            {
                WorkProgressBar.ProgressColor = Colors.Green;
            }
        }
        private void RegisterExit(object? sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
           string formatedDate = now.ToString("hh:mm");

            ExitDate.Text = formatedDate;
            WorkProgressBar.Progress = WorkProgressBar.Progress+0.1;

            if(WorkProgressBar.Progress==1)
            {
                WorkProgressBar.ProgressColor = Colors.Green;
            }
           
        }
    }
}
