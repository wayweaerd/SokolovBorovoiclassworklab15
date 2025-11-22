using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Lab15;

public partial class MainWindow : Window
{
    private Random _random = new Random();
    TextBlock _lastTextBlockClicked;
    bool _findingMatch = false;
    DispatcherTimer _timer = new DispatcherTimer();
    int _tenthsOfSecondsElapsed;
    int _mathesFound;
    private const int TotalPairs = 10;
    private readonly List<string> animalEmoji = new List<string>()
        {
            "🤐","🤐",
            "😆","😆",
            "🤡","🤡",
            "😀","😀",
            "🏍","🏍",
            "🍔","🍔",
            "🍭","🍭",
            "🍟","🍟",
            "🙄","🙄",
            "🐀","🐀",

        };


    public MainWindow()
    {
        InitializeComponent();
        InitializeTimer();
        SetUpGame();


    }
    private void AssignRandomEmojis()
    {
        var emojis = new List<string>(animalEmoji);
        foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
        {
            if (textBlock.Name != "timeTextBlock")
            {
                textBlock.Visibility = Visibility.Visible;
                int index = _random.Next(animalEmoji.Count);
                string nextEmoji = animalEmoji[index];
                textBlock.Text = nextEmoji;
                animalEmoji.RemoveAt(index);
            }
        }
    }
    private void InitializeTimer()
    {
        _timer.Interval = TimeSpan.FromSeconds(.1);
        _timer.Tick += Timer_Tick;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _tenthsOfSecondsElapsed++;
        timeTextBlock.Text = $"{_tenthsOfSecondsElapsed / 10F:0.0s}";
        if (_mathesFound == TotalPairs)
        {
            _timer.Stop();
            timeTextBlock.Text += "-Play again?";
        }
    }

    private void SetUpGame()
    {
        AssignRandomEmojis();
        _timer.Start();
        _tenthsOfSecondsElapsed = 0;
        _mathesFound = 0;
    }

    private void TextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (!(sender is  TextBlock clickedTextBlock && clickedTextBlock.Visibility == Visibility.Visible))
            return;
        if (!_findingMatch)
        {
            clickedTextBlock.Visibility = Visibility.Hidden;
            _lastTextBlockClicked = clickedTextBlock;
            _findingMatch = true;
            return;
        }
        if (clickedTextBlock == _lastTextBlockClicked)
            return;
        if (clickedTextBlock.Text == _lastTextBlockClicked.Text)
        {
            clickedTextBlock.Visibility = Visibility.Hidden;
            _lastTextBlockClicked.Visibility = Visibility.Hidden;
            _mathesFound++;
        }
        else
        {
            _lastTextBlockClicked.Visibility = Visibility.Visible;
        }
        _findingMatch = false;
    }

    private void TimeTextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_mathesFound == TotalPairs)
        {
            SetUpGame();
        }
    }
}