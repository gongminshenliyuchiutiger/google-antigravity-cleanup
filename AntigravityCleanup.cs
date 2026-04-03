using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;

public class AntigravityCleanupForm : Form
{
    [DllImport("user32.dll")] public static extern bool ReleaseCapture();
    [DllImport("user32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    
    private TableLayoutPanel mainTable;
    private Panel pnlTitleBar;
    private Label lblTitle;
    private Button btnClose;
    private CyberButton btnStart;
    private RichTextBox txtLog;
    private NeonProgressBar progressBar;
    private Label lblCopyright;
    private FlowLayoutPanel pnlOptions;
    
    private Timer pulseTimer;
    private float pulseAlpha = 0.5f;
    private bool pulseUp = true;
    
    private ModernCheckBox chkVideo, chkLogs, chkMedia, chkState, chkCache;

    public AntigravityCleanupForm() { 
        this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        this.DoubleBuffered = true;
        InitializeComponent(); 
    }

    private void InitializeComponent()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.Size = new Size(850, 680);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(10, 10, 15);
        this.Padding = new Padding(2);

        mainTable = new TableLayoutPanel();
        mainTable.Dock = DockStyle.Fill;
        mainTable.ColumnCount = 1;
        mainTable.RowCount = 3;
        mainTable.BackColor = Color.Transparent;
        mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));  
        mainTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F)); 
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  
        this.Controls.Add(mainTable);

        // --- Title Bar ---
        pnlTitleBar = new Panel();
        pnlTitleBar.Dock = DockStyle.Fill;
        pnlTitleBar.BackColor = Color.FromArgb(30, 30, 45);
        pnlTitleBar.Margin = new Padding(0);
        pnlTitleBar.MouseDown += (s, e) => { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); };
        mainTable.Controls.Add(pnlTitleBar, 0, 0);

        lblTitle = new Label();
        lblTitle.Text = "Google Antigravity Cleanup";
        lblTitle.Font = new Font("Segoe UI Semibold", 15);
        lblTitle.ForeColor = Color.Cyan;
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Dock = DockStyle.Left;
        lblTitle.Width = 450;
        lblTitle.Padding = new Padding(25, 0, 0, 0);
        lblTitle.MouseDown += (s, e) => { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); };
        pnlTitleBar.Controls.Add(lblTitle);

        btnClose = new Button();
        btnClose.Text = "\uE8BB";
        btnClose.Font = new Font("Segoe MDL2 Assets", 12);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Width = 65;
        btnClose.Dock = DockStyle.Right;
        btnClose.ForeColor = Color.White;
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.MouseEnter += (s, e) => btnClose.BackColor = Color.FromArgb(220, 40, 40);
        btnClose.MouseLeave += (s, e) => btnClose.BackColor = Color.Transparent;
        btnClose.Click += (s, e) => Application.Exit();
        pnlTitleBar.Controls.Add(btnClose);

        // --- Option Tiles ---
        pnlOptions = new FlowLayoutPanel();
        pnlOptions.Dock = DockStyle.Fill;
        pnlOptions.Padding = new Padding(25, 15, 25, 15);
        pnlOptions.BackColor = Color.FromArgb(15, 15, 25);
        pnlOptions.Margin = new Padding(0);
        mainTable.Controls.Add(pnlOptions, 0, 1);

        // [ICONS FIX] 分離圖示與文字，改用正確的碼點與字體渲染
        chkVideo = new ModernCheckBox("\uE116", "錄影影片", true); chkVideo.Description = "移除瀏覽器操作 WebP 紀錄";
        chkLogs  = new ModernCheckBox("\uE8A5", "系統日誌", true); chkLogs.Description = "清空執行過程除錯紀錄";
        chkMedia = new ModernCheckBox("\uEB9F", "暫存媒體", true); chkMedia.Description = "清除會話暫存圖像與資源";
        chkState = new ModernCheckBox("\uE945", "運作狀態", true); chkState.Description = "重置 Agent 內部邏輯狀態";
        chkCache = new ModernCheckBox("\uE964", "深層快取", false); chkCache.Description = "掃描 node_modules 與臨時緩存";

        pnlOptions.Controls.AddRange(new Control[] { chkVideo, chkLogs, chkMedia, chkState, chkCache });

        // --- Log Area ---
        Panel pnlBottom = new Panel();
        pnlBottom.Dock = DockStyle.Fill;
        pnlBottom.Padding = new Padding(25, 10, 25, 15);
        mainTable.Controls.Add(pnlBottom, 0, 2);

        txtLog = new RichTextBox();
        txtLog.Dock = DockStyle.Fill;
        txtLog.BackColor = Color.FromArgb(5, 5, 8);
        txtLog.ForeColor = Color.FromArgb(200, 200, 200);
        txtLog.Font = new Font("Consolas", 10);
        txtLog.BorderStyle = BorderStyle.None;
        txtLog.ReadOnly = true;
        
        Panel pnlLogContainer = new Panel();
        pnlLogContainer.Dock = DockStyle.Fill;
        pnlLogContainer.Padding = new Padding(5, 5, 5, 120);
        pnlLogContainer.BackColor = Color.Transparent;
        pnlLogContainer.Controls.Add(txtLog);
        pnlBottom.Controls.Add(pnlLogContainer);

        Panel pnlActions = new Panel();
        pnlActions.Height = 110;
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.BackColor = Color.Transparent;
        pnlBottom.Controls.Add(pnlActions);

        progressBar = new NeonProgressBar();
        progressBar.Height = 20;
        progressBar.Dock = DockStyle.Top;
        progressBar.Value = 0;
        pnlActions.Controls.Add(progressBar);

        btnStart = new CyberButton();
        btnStart.Text = "一鍵啟動清除";
        btnStart.Font = new Font("Segoe UI Semibold", 13);
        btnStart.Size = new Size(380, 50);
        btnStart.Location = new Point(210, 35);
        btnStart.Click += BtnStart_Click;
        pnlActions.Controls.Add(btnStart);

        lblCopyright = new Label();
        lblCopyright.Text = "Copyright © Liyuchiutiger Gongminshen";
        lblCopyright.Dock = DockStyle.Bottom;
        lblCopyright.Height = 20;
        lblCopyright.TextAlign = ContentAlignment.MiddleCenter;
        lblCopyright.ForeColor = Color.FromArgb(70, 70, 85);
        lblCopyright.Font = new Font("Segoe UI", 8);
        pnlActions.Controls.Add(lblCopyright);

        pulseTimer = new Timer();
        pulseTimer.Interval = 40;
        pulseTimer.Tick += (s, e) => {
            if (pulseUp) { pulseAlpha += 0.03f; if (pulseAlpha >= 0.9f) pulseUp = false; }
            else { pulseAlpha -= 0.03f; if (pulseAlpha <= 0.2f) pulseUp = true; }
            this.Invalidate(); 
        };
        pulseTimer.Start();

        Log(">>> ANTIGRAVITY ENGINE 系統核心準備就緒", Color.Cyan);
        Log(">>> 全速平行清理服務已就緒", Color.Gray);
    }

    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        int alpha = (int)(pulseAlpha * 255);
        using (Pen p = new Pen(Color.FromArgb(alpha, 0, 255, 200), 2)) {
            e.Graphics.DrawRectangle(p, 1, 1, Width - 3, Height - 3);
        }
    }

    private async void BtnStart_Click(object sender, EventArgs e)
    {
        btnStart.Enabled = false;
        txtLog.Clear();
        progressBar.Value = 0;
        Log("[INIT] 啟動平行掃描與清除協議...", Color.Yellow);

        long startSize = CalculateTotalCleanupSize();
        await Task.Run(new Action(PerformDeepCleanup));
        long endSize = CalculateTotalCleanupSize();

        long freed = startSize - endSize;
        if (freed < 0) freed = 0;

        Log("\n[SUCCESS] 清理工作已圓滿終結。", Color.SpringGreen);
        Log(string.Format("[ANALYSIS] 本次總共釋放了 {0} 的磁碟空間。", FormatSize(freed)), Color.Cyan);
        
        btnStart.Enabled = true;
        progressBar.Value = 100;
    }

    private void Log(string m, Color c) {
        if (txtLog.InvokeRequired) txtLog.Invoke(new Action(() => Log(m, c)));
        else { 
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.SelectionColor = c;
            txtLog.AppendText(m + Environment.NewLine); 
            txtLog.SelectionStart = txtLog.Text.Length; 
            txtLog.ScrollToCaret(); 
        }
    }

    private void PerformDeepCleanup() {
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string temp = Path.Combine(local, "Temp");
        string ant = Path.Combine(user, ".gemini", "antigravity");
        string brain = Path.Combine(ant, "brain");

        int steps = 4;
        if (chkCache.Checked) steps++;

        int currentStep = 0;

        if (chkVideo.Checked) {
            Log("[SEQUENCE 01] 正在粉碎瀏覽器殘餘錄影...", Color.White);
            ParallalDeleter(temp, new string[] { "playwright-artifacts-*", "scoped_dir*", "playwright-log-*" });
        }
        UpdateProgress(++currentStep, steps);

        if (chkLogs.Checked) {
            Log("[SEQUENCE 02] 正在清除所有通訊會話日誌...", Color.White);
            if (Directory.Exists(brain)) {
                foreach (string d in Directory.GetDirectories(brain)) {
                    string l = Path.Combine(d, ".system_generated", "logs");
                    if (Directory.Exists(l)) DeleteFilesInDir(l);
                }
            }
        }
        UpdateProgress(++currentStep, steps);

        if (chkMedia.Checked) {
            Log("[SEQUENCE 03] 正在排除會話相關多媒體暫存...", Color.White);
            if (Directory.Exists(brain)) {
                foreach (string d in Directory.GetDirectories(brain)) {
                    string m = Path.Combine(d, ".tempmediaStorage");
                    if (Directory.Exists(m)) try { Directory.Delete(m, true); } catch { }
                }
            }
        }
        UpdateProgress(++currentStep, steps);

        if (chkState.Checked) {
            Log("[SEQUENCE 04] 正在復位 AGENT 邏輯神經元狀態...", Color.White);
            string imp = Path.Combine(ant, "implicit");
            if (Directory.Exists(imp)) DeleteFilesInDir(imp);
            string agtmp = Path.Combine(ant, "tmp");
            if (Directory.Exists(agtmp)) DeleteFilesInDir(agtmp);
        }
        UpdateProgress(++currentStep, steps);

        if (chkCache.Checked) {
            Log("[SEQUENCE 05] 執行深層緩存掃描與排除...", Color.Orange);
            string npm = Path.Combine(user, "AppData", "Local", "npm-cache");
            if (Directory.Exists(npm)) try { Directory.Delete(npm, true); } catch { }
        }
        UpdateProgress(++currentStep, steps);
    }

    private void ParallalDeleter(string path, string[] patterns) {
        if (!Directory.Exists(path)) return;
        List<string> dirsToDelete = new List<string>();
        foreach (string p in patterns) {
            try { dirsToDelete.AddRange(Directory.GetDirectories(path, p)); } catch { }
        }
        Parallel.ForEach(dirsToDelete, d => {
            try { 
                Directory.Delete(d, true); 
                Invoke(new Action(() => Log("  ✔ 移除: " + Path.GetFileName(d), Color.Gray))); 
            } catch { }
        });
    }

    private void DeleteFilesInDir(string path) {
        try {
            string[] files = Directory.GetFiles(path);
            Parallel.ForEach(files, f => { try { File.Delete(f); } catch { } });
            Invoke(new Action(() => Log("  ✔ 已清空: " + Path.GetFileName(path), Color.Gray)));
        } catch { }
    }

    private long CalculateTotalCleanupSize() {
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        long total = 0;
        
        string temp = Path.Combine(local, "Temp");
        string ant = Path.Combine(user, ".gemini", "antigravity");
        string brain = Path.Combine(ant, "brain");

        if (chkVideo.Checked) total += GetDirSize(temp, "playwright-artifacts-*") + GetDirSize(temp, "scoped_dir*") + GetDirSize(temp, "playwright-log-*");
        if (chkLogs.Checked && Directory.Exists(brain)) {
            foreach (string d in Directory.GetDirectories(brain)) {
                string l = Path.Combine(d, ".system_generated", "logs");
                if (Directory.Exists(l)) total += GetDirSize(l, "*");
            }
        }
        if (chkMedia.Checked && Directory.Exists(brain)) {
            foreach (string d in Directory.GetDirectories(brain)) {
                string m = Path.Combine(d, ".tempmediaStorage");
                if (Directory.Exists(m)) total += GetDirSize(m, "*");
            }
        }
        if (chkState.Checked) {
            total += GetDirSize(Path.Combine(ant, "implicit"), "*");
            total += GetDirSize(Path.Combine(ant, "tmp"), "*");
        }
        return total;
    }

    private long GetDirSize(string path, string pattern) {
        if (!Directory.Exists(path)) return 0;
        long size = 0;
        try {
            if (pattern == "*") {
                foreach (string f in Directory.GetFiles(path, "*", SearchOption.AllDirectories)) size += new FileInfo(f).Length;
            } else {
                string parent = Path.GetDirectoryName(path);
                if (Directory.Exists(parent)) {
                    foreach (string d in Directory.GetDirectories(parent, pattern)) {
                        foreach (string f in Directory.GetFiles(d, "*", SearchOption.AllDirectories)) size += new FileInfo(f).Length;
                    }
                }
            }
        } catch { }
        return size;
    }

    private string FormatSize(long bytes) {
        string[] Suffix = { "B", "KB", "MB", "GB", "TB" };
        int i; 
        double dblSByte = bytes;
        for (i = 0; i < Suffix.Length && bytes >= 1024; i++, bytes /= 1024) dblSByte = bytes / 1024.0;
        return string.Format("{0:0.##} {1}", dblSByte, Suffix[i]);
    }

    private void UpdateProgress(int cur, int total) {
        Invoke(new Action(() => progressBar.Value = (int)((float)cur / total * 100)));
    }

    [STAThread] static void Main() { 
        Application.EnableVisualStyles(); 
        Application.SetCompatibleTextRenderingDefault(false); 
        Application.Run(new AntigravityCleanupForm()); 
    }
}

