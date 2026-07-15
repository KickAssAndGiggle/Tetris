using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Schema;
using WMPLib;
namespace Tetris
{
    public partial class frmMain : Form
    {

        private enum Tetromino
        {
            LINE = 0,
            FORWARD_L = 1,
            BACKWARD_L = 2,
            BLOCK = 3,
            FORWARD_Z = 4,
            BACKWARD_Z = 5,
            TEE = 6
        }

        private struct Block
        {
            public int row;
            public int col;
            public int minCol;
            public int maxCol;
            public bool falling;
            public PictureBox pic;
            public Tetromino partOf;
        }

        private bool[,] _grid;
        private Block[] _blocks;
        private Tetromino _nextTeromino;
        private int _areaTop = 44;
        private int _areaLeft = 30;

        private int _rotation = 0;

        private bool _rightPressed;
        private bool _leftPressed;
        private bool _upPressed;
        private bool _downPressed;

        private bool _mustRight;
        private bool _mustLeft;
        private bool _mustUp;
        private bool _mustDown;

        private int _level = 1;
        private int _score = 0;
        private int _totalRowsCleared = 0;

        private PictureBox[] _nextPics = new PictureBox[4];

        private Random _rnd = new Random(Environment.TickCount);
        private string appFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        private WindowsMediaPlayer _musicPlayer;


        public frmMain()
        {
            
            InitializeComponent();          

            _grid = new bool[20, 10];

            this.KeyDown += FrmMain_KeyDown;
            this.KeyUp += FrmMain_KeyUp;

            if (!appFolder.EndsWith("\\"))
            {
                appFolder += "\\";
            }

            Thread startMusicThread = new Thread(new ThreadStart(PlayMusic));
            startMusicThread.Start();

        }

