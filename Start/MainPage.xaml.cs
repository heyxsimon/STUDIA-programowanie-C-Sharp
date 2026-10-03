namespace Start;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
        odswiez();
    }

    private void onminusclicked(object sender, EventArgs e)
    {
        if (count > 0)
        {
            count--;
        }
        odswiez();
    }

    private void onzeroclicked(object sender, EventArgs e)
    {
        count = 0;
        odswiez();
    }

    private void onplusclicked(object sender, EventArgs e)
    {
        count++;
        odswiez();
    }

    private void oncelchanged(object sender, TextChangedEventArgs e)
    {
        odswiez();
    }

    private void odswiez()
    {
        liczniklabel.Text = count.ToString();

        if (int.TryParse(celentry.Text, out int cel))
        {
            if (count >= cel)
            {
                statuslabel.Text = "cel osiągnięty!";
                statuslabel.TextColor = Colors.Green;
            }
            else
            {
                int brakuje = cel - count;
                statuslabel.Text = $"zostało {brakuje}";
            }
        }
        else
        {
            statuslabel.Text = "wpisz liczbę całkowitą";
        }
    }
}