public class CyberButton : Button {
    public CyberButton() {
        FlatStyle = FlatStyle.Flat; BackColor = Color.FromArgb(0, 100, 220); ForeColor = Color.White;
        Cursor = Cursors.Hand; FlatAppearance.BorderSize = 0;
        this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
    protected override void OnPaint(PaintEventArgs e) {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (LinearGradientBrush g = new LinearGradientBrush(ClientRectangle, Color.FromArgb(0, 120, 255), Color.FromArgb(0, 60, 150), 45f))
            e.Graphics.FillRectangle(g, ClientRectangle);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

public class ModernCheckBox : Control {
    private bool _checked = true;
    public bool Checked { get { return _checked; } set { _checked = value; Invalidate(); } }
    
    private string _desc;
    public string Description { get { return _desc; } set { _desc = value; Invalidate(); } }
    
    private string _title;
    private string _icon;
    public ModernCheckBox(string icon, string title, bool start) {
        _icon = icon; _title = title; _checked = start; Size = new Size(150, 95); Cursor = Cursors.Hand;
        this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
    protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }
    protected override void OnPaint(PaintEventArgs e) {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Color bg = _checked ? Color.FromArgb(30, 0, 180, 255) : Color.FromArgb(25, 25, 35);
        using (SolidBrush b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, ClientRectangle);
        using (Pen p = new Pen(_checked ? Color.Cyan : Color.FromArgb(60,60,70), 1)) e.Graphics.DrawRectangle(p, 0, 0, Width-1, Height-1);
        
        // --- [CORRECTION] 分離字體渲染 ---
        using (SolidBrush b = new SolidBrush(_checked ? Color.Cyan : Color.White)) {
            // 圖示 (Segoe MDL2 Assets)
            e.Graphics.DrawString(_icon, new Font("Segoe MDL2 Assets", 10), b, 10, 12);
            // 標題 (Segoe UI)
            e.Graphics.DrawString(_title, new Font("Segoe UI", 9, FontStyle.Bold), b, 32, 14);
        }
        
        using (SolidBrush b = new SolidBrush(Color.FromArgb(150, 150, 160))) e.Graphics.DrawString(Description, new Font("Segoe UI", 8), b, new RectangleF(10, 38, Width-20, 50));
        
        if (_checked) using (Pen p = new Pen(Color.Lime, 2)) { e.Graphics.DrawLine(p, Width-25, 15, Width-20, 20); e.Graphics.DrawLine(p, Width-20, 20, Width-12, 10); }
    }
}

public class NeonProgressBar : Control {
    private int _v = 0; 
    public int Value { get { return _v; } set { _v = value; Invalidate(); } }
    
    protected override void OnPaint(PaintEventArgs e) {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (SolidBrush b = new SolidBrush(Color.FromArgb(20, 20, 30))) e.Graphics.FillRectangle(b, ClientRectangle);
        if (_v > 0) {
            Rectangle r = new Rectangle(0, 0, (int)(Width * (_v / 100.0)), Height);
            using (LinearGradientBrush g = new LinearGradientBrush(ClientRectangle, Color.Cyan, Color.DeepSkyBlue, 0f))
                e.Graphics.FillRectangle(g, r);
            using (Pen p = new Pen(Color.FromArgb(100, 255, 255, 255), 1)) {
                for (int i=1; i<10; i++) { float x = (float)(Width / 10.0 * i); e.Graphics.DrawLine(p, x, 0, x, Height); }
            }
        }
    }
}
