namespace Minesweeper;

public partial class Form1 : Form
{

    private record Level(string Name, int Rows, int Cols, int Mines)
    {
        public override string ToString() => $"{Name} ({Cols} x{Rows}, {Mines} mines)";
    }
    private static readonly Level[] levels =
    {
            new("Beginner", 10, 10, 10),
            new("Intermediate", 16, 16, 40),
            new("Expert", 16, 30, 99)
        };
    private const int HEADER_HEIGHT = 84;
    private Level _level = levels[0];
    private readonly MinesBoardUI _board = new MinesBoardUI();
    private readonly Label _lblStatus = new Label();
    private readonly Button _btnNew = new Button();
    private readonly ComboBox _cmbLevel = new ComboBox();


    public Form1()
    {
        InitializeComponent();
        AutoScaleMode = AutoScaleMode.None;
        SetupUI();
        UpdateStatus();
    }

    private void SetupUI()
    {
        Text = "Minesweeper";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbLevel.Width = 220;
        _cmbLevel.Location = new Point(10, 12);
        _cmbLevel.Items.AddRange(levels);
        _cmbLevel.SelectedIndex = 0;
        _cmbLevel.SelectedIndexChanged += (s, e) =>
        {
            _level = (Level)_cmbLevel.SelectedItem!;
            StartNewGame();
        };
        _lblStatus.AutoSize = true;
        _lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        _lblStatus.Location = new Point(10, 48);

        _btnNew.Text = "New Game";
        _btnNew.Size = new Size(100, 30);
        _btnNew.Click += (s, e) => StartNewGame();

        _board.Location = new Point(10, HEADER_HEIGHT);
        _board.NewGame(_level.Rows, _level.Cols, _level.Mines);
        _board.CellClick += (s, e) => UpdateStatus();

        Controls.Add(_cmbLevel);
        Controls.Add(_lblStatus);
        Controls.Add(_btnNew);
        Controls.Add(_board);

        ResizeToBoard();
    }
    private void ResizeToBoard()
    {
        ClientSize = new Size(Math.Max(_board.Width + 20, _cmbLevel.Width + 30), _board.Height + HEADER_HEIGHT + 10);
        _btnNew.Location = new Point(ClientSize.Width - _btnNew.Width - 10, 10);
        
        CenterToScreen();
    }
    
    private void CenterToScreen()
    {
        Rectangle area = Screen.FromControl(this).WorkingArea;
        Location = new Point((area.Width - Width) / 2, (area.Height - Height) / 2);
    }

    private void StartNewGame()
    {
        _board.NewGame(_level.Rows, _level.Cols, _level.Mines);
        ResizeToBoard();
        UpdateStatus();
    }
    private void UpdateStatus()
    {
        if (_board.IsLost)
        {
            _lblStatus.Text = "Game over! You hit a mine.";
        }
        else if (_board.IsFinish)
        {
            _lblStatus.Text = "You win!";
        }
        else
        {
            _lblStatus.Text = $"Mines left: {_board.MinesCount - _board.FlagsCount}";
        }
    }

}