        private void FrmMain_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                _leftPressed = false;
            }
            else if (e.KeyCode == Keys.Right)
            {
                _rightPressed = false;
            }
            else if (e.KeyCode == Keys.Down)
            {
                _downPressed = false;
            }
        }

        private void FrmMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                _rightPressed = false;
                _leftPressed = true;
                _mustRight = false;
                _mustLeft = true;
            }
            else if (e.KeyCode == Keys.Right)
            {
                _leftPressed = false;
                _rightPressed = true;
                _mustLeft= false;
                _mustRight = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                _downPressed = true;
                _mustDown= true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                _upPressed = true;
                _mustUp = true;
            }
        }

        private void startTimer_Tick(object sender, EventArgs e)
        {
            startTimer.Stop();
            StartNewGame();
        }



        private void StartNewGame()
        {

            _level = 1;
            _score = 0;
            _totalRowsCleared = 0;

            _upPressed = false;
            _downPressed = false;
            _leftPressed = false;
            _rightPressed = false;

            _mustUp = false;
            _mustDown = false;
            _mustLeft = false;
            _mustRight = false;

            this.BackColor = Color.Indigo;
            lblLevel.Text = "1";
            lblLevelText.Text = "(Nice and chilled)";

            _nextTeromino = Tetromino.LINE;
            GenerateNewTetromino();
            SelectNextTetramino();

            forceMoveTimer.Interval = 500;
            processTimer.Start();
            forceMoveTimer.Start();

        }

        private void CheckForLevelUp()
        {

            if (_level == 1 && _totalRowsCleared >= 10)
            {
                _level = 2;
                lblLevel.Text = "2";
                lblLevelText.Text = "Still chilling";
                this.BackColor = Color.FromArgb(255, 10, 55, 20);
                SpeedUp();
            }
            else if (_level == 2 && _totalRowsCleared >= 20)
            {
                _level = 3;
                lblLevel.Text = "3";
                lblLevelText.Text = "Heating up...";
                this.BackColor = Color.FromArgb(255, 110, 100, 60);
                SpeedUp();
            }
            else if (_level == 3 && _totalRowsCleared >= 30)
            {
                _level = 4;
                lblLevel.Text = "4";
                lblLevelText.Text = "Feeling the pressure?";
                this.BackColor = Color.FromArgb(255, 60, 100, 110);
                SpeedUp();
            }
            else if (_level == 4 && _totalRowsCleared >= 40)
            {
                _level = 5;
                lblLevel.Text = "5";
                lblLevelText.Text = "Tap those fingers!";
                this.BackColor = Color.FromArgb(255, 35, 35, 50);
                SpeedUp();
            }
            else if (_level == 5 && _totalRowsCleared >= 50)
            {
                _level = 6;
                lblLevel.Text = "6";
                lblLevelText.Text = "You're doomed!";
                this.BackColor = Color.FromArgb(255, 60, 30, 30);
                SpeedUp();
            }
            else if (_level == 6 && _totalRowsCleared >= 60)
            {
                _level = 7;
                lblLevel.Text = "7";
                lblLevelText.Text = "Mummy!";
                this.BackColor = Color.FromArgb(255, 90, 90, 20);
                SpeedUp();
            }
            else if (_level == 7 && _totalRowsCleared >= 70)
            {
                _level = 8;
                lblLevel.Text = "8";
                lblLevelText.Text = "I'm too young to die!";
                this.BackColor = Color.FromArgb(255, 90, 70, 105);
                SpeedUp();
            }
            else if (_level == 8 && _totalRowsCleared >= 80)
            {
                _level = 9;
                lblLevel.Text = "9";
                lblLevelText.Text = "This is insanity!";
                this.BackColor = Color.FromArgb(255, 45, 110, 90);
                SpeedUp();
            }
            else if (_level == 9 && _totalRowsCleared >= 90)
            {
                _level = 10;
                lblLevel.Text = "10";
                lblLevelText.Text = "UNLIMITED POWER!";
                this.BackColor = Color.FromArgb(255, 110, 60, 60);
                SpeedUp();
            }

        }


        private void SpeedUp()
        {
            if (forceMoveTimer.Interval > 50)
            {
                forceMoveTimer.Stop();
                forceMoveTimer.Interval = forceMoveTimer.Interval - 50;
                forceMoveTimer.Start();
            }
        }


        private void SelectNextTetramino()
        {

            int rand = _rnd.Next(0, 100);

            if (rand < 8)
            {
                _nextTeromino = Tetromino.LINE;
            }
            else if (rand >= 8 && rand < 26)
            {
                _nextTeromino = Tetromino.FORWARD_L;
            }
            else if (rand >= 26 && rand < 44)
            {
                _nextTeromino = Tetromino.BACKWARD_L;
            }
            else if (rand >= 44 && rand < 62)
            {
                _nextTeromino = Tetromino.FORWARD_Z;
            }
            else if (rand >= 62 && rand < 80)
            {
                _nextTeromino = Tetromino.BACKWARD_Z;
            }
            else if (rand >= 80 && rand < 90)
            {
                _nextTeromino = Tetromino.TEE;
            }
            else
            {
                _nextTeromino = Tetromino.BLOCK;
            }

            for (int nn = 0; nn < 4; nn++)
            {
                if (_nextPics[nn] == null)
                {
                    _nextPics[nn] = new PictureBox()
                    {
                        Width = 32,
                        Height = 32,
                        Image = blockMaster.Image,
                        SizeMode = PictureBoxSizeMode.StretchImage
                    };
                    this.Controls.Add(_nextPics[nn]);
                }
            }

            if (_nextTeromino == Tetromino.BLOCK)
            {
                _nextPics[0].Left = 520;
                _nextPics[0].Top = 380;
                _nextPics[1].Left = 552;
                _nextPics[1].Top = 380;
                _nextPics[2].Left = 520;
                _nextPics[2].Top = 412;
                _nextPics[3].Left = 552;
                _nextPics[3].Top = 412;
            }
            else if (_nextTeromino == Tetromino.LINE)
            {
                _nextPics[0].Left = 488;
                _nextPics[0].Top = 390;
                _nextPics[1].Left = 520;
                _nextPics[1].Top = 390;
                _nextPics[2].Left = 552;
                _nextPics[2].Top = 390;
                _nextPics[3].Left = 584;
                _nextPics[3].Top = 390;
            }
            else if (_nextTeromino == Tetromino.TEE)
            {
                _nextPics[0].Left = 536;
                _nextPics[0].Top = 380;
                _nextPics[1].Left = 504;
                _nextPics[1].Top = 412;
                _nextPics[2].Left = 536;
                _nextPics[2].Top = 412;
                _nextPics[3].Left = 568;
                _nextPics[3].Top = 412;
            }
            else if (_nextTeromino == Tetromino.FORWARD_L)
            {
                _nextPics[0].Left = 568;
                _nextPics[0].Top = 380;
                _nextPics[1].Left = 504;
                _nextPics[1].Top = 412;
                _nextPics[2].Left = 536;
                _nextPics[2].Top = 412;
                _nextPics[3].Left = 568;
                _nextPics[3].Top = 412;
            }
            else if (_nextTeromino == Tetromino.BACKWARD_L)
            {
                _nextPics[0].Left = 504;
                _nextPics[0].Top = 380;
                _nextPics[1].Left = 504;
                _nextPics[1].Top = 412;
                _nextPics[2].Left = 536;
                _nextPics[2].Top = 412;
                _nextPics[3].Left = 568;
                _nextPics[3].Top = 412;
            }
            else if (_nextTeromino == Tetromino.FORWARD_Z)
            {
                _nextPics[0].Left = 568;
                _nextPics[0].Top = 380;
                _nextPics[1].Left = 536;
                _nextPics[1].Top = 380;
                _nextPics[2].Left = 536;
                _nextPics[2].Top = 412;
                _nextPics[3].Left = 504;
                _nextPics[3].Top = 412;
            }
            else if (_nextTeromino == Tetromino.BACKWARD_Z)
            {
                _nextPics[0].Left = 504;
                _nextPics[0].Top = 380;
                _nextPics[1].Left = 536;
                _nextPics[1].Top = 380;
                _nextPics[2].Left = 536;
                _nextPics[2].Top = 412;
                _nextPics[3].Left = 568;
                _nextPics[3].Top = 412;
            }

        }

        private void processTimer_Tick(object sender, EventArgs e)
        {
            if (_leftPressed || _mustLeft)
            {
                _mustLeft = false;
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    if (_blocks[nn].falling && _blocks[nn].col > _blocks[nn].minCol)
                    {
                        if (_grid[_blocks[nn].row, _blocks[nn].col - 1])
                        {
                            return;
                        }
                    }
                }
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    if (_blocks[nn].falling && _blocks[nn].col > _blocks[nn].minCol)
                    {
                        _blocks[nn].col -= 1;
                        _blocks[nn].pic.Left -= 32;
                    }
                }
            }
            else if (_rightPressed || _mustRight)
            {
                _mustRight = false;
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    if (_blocks[nn].falling && _blocks[nn].col < _blocks[nn].maxCol)
                    {
                        if (_grid[_blocks[nn].row, _blocks[nn].col + 1])
                        {
                            return;
                        }
                    }
                }
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    if (_blocks[nn].falling && _blocks[nn].col < _blocks[nn].maxCol)
                    {
                        _blocks[nn].col += 1;
                        _blocks[nn].pic.Left += 32;
                    }
                }
            }
            else if (_downPressed || _mustDown)
            {
                _mustDown = false;
                MoveFallingBlocksDown();
            }
            else if (_upPressed || _mustUp)
            {
                _mustUp = false;
                RotateFallingBlocks();
                _upPressed = false;
            }
        }


        private void forceMoveTimer_Tick(object sender, EventArgs e)
        {
            MoveFallingBlocksDown();
        }


        private void RotateFallingBlocks()
        {
            
            Tetromino current = _blocks[_blocks.Length - 1].partOf;

            if (current == Tetromino.BLOCK)
            {
                return;
            }

            switch (current)
            {

                case Tetromino.LINE:

                    #region Line rotation

                    if (_rotation == 0)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow + 1, pivotPoint] &&
                            !_grid[currentRow + 2, pivotPoint] &&
                            !_grid[currentRow - 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint, 0, 9);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 0, 9);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow + 1, pivotPoint, 0, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 2, pivotPoint, 0, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 1)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (pivotPoint == 9)
                        {
                            pivotPoint = 8;
                        }
                        else if (pivotPoint < 2)
                        {
                            pivotPoint = 2;
                        }
                        if (!_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow, pivotPoint - 2])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 2, 0, 6);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint - 1, 1, 7);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint, 2, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow, pivotPoint + 1, 3, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 2)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 3].col;
                        int currentRow = _blocks[_blocks.Length - 3].row;
                        if (!_grid[currentRow + 1, pivotPoint] &&
                            !_grid[currentRow - 2, pivotPoint] &&
                            !_grid[currentRow - 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 2, pivotPoint, 0, 9);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow - 1, pivotPoint, 0, 9);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint, 0, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint, 0, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 3)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 3].col;
                        int currentRow = _blocks[_blocks.Length - 3].row;
                        if (pivotPoint >= 8)
                        {
                            pivotPoint = 7;
                        }
                        else if (pivotPoint == 0)
                        {
                            pivotPoint = 1;
                        }
                        if (!_grid[currentRow, pivotPoint + 2] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow, pivotPoint - 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 1, 0, 6);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 7);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 2, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow, pivotPoint + 2, 3, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    break;

                #endregion

                case Tetromino.FORWARD_L:

                    #region Forward L rotation

                    if (_rotation == 0)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow - 1, pivotPoint] &&
                            !_grid[currentRow + 1, pivotPoint] &&
                            !_grid[currentRow + 1, pivotPoint + 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow + 1, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint + 1, 1, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 1)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (pivotPoint == 0)
                        {
                            pivotPoint = 1;
                        }
                        if (!_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint - 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow + 1, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow, pivotPoint + 1, 2, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 2)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 3].col;
                        int currentRow = _blocks[_blocks.Length - 3].row;
                        if (!_grid[currentRow - 1, pivotPoint - 1] &&
                            !_grid[currentRow - 1, pivotPoint] &&
                            !_grid[currentRow + 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint - 1, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow - 1, pivotPoint, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint, 1, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 3)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 3].col;
                        int currentRow = _blocks[_blocks.Length - 3].row;
                        if (pivotPoint == 9)
                        {
                            pivotPoint = 8;
                        }
                        if (!_grid[currentRow - 1, pivotPoint + 1] &&
                            !_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow, pivotPoint + 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 2, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow - 1, pivotPoint + 1, 2, 9);
                        }
                        else
                        {
                            return;
                        }
                    }

                    break;

                #endregion

                case Tetromino.BACKWARD_L:

                    #region Backward L rotation

                    if (_rotation == 0)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow - 1, pivotPoint] &&
                            !_grid[currentRow - 1, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow - 1, pivotPoint + 1, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint, 0, 8);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 1)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 3].col;
                        int currentRow = _blocks[_blocks.Length - 3].row;
                        if (pivotPoint == 0)
                        {
                            pivotPoint = 1;
                        }
                        if (!_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint + 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 2, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint + 1, 2, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 2)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow + 1, pivotPoint - 1] &&
                            !_grid[currentRow + 1, pivotPoint] &&
                            !_grid[currentRow - 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow + 1, pivotPoint - 1, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow + 1, pivotPoint, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow - 1, pivotPoint, 1, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 3)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (pivotPoint == 9)
                        {
                            pivotPoint = 8;
                        }
                        if (!_grid[currentRow - 1, pivotPoint - 1] &&
                            !_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow - 1, pivotPoint + 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow, pivotPoint + 1, 2, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    break;

                #endregion

                case Tetromino.FORWARD_Z:

                    #region Forward Z rotation

                    if (_rotation == 0 || _rotation == 2)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow - 1, pivotPoint] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint + 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint + 1, 1, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 1 || _rotation == 3)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (pivotPoint == 0)
                        {
                            pivotPoint = 1;
                        }
                        if (!_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint] &&
                            !_grid[currentRow + 1, pivotPoint - 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint + 1, 2, 9);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow + 1, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint - 1, 0, 7);
                        }
                        else
                        {
                            return;
                        }
                    }

                    break;

                    #endregion

                case Tetromino.BACKWARD_Z:

                    #region Backward Z rotation

                    if (_rotation == 0 || _rotation == 2)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow - 1, pivotPoint + 1] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint + 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint + 1, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint, 0, 8);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 1 || _rotation == 3)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (pivotPoint == 0)
                        {
                            pivotPoint = 1;
                        }
                        if (pivotPoint == 9)
                        {
                            pivotPoint = 8;
                        }
                        if (!_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow + 1, pivotPoint] &&
                            !_grid[currentRow + 1, pivotPoint + 1])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow + 1, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint + 1, 2, 9);
                        }
                        else
                        {
                            return;
                        }
                    }

                    break;

                #endregion

                case Tetromino.TEE:

                    if (_rotation == 0)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow - 1, pivotPoint] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint, 0, 8);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 1)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (pivotPoint == 0)
                        {
                            pivotPoint = 1;
                        }
                        if (pivotPoint == 9)
                        {
                            pivotPoint = 8;
                        }
                        if (!_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow + 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 2, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint, 1, 8);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 2)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (!_grid[currentRow - 1, pivotPoint] &&
                            !_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow + 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow - 1, pivotPoint, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 9);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint - 1, 0, 8);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow + 1, pivotPoint, 1, 9);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else if (_rotation == 3)
                    {
                        int pivotPoint = _blocks[_blocks.Length - 2].col;
                        int currentRow = _blocks[_blocks.Length - 2].row;
                        if (pivotPoint == 0)
                        {
                            pivotPoint = 1;
                        }
                        if (pivotPoint == 9)
                        {
                            pivotPoint = 8;
                        }
                        if (!_grid[currentRow, pivotPoint - 1] &&
                            !_grid[currentRow, pivotPoint + 1] &&
                            !_grid[currentRow - 1, pivotPoint])
                        {
                            RepositionFallingBlock(_blocks.Length - 1, currentRow, pivotPoint - 1, 0, 7);
                            RepositionFallingBlock(_blocks.Length - 2, currentRow, pivotPoint, 1, 8);
                            RepositionFallingBlock(_blocks.Length - 3, currentRow, pivotPoint + 1, 2, 9);
                            RepositionFallingBlock(_blocks.Length - 4, currentRow - 1, pivotPoint, 1, 8);
                        }
                        else
                        {
                            return;
                        }
                    }
                    break;

            }

            _rotation += 1;
            if (_rotation > 3)
            {
                _rotation = 0;
            }

        }


        private void RepositionFallingBlock(int index, int newRow, int newCol, int newMinCol, int newMaxCol)
        {
            _blocks[index].row = newRow;
            _blocks[index].col = newCol;
            _blocks[index].pic.Top = _areaTop + (newRow * 32);
            _blocks[index].pic.Left = _areaLeft + (newCol * 32);
            _blocks[index].minCol = newMinCol;
            _blocks[index].maxCol = newMaxCol;
        }


        private void MoveFallingBlocksDown()
        {

            bool land = false;
            for (int nn = 0; nn < _blocks.Length; nn++)
            {
                if (_blocks[nn].falling)
                {
                    if (_blocks[nn].row == 19 || _grid[_blocks[nn].row + 1, _blocks[nn].col])
                    {
                        land = true;
                        break;
                    }
                }
            }

            if (!land)
            {
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    if (_blocks[nn].falling)
                    {
                        _blocks[nn].row += 1;
                        _blocks[nn].pic.Top += 32;
                    }
                }
            }
            else
            {
                bool gameOver = false;
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    if (_blocks[nn].falling)
                    {
                        _blocks[nn].falling = false;
                        _grid[_blocks[nn].row, _blocks[nn].col] = true;
                        if (_blocks[nn].row == 0)
                        {
                            gameOver = true;
                        }
                    }
                }
                if (!gameOver)
                {
                    CheckForRows();
                    CheckForLevelUp();
                    GenerateNewTetromino();
                    SelectNextTetramino();
                }
                else
                {
                    processTimer.Stop();
                    forceMoveTimer.Stop();
                    DialogResult res = MessageBox.Show("Game over!" + Environment.NewLine + Environment.NewLine + "Final score: " + _score.ToString() + 
                        Environment.NewLine + Environment.NewLine + "Play again?", "Game over", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (res != DialogResult.Yes)
                    {
                        Application.ExitThread();
                        Application.Exit();
                    }
                    for (int nn = 0; nn < _blocks.Length; nn++)
                    {
                        _grid[_blocks[nn].row, _blocks[nn].col] = false;
                    }
                    for (int nn = 0; nn < _blocks.Length; nn++)
                    {
                        this.Controls.Remove(_blocks[nn].pic);
                    }
                    _blocks= null;
                    StartNewGame();
                }
            }

        }



        private void CheckForRows()
        {

            int rowsCleared = 0;
            List<int> clearedIndexes = new List<int>();

            for (int yy = 0; yy <= 19; yy++)
            {
                bool rowCleared = true;
                for (int xx = 0; xx <= 9; xx++)
                {
                    if (!_grid[yy, xx])
                    {
                        rowCleared = false;
                        break;
                    }
                }
                if (rowCleared)
                {
                    clearedIndexes.Add(yy);
                    rowsCleared += 1;
                }
            }

            if (rowsCleared > 0)
            {
                _totalRowsCleared += rowsCleared;
                _score += (rowsCleared * 100);
                if (rowsCleared == 3)
                {
                    _score += 200;
                }
                else if (rowsCleared == 4)
                {
                    _score += 400;
                }
                lblScore.Text = _score.ToString();
                List<Block> keeps = new List<Block>();
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    if (!clearedIndexes.Contains(_blocks[nn].row))
                    {
                        keeps.Add(_blocks[nn]);
                    }
                    else
                    {
                        _grid[_blocks[nn].row, _blocks[nn].col] = false;
                        this.Controls.Remove(_blocks[nn].pic);
                    }
                }
                _blocks = keeps.ToArray();
                foreach (int r in clearedIndexes)
                {
                    for (int nn = 0; nn < _blocks.Length; nn++)
                    {
                        if (_blocks[nn].row < r)
                        {
                            _blocks[nn].row += 1;
                            _blocks[nn].pic.Top += 32;
                        }
                    }
                }
                for (int yy = 0; yy <= 19; yy++)
                {
                    for (int xx = 0; xx <= 9; xx++)
                    {
                        _grid[yy, xx] = false;
                    }
                }
                for (int nn = 0; nn < _blocks.Length; nn++)
                {
                    _grid[_blocks[nn].row, _blocks[nn].col] = true;
                }
            }

        }


        private void GenerateSingleBlock(List<Block> allBlocks, int row, int col, int minCol, int maxCol, Tetromino tet)
        {

            Block b = new Block()
            {
                row = row,
                col = col,
                pic = new PictureBox()
                {
                    Image = blockMaster.Image,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Width = 32,
                    Height = 32,
                    Top = _areaTop + (row * 32),
                    Left = _areaLeft + (col * 32)
                },
                falling = true,
                minCol= minCol,
                maxCol= maxCol,
                partOf = tet
            };

            this.Controls.Add(b.pic);
            allBlocks.Add(b);
        }


        public void GenerateNewTetromino()
        {

            List<Block> allBlocks = new List<Block>();
            if (_blocks != null && _blocks.Length > 0)
            {
                allBlocks.AddRange(_blocks);
            }

            _rotation = 0;

            switch (_nextTeromino)
            {

                case Tetromino.LINE:

                    GenerateSingleBlock(allBlocks, 0, 3, 0, 6, Tetromino.LINE);
                    GenerateSingleBlock(allBlocks, 0, 4, 1, 7, Tetromino.LINE);
                    GenerateSingleBlock(allBlocks, 0, 5, 2, 8, Tetromino.LINE);
                    GenerateSingleBlock(allBlocks, 0, 6, 3, 9, Tetromino.LINE);
                    break;

                case Tetromino.FORWARD_L:

                    GenerateSingleBlock(allBlocks, 0, 6, 2, 9, Tetromino.FORWARD_L);
                    GenerateSingleBlock(allBlocks, 1, 4, 0, 7, Tetromino.FORWARD_L);
                    GenerateSingleBlock(allBlocks, 1, 5, 1, 8, Tetromino.FORWARD_L);
                    GenerateSingleBlock(allBlocks, 1, 6, 2, 9, Tetromino.FORWARD_L);
                    break;

                case Tetromino.BACKWARD_L:

                    GenerateSingleBlock(allBlocks, 0, 4, 0, 7, Tetromino.BACKWARD_L);
                    GenerateSingleBlock(allBlocks, 1, 4, 0, 7, Tetromino.BACKWARD_L);
                    GenerateSingleBlock(allBlocks, 1, 5, 1, 8, Tetromino.BACKWARD_L);
                    GenerateSingleBlock(allBlocks, 1, 6, 2, 9, Tetromino.BACKWARD_L);
                    break;

                case Tetromino.BLOCK:

                    GenerateSingleBlock(allBlocks, 0, 4, 0, 8, Tetromino.BLOCK);
                    GenerateSingleBlock(allBlocks, 0, 5, 1, 9, Tetromino.BLOCK);
                    GenerateSingleBlock(allBlocks, 1, 4, 0, 8, Tetromino.BLOCK);
                    GenerateSingleBlock(allBlocks, 1, 5, 1, 9, Tetromino.BLOCK);
                    break;

                case Tetromino.FORWARD_Z:

                    GenerateSingleBlock(allBlocks, 0, 6, 2, 9, Tetromino.FORWARD_Z);
                    GenerateSingleBlock(allBlocks, 0, 5, 1, 8, Tetromino.FORWARD_Z);
                    GenerateSingleBlock(allBlocks, 1, 5, 1, 8, Tetromino.FORWARD_Z);
                    GenerateSingleBlock(allBlocks, 1, 4, 0, 7, Tetromino.FORWARD_Z);
                    break;

                case Tetromino.BACKWARD_Z:

                    GenerateSingleBlock(allBlocks, 0, 4, 0, 7, Tetromino.BACKWARD_Z);
                    GenerateSingleBlock(allBlocks, 0, 5, 1, 8, Tetromino.BACKWARD_Z);
                    GenerateSingleBlock(allBlocks, 1, 5, 1, 8, Tetromino.BACKWARD_Z);
                    GenerateSingleBlock(allBlocks, 1, 6, 2, 9, Tetromino.BACKWARD_Z);
                    break;

                case Tetromino.TEE:

                    GenerateSingleBlock(allBlocks, 0, 5, 1, 8, Tetromino.TEE);
                    GenerateSingleBlock(allBlocks, 1, 4, 0, 7, Tetromino.TEE);
                    GenerateSingleBlock(allBlocks, 1, 5, 1, 8, Tetromino.TEE);
                    GenerateSingleBlock(allBlocks, 1, 6, 2, 9, Tetromino.TEE);
                    break;

                default:
                    throw new Exception("Unknown tetromino");

            }

            _blocks = allBlocks.ToArray();

        }

        private void PlayMusic()
        {

            _musicPlayer = new WindowsMediaPlayer();
            _musicPlayer.URL = appFolder + "Music.mp3";
            _musicPlayer.PlayStateChange += _musicPlayer_PlayStateChange;
            _musicPlayer.controls.play();

        }

        private void _musicPlayer_PlayStateChange(int newState)
        {
            if (newState == (int)WMPLib.WMPPlayState.wmppsStopped)
            {
                Thread startMusicThread = new Thread(new ThreadStart(PlayMusic));
                startMusicThread.Start();
            }
        }
    }
}
