namespace BreakTimer;

public partial class MainPage : ContentPage
{
    private bool isOn = true;
    private int count = 0;
    private bool bt5, bt10, bt15 = false;
    private int sec = 0;
    private int m = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void Done()
    {
        count = 0;
        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(500), () =>
        {
            count++;
            if (count < 15)
            {
                lblDisplay.Text = "Time's Up!";
                if (isOn)
                {
                    isOn = false;
                    ftmMain.Background = Colors.Red;
                }
                else
                {
                    isOn = true;
                    ftmMain.Background = Colors.White;
                }

                return true;
            }
            else
            {
                return false;
            }
        });
    }
    
    private  void CountDown() {
        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (bt5)
            {
                sec++;
                if (sec == 60)
                {
                    sec = 0;
                    m--;
                    lblDisplay.Text = m + " minutes left";
                }
                if (m < 0)
                {
                    lblDisplay.Text = "Time's Up!";
                    bt5 = false;
                    Done();
                }
            }

            if (bt10)
            {
                sec++;
                if (sec == 60)
                {
                    sec = 0;
                    m--;
                    lblDisplay.Text = m + " minutes left";
                }
                if (m < 0)
                {
                    lblDisplay.Text = "Time's Up!";
                    bt10 = false;
                    Done();
                }
            }
            if (bt15)
            {
                sec++;
                if (sec == 60)
                {
                    sec = 0;
                    m--;
                    lblDisplay.Text = m + " minutes left";
                }
                if (m < 0)
                {
                    lblDisplay.Text = "Time's Up!";
                    bt15 = false;
                    Done();
                }
            }
            return true;
        } );
    }
    
    private void take5_OnClicked(object sender, EventArgs e)
    {
        btn5.IsEnabled = false;
        btn10.IsEnabled = false;
        btn15.IsEnabled = false;
        m = 5;
        bt5 = true;
        lblDisplay.Text = m + " minutes left";
        CountDown();

    }

    private void take10_OnClicked(object sender, EventArgs e)
    {
        btn5.IsEnabled = false;
        btn10.IsEnabled = false;
        btn15.IsEnabled = false;
        m = 10;
        bt10 = true;
        lblDisplay.Text = m + " minutes left";
        CountDown();
        
    }

    private void take15_OnClicked(object sender, EventArgs e)
    {
        btn5.IsEnabled = false;
        btn10.IsEnabled = false;
        btn15.IsEnabled = false;
        m = 15;
        bt15 = true;
        lblDisplay.Text = m + " minutes left";
        CountDown();
    }

    private void Reset_OnClicked(object sender, EventArgs e)
    {
        lblDisplay.Text = "Break Time!";
        isOn = false;
        sec = 0;
        ftmMain.Background = Colors.White;
        bt5 = false;
        bt10 = false;
        bt15 = false;
        btn5.IsEnabled = true;
        btn10.IsEnabled = true;
        btn15.IsEnabled = true;
    }
}