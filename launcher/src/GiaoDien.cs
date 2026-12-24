// Giao dien launcher Xom Tro Viet Hoa: luoi the game + trang chi tiet. Tu ve bang GDI+ (WinForms, C# 5).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// ---------------------------------------------------------------- mau, ve
public static class Mau
{
    // bang mau lay tu logo: troi dem navy, den vang am, bien go nau, den long do, cay xanh
    public static readonly Color Nen = Color.FromArgb(14, 20, 39), NenPhu = Color.FromArgb(20, 32, 58), The = Color.FromArgb(27, 40, 70),
        TheSang = Color.FromArgb(38, 54, 90), Vien = Color.FromArgb(56, 70, 106), Vang = Color.FromArgb(231, 177, 92), VangSang = Color.FromArgb(246, 202, 122),
        Chu = Color.FromArgb(242, 234, 216), ChuMo = Color.FromArgb(152, 162, 190), Xanh = Color.FromArgb(126, 204, 120), Do = Color.FromArgb(222, 98, 72),
        Cam = Color.FromArgb(240, 150, 62), XanhDuong = Color.FromArgb(132, 178, 240),
        Go = Color.FromArgb(141, 86, 57), GoToi = Color.FromArgb(109, 60, 46), GoDam = Color.FromArgb(61, 27, 31), ChuGo = Color.FromArgb(250, 226, 170);

    // sao pixel tren troi dem (vi tri co dinh theo seed, khong nhay khi ve lai)
    public static void VeSao(Graphics g, Rectangle r, int seed, float matDo, float tl)
    {
        var rd = new Random(seed); int n = (int)(r.Width * r.Height / (tl * tl) * matDo / 10000f);
        var sm = g.SmoothingMode; g.SmoothingMode = SmoothingMode.None;
        for (int i = 0; i < n; i++)
        {
            float x = r.X + (float)rd.NextDouble() * r.Width, y = r.Y + (float)rd.NextDouble() * r.Height;
            int loai = rd.Next(100), a = 50 + rd.Next(130);
            float p = (float)Math.Max(1, Math.Round(tl));
            if (loai < 8)
            {
                // sao chu thap mau vang nhu trong logo
                using (var b = new SolidBrush(Color.FromArgb(Math.Min(255, a + 70), 246, 214, 140)))
                { g.FillRectangle(b, x, y - p, p, p * 3); g.FillRectangle(b, x - p, y, p * 3, p); }
            }
            else using (var b = new SolidBrush(Color.FromArgb(a, 230, 232, 245))) g.FillRectangle(b, x, y, loai < 30 ? p * 2 : p, loai < 30 ? p * 2 : p);
        }
        g.SmoothingMode = sm;
    }

    // tam bien go (nhu bien ten trong logo)
    public static void VeBienGo(Graphics g, RectangleF r, float tl)
    {
        using (var p = Bo(r, 4 * tl)) using (var b = new LinearGradientBrush(r, Go, GoToi, 90f)) using (var pn = new Pen(GoDam, 2 * tl)) { g.FillPath(b, p); g.DrawPath(pn, p); }
        using (var pn = new Pen(Color.FromArgb(70, 255, 220, 170), 1)) g.DrawLine(pn, r.X + 4 * tl, r.Y + 3 * tl, r.Right - 4 * tl, r.Y + 3 * tl);
        // van go
        using (var pn = new Pen(Color.FromArgb(40, 30, 10, 0), 1)) { g.DrawLine(pn, r.X + 6 * tl, r.Y + r.Height * 0.55f, r.Right - 6 * tl, r.Y + r.Height * 0.55f); }
        // dinh oc 2 goc
        using (var b = new SolidBrush(Color.FromArgb(200, 60, 30, 20))) { g.FillEllipse(b, r.X + 5 * tl, r.Y + r.Height / 2 - 2 * tl, 4 * tl, 4 * tl); g.FillEllipse(b, r.Right - 9 * tl, r.Y + r.Height / 2 - 2 * tl, 4 * tl, 4 * tl); }
    }

    public static GraphicsPath Bo(RectangleF r, float k)
    {
        var p = new GraphicsPath(); float d = Math.Min(k * 2, Math.Min(r.Width, r.Height));
        if (d <= 0) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure();
        return p;
    }

    public static void ChatLuong(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
    }

    // ve anh phu kin o (cat bot phan thua)
    public static void PhuKin(Graphics g, Image im, RectangleF o, float caoTai = 0.5f)
    {
        float tl = Math.Max(o.Width / im.Width, o.Height / im.Height);
        float w = o.Width / tl, h = o.Height / tl;
        g.DrawImage(im, o, new RectangleF((im.Width - w) / 2, (im.Height - h) * caoTai, w, h), GraphicsUnit.Pixel);
    }

    public static void Chu1Dong(Graphics g, string s, Font f, Color c, RectangleF o, StringAlignment ngang = StringAlignment.Near)
    {
        using (var b = new SolidBrush(c)) using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, Alignment = ngang, LineAlignment = StringAlignment.Center })
            g.DrawString(s, f, b, o, sf);
    }

    public static Font F(float co, FontStyle k = FontStyle.Regular)
    {
        var ds = k == FontStyle.Bold ? new[] { "Segoe UI Variable Display Semib", "Segoe UI Semibold" } : new[] { "Segoe UI Variable Text" };
        foreach (var ten in ds)
        {
            try { var f = new Font(ten, co, k == FontStyle.Bold ? FontStyle.Regular : k); if (f.Name == ten) return f; f.Dispose(); } catch { }
        }
        return new Font("Segoe UI", co, k);
    }
}

// ---------------------------------------------------------------- nut bo goc
public class NutBo : Control
{
    public int Kieu; // 0 = phu (toi), 1 = chinh (vang), 2 = vien do (go)
    bool tren, nhan;
    public NutBo(string t, int kieu)
    {
        Text = t; Kieu = kieu; Cursor = Cursors.Hand; Font = Mau.F(10f, FontStyle.Bold);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    protected override void OnMouseEnter(EventArgs e) { tren = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { tren = nhan = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { nhan = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { nhan = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { e.Handled = true; OnClick(EventArgs.Empty); } base.OnKeyDown(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; Mau.ChatLuong(g);
        Color nen, chu, vien;
        if (!Enabled) { nen = Color.FromArgb(30, 35, 50); chu = Color.FromArgb(92, 98, 116); vien = nen; }
        else if (Kieu == 1) { nen = nhan ? Color.FromArgb(214, 158, 72) : tren ? Mau.VangSang : Mau.Vang; chu = Mau.GoDam; vien = tren ? Color.FromArgb(255, 226, 160) : Color.FromArgb(196, 140, 66); }
        else if (Kieu == 2) { nen = tren ? Color.FromArgb(74, 32, 30) : Color.FromArgb(48, 28, 34); chu = Color.FromArgb(244, 130, 104); vien = Color.FromArgb(150, 64, 50); }
        else { nen = nhan ? Mau.The : tren ? Mau.TheSang : Mau.The; chu = Mau.Chu; vien = tren ? Color.FromArgb(190, Mau.Vang) : Mau.Vien; }
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var p = Mau.Bo(r, Height * 0.22f)) using (var b = new SolidBrush(nen)) using (var pn = new Pen(vien)) { g.FillPath(b, p); g.DrawPath(pn, p); }
        if (Focused && ShowFocusCues) using (var p = Mau.Bo(RectangleF.Inflate(r, -3, -3), Height * 0.16f)) using (var pn = new Pen(chu)) g.DrawPath(pn, p);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

// ---------------------------------------------------------------- o nhap bo goc
// o chu co dong goi y tu ve (dong goi y cua Windows qua mo tren nen toi)
public class OChu : TextBox
{
    public string Goi = "";
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if ((m.Msg != 0x0F && m.Msg != 0x317 && m.Msg != 0x318) || Goi.Length == 0 || TextLength > 0) return;   // xet loai tin truoc: TextLength cung gui tin vao day
        if (m.Msg == 0x0F) using (var g = Graphics.FromHwnd(Handle)) Ve(g);
        else if ((m.Msg == 0x317 || m.Msg == 0x318) && m.WParam != IntPtr.Zero) using (var g = Graphics.FromHdc(m.WParam)) Ve(g);
    }
    void Ve(Graphics g) { TextRenderer.DrawText(g, Goi, Font, ClientRectangle, Mau.ChuMo, BackColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding); }
    protected override void OnTextChanged(EventArgs e) { if (Goi.Length > 0) Invalidate(); base.OnTextChanged(e); }
}
public class OBo : Panel
{
    public readonly OChu O;
    public OBo(bool nhieuDong, float tl = 1f)
    {
        DoubleBuffered = true; BackColor = Mau.Nen; Padding = new Padding((int)(12 * tl), (int)(8 * tl), (int)(8 * tl), (int)(6 * tl));
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        O = new OChu { BorderStyle = BorderStyle.None, BackColor = Mau.The, ForeColor = Mau.Chu, Font = Mau.F(10.5f), Multiline = nhieuDong, Dock = nhieuDong ? DockStyle.Fill : DockStyle.None };
        if (nhieuDong) { O.ScrollBars = ScrollBars.Vertical; O.ReadOnly = true; O.Font = new Font("Consolas", 9.5f); }
        Controls.Add(O);
        O.GotFocus += delegate { Invalidate(); }; O.LostFocus += delegate { Invalidate(); };
    }
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (O != null && !O.Multiline) { O.Width = Width - Padding.Left - Padding.Right; O.Location = new Point(Padding.Left, (Height - O.Height) / 2); }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; Mau.ChatLuong(g);
        using (var b = new SolidBrush(Parent != null ? Parent.BackColor : Mau.Nen)) g.FillRectangle(b, ClientRectangle);
        using (var p = Mau.Bo(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 9)) using (var b = new SolidBrush(Mau.The)) using (var pn = new Pen(O.Focused && !O.ReadOnly ? Mau.Vang : Mau.Vien))
        { g.FillPath(b, p); g.DrawPath(pn, p); }
    }
    protected override void OnClick(EventArgs e) { O.Focus(); base.OnClick(e); }
}

// ---------------------------------------------------------------- chon bo loc dang vien thuoc
// nut so doc: mot danh sach chon mot (sap xep + loc gop chung). Ma = gia tri, Chu = chu hien
public class MucSo { public string Ma, Chu; public bool Vach; public MucSo(string ma, string chu, bool vach) { Ma = ma; Chu = chu; Vach = vach; } }
public class HopSo : Control
{
    public List<MucSo> Muc = new List<MucSo>(); public string Chon = ""; public event Action Doi;
    readonly float tl; bool tren; ToolStripDropDown bang; DateTime dongLuc = DateTime.MinValue;
    public HopSo(float tiLe)
    {
        tl = tiLe; Font = Mau.F(10f, FontStyle.Bold); Cursor = Cursors.Hand; TabStop = true; AccessibleRole = AccessibleRole.ComboBox; AccessibleName = "Sắp xếp và lọc game";
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    int D(float x) { return (int)(x * tl); }
    int ViTri { get { return Math.Max(0, Muc.FindIndex(m => m.Ma == Chon)); } }
    public int RongCan { get { return Muc.Max(m => TextRenderer.MeasureText(m.Chu, Font).Width) + D(62); } }
    bool DangMo { get { return bang != null && bang.Visible; } }
    public void Dat(string ma) { if (ma == Chon) return; Chon = ma; base.Text = Text; Invalidate(); if (Doi != null) Doi(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; Mau.ChatLuong(g);
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var p = Mau.Bo(r, D(8))) using (var b = new SolidBrush(tren || DangMo ? Mau.TheSang : Mau.The)) using (var pn = new Pen(tren || DangMo || Focused ? Mau.Vang : Mau.Vien)) { g.FillPath(b, p); g.DrawPath(pn, p); }
        if (Muc.Count > 0) TextRenderer.DrawText(g, Muc[ViTri].Chu, Font, new Rectangle(D(14), 0, Width - D(44), Height), Mau.Chu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        float x = Width - D(20), y = Height / 2f, c = 4.5f * tl, h = DangMo ? -c / 2 : c / 2;
        using (var pn = new Pen(Mau.Vang, 2f * tl) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(pn, new[] { new PointF(x - c, y - h), new PointF(x, y + h), new PointF(x + c, y - h) });
    }
    protected override void OnMouseEnter(EventArgs e) { tren = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { tren = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    public override string Text { get { return Muc != null && Muc.Count > 0 ? Muc[ViTri].Chu : ""; } set { } }   // cho trinh doc man hinh
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e); if (e.Button != MouseButtons.Left) return;
        Focus();
        // bam lai vao nut luc bang dang mo: Windows da tu dong bang, dung mo lai
        if ((DateTime.Now - dongLuc).TotalMilliseconds > 200) Mo();
    }
    protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Up && ViTri > 0) { Dat(Muc[ViTri - 1].Ma); e.Handled = true; }
        else if (e.KeyCode == Keys.Down && ViTri < Muc.Count - 1) { Dat(Muc[ViTri + 1].Ma); e.Handled = true; }
        else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { Mo(); e.Handled = true; }
        base.OnKeyDown(e);
    }
    public Control TaoBang() { return new BangSo(this, tl) { Size = new Size(Width, Muc.Count * D(38) + D(12)) }; }
    void Mo()
    {
        var ds = TaoBang();
        bang = new ToolStripDropDown { Padding = Padding.Empty, Margin = Padding.Empty, BackColor = Mau.NenPhu, DropShadowEnabled = true, AutoSize = false, Size = ds.Size };
        bang.Items.Add(new ToolStripControlHost(ds) { Padding = Padding.Empty, Margin = Padding.Empty, AutoSize = false, Size = ds.Size });
        var cua = bang; bang.Closed += delegate { dongLuc = DateTime.Now; Invalidate(); BeginInvoke(new Action(delegate { cua.Dispose(); })); };
        bang.Show(this, new Point(0, Height + D(4))); Invalidate();
    }
    class BangSo : Control
    {
        readonly HopSo cha; readonly float tl; int tren = -1;
        public BangSo(HopSo c, float t) { cha = c; tl = t; Font = Mau.F(10f, FontStyle.Bold); Cursor = Cursors.Hand; BackColor = Mau.NenPhu; SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true); }
        int D(float x) { return (int)(x * tl); }
        int Tai(int y) { int i = (y - D(6)) / D(38); return y >= D(6) && i < cha.Muc.Count ? i : -1; }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; Mau.ChatLuong(g); g.Clear(Mau.NenPhu);
            using (var pn = new Pen(Color.FromArgb(150, Mau.Vang))) g.DrawRectangle(pn, 0, 0, Width - 1, Height - 1);
            for (int i = 0; i < cha.Muc.Count; i++)
            {
                var r = new Rectangle(D(6), D(6) + i * D(38), Width - D(12), D(38)); bool c = i == cha.ViTri;
                if (i == tren) using (var p = Mau.Bo(RectangleF.Inflate(r, 0, -D(2)), D(6))) using (var b = new SolidBrush(Mau.TheSang)) g.FillPath(b, p);
                if (cha.Muc[i].Vach) using (var pn = new Pen(Mau.Vien)) g.DrawLine(pn, r.Left + D(4), r.Top, r.Right - D(4), r.Top);
                TextRenderer.DrawText(g, cha.Muc[i].Chu, Font, new Rectangle(D(14), r.Top, r.Width - D(34), r.Height), c ? Mau.Vang : Mau.Chu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                if (c) using (var pn = new Pen(Mau.Vang, 2f * tl) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                { float x = Width - D(20), y = r.Top + r.Height / 2f; g.DrawLines(pn, new[] { new PointF(x - 5 * tl, y), new PointF(x - 1.5f * tl, y + 3.5f * tl), new PointF(x + 5 * tl, y - 4 * tl) }); }
            }
        }
        protected override void OnMouseMove(MouseEventArgs e) { int t = Tai(e.Y); if (t != tren) { tren = t; Invalidate(); } }
        protected override void OnMouseLeave(EventArgs e) { tren = -1; Invalidate(); }
        protected override void OnMouseClick(MouseEventArgs e) { int t = Tai(e.Y); if (t < 0) return; cha.bang.Close(); cha.Dat(cha.Muc[t].Ma); }
    }
}

// ---------------------------------------------------------------- thanh tien do
public class ThanhTienDo : Control
{
    int gt; bool vo; float pha; readonly System.Windows.Forms.Timer dh = new System.Windows.Forms.Timer { Interval = 30 };
    public ThanhTienDo() { DoubleBuffered = true; dh.Tick += delegate { pha = (pha + 0.02f) % 1.4f; Invalidate(); }; }
    public int GiaTri { get { return gt; } set { gt = Math.Max(0, Math.Min(100, value)); vo = false; dh.Stop(); Invalidate(); } }
    public void ChayVo() { vo = true; dh.Start(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; Mau.ChatLuong(g); g.Clear(Parent.BackColor);
        var r = new RectangleF(0, 0, Width - 1, Height - 1);
        using (var p = Mau.Bo(r, Height / 2f)) using (var b = new SolidBrush(Mau.The)) g.FillPath(b, p);
        RectangleF f = vo ? new RectangleF((pha - 0.4f) * Width, 0, Width * 0.4f, Height - 1) : new RectangleF(0, 0, (Width - 1) * gt / 100f, Height - 1);
        f.Intersect(r);
        if (f.Width > 1) using (var p = Mau.Bo(f, Height / 2f)) using (var b = new LinearGradientBrush(r, Mau.Cam, Mau.VangSang, 0f)) g.FillPath(b, p);
    }
    protected override void Dispose(bool d) { if (d) dh.Dispose(); base.Dispose(d); }
}

// ---------------------------------------------------------------- bang thong bao cung mau launcher (thay MessageBox)
public class HopThoai : Form
{
    public const int Tin = 0, Xong = 1, Canh = 2, Hoi = 3;
    public static Func<string, string, string[], int> Thu;   // bai thu tra loi ho, khong mo bang
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int s);
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string ten, string id);
    int kq = -1; readonly int loai; readonly float tl;
    int D(float x) { return (int)(x * tl); }

    // Tra ve so thu tu nut da bam, dong bang hoac bam Esc la -1. Nut dau la nut chinh; macDinh = nut nhan phim Enter.
    public static int Mo(IWin32Window chu, int loai, string to, string nho, string[] nut, int macDinh = 0)
    {
        if (Thu != null) return Thu(to, nho, nut);
        using (var f = new HopThoai(loai, to, nho, nut, macDinh)) { if (chu == null) f.StartPosition = FormStartPosition.CenterScreen; f.ShowDialog(chu); return f.kq; }
    }
    public HopThoai(int loai, string to, string nho, string[] nut, int macDinh)
    {
        this.loai = loai; Text = "Xóm Trọ Việt Hóa"; Font = Mau.F(10.5f); BackColor = Mau.NenPhu; ForeColor = Mau.Chu; AutoScaleMode = AutoScaleMode.None; DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false; ShowInTaskbar = false; ShowIcon = false; StartPosition = FormStartPosition.CenterParent;
        using (var g = CreateGraphics()) tl = g.DpiX / 96f;
        int trai = D(88), phai = D(28), rong = D(500), tongNut = 0; var ds = new List<NutBo>();
        for (int i = 0; i < nut.Length; i++)
        {
            int so = i; var b = new NutBo(nut[i], i == 0 ? 1 : 0) { TabIndex = i, AccessibleName = nut[i], AccessibleRole = AccessibleRole.PushButton };
            b.Size = new Size(Math.Max(D(104), TextRenderer.MeasureText(nut[i], b.Font).Width + D(36)), D(40)); b.Click += delegate { kq = so; Close(); };
            tongNut += b.Width + (i > 0 ? D(10) : 0); ds.Add(b);
        }
        rong = Math.Max(rong, tongNut + D(56)); int rc = rong - trai - phai, y = D(26);
        var fTo = Mau.F(14f, FontStyle.Bold); var kieu = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;
        int cao = TextRenderer.MeasureText(to, fTo, new Size(rc, 2000), kieu).Height + D(2);
        Controls.Add(new Label { Text = to, Font = fTo, ForeColor = Color.White, UseMnemonic = false, BackColor = Color.Transparent, Bounds = new Rectangle(trai, y, rc, cao) }); y += cao + D(8);
        if (nho.Length > 0)
        {
            nho = nho.Replace("\r", ""); int ch = TextRenderer.MeasureText(nho, Font, new Size(rc - D(6), 9000), kieu | TextFormatFlags.TextBoxControl).Height + D(4), toiDa = Math.Min(D(360), Screen.FromPoint(Cursor.Position).WorkingArea.Height - y - D(180));
            var o = new Panel { Bounds = new Rectangle(trai, y, rc + (ch > toiDa ? SystemInformation.VerticalScrollBarWidth - D(4) : 0), Math.Min(ch, toiDa)), AutoScroll = ch > toiDa, BackColor = Color.Transparent };
            o.Controls.Add(new Label { Text = nho, ForeColor = Color.FromArgb(206, 212, 228), UseMnemonic = false, BackColor = Color.Transparent, Bounds = new Rectangle(0, 0, rc - (ch > toiDa ? D(8) : 0), ch) }); Controls.Add(o); y += o.Height;
            if (ch > toiDa) o.HandleCreated += delegate { try { SetWindowTheme(o.Handle, "DarkMode_Explorer", null); } catch { } };   // thanh cuon mau toi
        }
        y = Math.Max(y, D(76)) + D(22); int x = rong - phai - tongNut;
        foreach (var b in ds) { b.Location = new Point(x, y); x += b.Width + D(10); Controls.Add(b); }
        ClientSize = new Size(rong, y + D(40) + D(22)); ActiveControl = ds[Math.Max(0, Math.Min(macDinh, ds.Count - 1))];
    }
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try { int v = 1; DwmSetWindowAttribute(Handle, 20, ref v, 4); int c = ColorTranslator.ToWin32(Mau.NenPhu); DwmSetWindowAttribute(Handle, 35, ref c, 4); int vien = ColorTranslator.ToWin32(Mau.GoToi); DwmSetWindowAttribute(Handle, 34, ref vien, 4); } catch { }
    }
    protected override bool ProcessDialogKey(Keys k) { if (k == Keys.Escape) { Close(); return true; } return base.ProcessDialogKey(k); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; Mau.ChatLuong(g); Mau.VeSao(g, ClientRectangle, 13, 1.4f, tl);
        Color m = loai == Xong ? Mau.Xanh : loai == Canh ? Mau.Cam : loai == Hoi ? Mau.Vang : Mau.XanhDuong; var o = new RectangleF(D(26), D(26), D(42), D(42));
        using (var b = new SolidBrush(Color.FromArgb(46, m))) using (var pn = new Pen(m, 2 * tl)) { g.FillEllipse(b, o); g.DrawEllipse(pn, o); }
        if (loai == Xong) using (var pn = new Pen(m, 3.4f * tl) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(pn, new[] { new PointF(o.X + 12 * tl, o.Y + 22 * tl), new PointF(o.X + 18.5f * tl, o.Y + 28.5f * tl), new PointF(o.X + 30.5f * tl, o.Y + 14.5f * tl) });
        else using (var f = Mau.F(17f, FontStyle.Bold)) Mau.Chu1Dong(g, loai == Canh ? "!" : loai == Hoi ? "?" : "i", f, m, o, StringAlignment.Center);
        using (var b = new SolidBrush(Mau.GoToi)) g.FillRectangle(b, 0, 0, ClientSize.Width, D(2));
    }
}

// ---------------------------------------------------------------- toc do tai: lay trung binh 5 giay gan nhat cho so khoi nhay
public class DoToc
{
    readonly Queue<KeyValuePair<long, long>> moc = new Queue<KeyValuePair<long, long>>(); readonly Stopwatch dh = Stopwatch.StartNew();
    public string Chu(long da, long tong) { return Chu(da, tong, dh.ElapsedMilliseconds); }
    public string Chu(long da, long tong, long ms)
    {
        if (moc.Count > 0 && da < moc.Peek().Value) moc.Clear();   // tai lai tu dau
        moc.Enqueue(new KeyValuePair<long, long>(ms, da)); while (moc.Count > 2 && ms - moc.Peek().Key > 5000) moc.Dequeue();
        string x = Kho.MB(da), z = Kho.MB(tong); if (x.Substring(x.Length - 2) == z.Substring(z.Length - 2)) x = x.Substring(0, x.Length - 3);   // "3.6 / 6.0 MB"
        string s = tong > 0 ? x + " / " + z : Kho.MB(da); long t = ms - moc.Peek().Key; if (t < 1000) return s;
        double toc = (da - moc.Peek().Value) * 1000.0 / t; s += "  •  " + Kho.MB((long)toc) + "/s";
        if (t < 3000 || toc < 1024 || tong <= da) return s;        // chua du so lieu thi khong doan thoi gian
        double con = (tong - da) / toc; return s + "  •  " + (con < 60 ? "còn dưới 1 phút" : "còn " + Math.Ceiling(con / 60) + " phút");
    }
}

// ---------------------------------------------------------------- tien do tren nut o thanh taskbar cua Windows
public static class ThanhTac
{
    [ComImport, Guid("ea1afb91-9e28-4b86-90e9-9e9f8a5eefaf"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ITaskbarList3
    {
        void HrInit(); void AddTab(IntPtr h); void DeleteTab(IntPtr h); void ActivateTab(IntPtr h); void SetActiveAlt(IntPtr h);
        void MarkFullscreenWindow(IntPtr h, [MarshalAs(UnmanagedType.Bool)] bool b); void SetProgressValue(IntPtr h, ulong da, ulong tong); void SetProgressState(IntPtr h, int kieu);
    }
    [ComImport, Guid("56FDF344-FD6D-11d0-958A-006097C9A090"), ClassInterface(ClassInterfaceType.None)] class TaskbarList { }
    static ITaskbarList3 t; static bool hong; public static string Cuoi = "";   // Cuoi: de bai thu doc lai
    static void Lam(Action<ITaskbarList3> v) { if (hong) return; try { if (t == null) { t = (ITaskbarList3)new TaskbarList(); t.HrInit(); } v(t); } catch { hong = true; Cuoi = "hong"; } }
    public static void Dat(Form f, long da, long tong) { Cuoi = "tai"; Lam(x => { x.SetProgressState(f.Handle, 2); x.SetProgressValue(f.Handle, (ulong)Math.Max(0, da), (ulong)Math.Max(1, tong)); }); }
    public static void ChayVo(Form f) { Cuoi = "cho"; Lam(x => x.SetProgressState(f.Handle, 1)); }
    public static void Tat(Form f) { if (Cuoi.Length == 0) return; Cuoi = ""; Lam(x => x.SetProgressState(f.Handle, 0)); }
}

// ---------------------------------------------------------------- luoi the game
public class LuoiGame : Control
{
    public List<GameInfo> Muc = new List<GameInfo>(), NoiBat = new List<GameInfo>();   // NoiBat: game o dai lon dau trang, rong thi khong co dai
    public HashSet<string> Moi = new HashSet<string>();                                 // id game co nhan "MOI"
    public Func<string, string> TrangThai = id => "khong_thay";
    public Func<string, Image> AnhDoc = id => null, AnhNgang = id => null, AnhNen = id => null;
    public event Action<GameInfo> Mo; public event Action BamTrong;
    public string TrongTo = "", TrongNho = "", TrongNut = "";                            // chu khi khong co game nao de hien
    int cuon, dich, tren = -1, cot = 1, w, h, gap, pad, tong, caoNB, nhom; bool keo;   // nhom: so game dau danh sach thuoc nhom "co tren may", 0 = khong chia
    int keoY, keoCuon0;
    readonly float tl;
    readonly Font fTen = Mau.F(10.5f, FontStyle.Bold), fPhu = Mau.F(8.8f), fNhan = Mau.F(8.3f, FontStyle.Bold), fNut = Mau.F(10.5f, FontStyle.Bold), fTo = Mau.F(15f, FontStyle.Bold), fVua = Mau.F(10.5f), fNhom = Mau.F(13f, FontStyle.Bold);

    // chuyen dong: mot dong ho chung, chi chay khi co gi dang dong
    readonly System.Windows.Forms.Timer nhip = new System.Windows.Forms.Timer { Interval = 15 }, doiNB = new System.Windows.Forms.Timer { Interval = 7000 };
    readonly Stopwatch dongHo = Stopwatch.StartNew(); long truoc; double cuonThuc;
    readonly Dictionary<string, float> re = new Dictionary<string, float>();             // id -> muc phong to khi re chuot (0..1)
    int nb, nbCu = -1; float pha = 1f; int nbTren = -1;                                  // nbTren: -1 khong, 0 than dai, 1+i cham thu i
    public static bool CoChuyenDong { get { return SystemInformation.UIEffectsEnabled && !SystemInformation.TerminalServerSession; } }

    // anh da thu nho san, khoi phai thu nho lai moi lan ve (cuon moi muot)
    class BoDem { public Image Goc; public Bitmap Anh; }
    readonly Dictionary<string, BoDem> dem = new Dictionary<string, BoDem>();

    public LuoiGame(float tl)
    {
        this.tl = tl;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        BackColor = Mau.Nen;
        // giu san bo dem ve bang ca man hinh, mac dinh .NET cap phat lai moi lan ve voi cua so lon
        var mh = SystemInformation.VirtualScreen.Size; BufferedGraphicsManager.Current.MaximumBuffer = new Size(mh.Width + 1, mh.Height + 1);
        nhip.Tick += delegate { Nhip(); };
        doiNB.Tick += delegate { var f = FindForm(); if (CoChuyenDong && Visible && NoiBat.Count > 1 && nbTren < 0 && cuon < caoNB && f != null && Form.ActiveForm == f) ChuyenNB((nb + 1) % NoiBat.Count); };
        doiNB.Start();
    }
    protected override void Dispose(bool d) { if (d) { nhip.Dispose(); doiNB.Dispose(); XoaDem(); } base.Dispose(d); }
    void XoaDem() { cuaA = cuaB = null; foreach (var x in dem.Values) x.Anh.Dispose(); dem.Clear(); }
    int D(float x) { return (int)(x * tl); }

    string tenDau = "", tenSau = "";
    // soNhom game dau danh sach thuoc nhom tenDau, con lai thuoc nhom tenSau; nhom rong thi khong hien ten
    public void DatMuc(List<GameInfo> m, int soNhom = 0, string dau = "", string sau = "")
    {
        if (soNhom == 0 && sau.Length > 0) { soNhom = m.Count; dau = sau; }
        if (dau != tenDau || sau != tenSau) { tenDau = dau; tenSau = sau; Invalidate(); }
        bool nhuCu = soNhom == nhom && m.Count == Muc.Count && !m.Where((g, i) => g.id != Muc[i].id).Any();
        Muc = m; nhom = soNhom; if (!nhuCu) { cuon = dich = 0; cuonThuc = 0; tren = -1; re.Clear(); }   // danh sach khong doi thi giu cho dang cuon
        BoCuc(); Invalidate();
    }
    public void DatNoiBat(List<GameInfo> m)
    {
        if (m.Count == NoiBat.Count && !m.Where((g, i) => g.id != NoiBat[i].id).Any()) { NoiBat = m; return; }
        NoiBat = m; nb = 0; nbCu = -1; pha = 1f; nbTren = -1; BoCuc(); Invalidate();
    }
    void BoCuc()
    {
        pad = D(22); gap = D(18);
        int W = Width - pad * 2 - D(8), minW = D(180);
        int cu = w; cot = Math.Max(1, (W + gap) / (minW + gap)); w = Math.Max(D(120), (W - gap * (cot - 1)) / cot);
        h = (int)(w * 1.5f) + D(54);
        caoNB = NoiBat.Count > 0 && Muc.Count > 0 ? Math.Max(D(210), Math.Min(D(400), (int)(W * 0.2f))) : 0;
        if (cu != w) XoaDem();
        tong = Muc.Count == 0 ? 0 : O(Muc.Count - 1).Bottom + cuon + pad;
        Kep();
    }
    int Max { get { return Math.Max(0, tong - Height); } }
    void Kep() { dich = Math.Max(0, Math.Min(dich, Max)); cuon = Math.Max(0, Math.Min(cuon, Max)); cuonThuc = Math.Max(0, Math.Min(cuonThuc, Max)); }
    protected override void OnResize(EventArgs e) { BoCuc(); base.OnResize(e); }
    Rectangle ODai { get { return new Rectangle(pad, pad - cuon, Width - pad * 2 - D(8), caoNB); } }
    int CaoTen { get { return D(40); } }
    int YNhom(int n) { return pad + (caoNB > 0 ? caoNB + D(24) : 0) + (n == 0 ? 0 : CaoTen + (nhom + cot - 1) / cot * (h + gap) + D(6)) - cuon; }   // dong ten cua nhom 0 / nhom 1
    Rectangle O(int i)
    {
        int n = nhom > 0 && i >= nhom ? 1 : 0, j = i - n * nhom;
        return new Rectangle(pad + j % cot * (w + gap), YNhom(n) + (nhom > 0 ? CaoTen : 0) + j / cot * (h + gap), w, h);
    }
    Rectangle ThanhCuon()
    {
        if (tong <= Height) return Rectangle.Empty;
        int th = Math.Max(D(40), (int)((long)Height * Height / tong)), y = (int)((long)(Height - th) * cuon / (tong - Height));
        return new Rectangle(Width - D(8), y, D(5), th);
    }

    // ---- chuyen dong
    void Chay() { if (!nhip.Enabled) { truoc = dongHo.ElapsedMilliseconds; nhip.Start(); } }
    void Nhip()
    {
        long nay = dongHo.ElapsedMilliseconds; float dt = Math.Min(60, nay - truoc); truoc = nay; bool con = false, ve = false;
        if (cuon != dich)
        {
            cuonThuc += (dich - cuonThuc) * (1 - Math.Exp(-dt / 70.0));
            if (Math.Abs(dich - cuonThuc) < 0.8) cuonThuc = dich;
            cuon = (int)Math.Round(cuonThuc); con |= cuon != dich; ve = true;
        }
        string id = tren >= 0 && tren < Muc.Count ? Muc[tren].id : null;
        if (id != null && !re.ContainsKey(id)) re[id] = 0;
        foreach (var k in re.Keys.ToList())
        {
            float d = k == id ? 1 : 0, v = re[k]; if (v == d) { if (d == 0) re.Remove(k); continue; }
            v = d > v ? Math.Min(1, v + dt / 140f) : Math.Max(0, v - dt / 140f); re[k] = v; con = true; VeLaiThe(k);
        }
        if (pha < 1) { pha = Math.Min(1, pha + dt / 450f); con |= pha < 1; VeLaiDai(); }
        if (ve) Invalidate(); if (!con) nhip.Stop(); Update();   // ve ngay, khong doi het hang cho
    }
    // chi ve lai dung cho dang doi, khong ve lai ca trang
    void VeLaiThe(string id) { int i = Muc.FindIndex(x => x.id == id); if (i >= 0) { var r = O(i); r.Inflate(D(3), D(3)); Invalidate(r); } }
    void VeLaiDai() { if (caoNB > 0) { var r = ODai; r.Inflate(D(3), D(3)); Invalidate(r); } }
    void CuonToi(int y)
    {
        dich = y; Kep(); if (cuon == dich) return;
        if (CoChuyenDong) { cuonThuc = nhip.Enabled ? cuonThuc : cuon; Chay(); } else { cuon = dich; cuonThuc = dich; Invalidate(); }
    }
    void ChuyenNB(int i)
    {
        if (i == nb) return; nbCu = nb; nb = i; pha = CoChuyenDong ? 0 : 1; doiNB.Stop(); doiNB.Start(); if (pha < 1) Chay(); VeLaiDai();
    }

    public static void NhanTT(string t, out string nhan, out Color mau)
    {
        switch (t)
        {
            case "da_cai": nhan = "Đã cài"; mau = Mau.Xanh; break;
            case "co_ban_moi": nhan = "Có bản mới"; mau = Mau.Cam; break;
            case "game_moi": nhan = "Game đã cập nhật"; mau = Mau.Cam; break;
            case "bi_ghi_de": nhan = "Cần cài lại"; mau = Mau.Cam; break;
            case "chua": nhan = "Có trên máy"; mau = Mau.XanhDuong; break;
            case "mo_coi": nhan = "Còn Việt hóa sót"; mau = Mau.Do; break;
            default: nhan = ""; mau = Mau.ChuMo; break;
        }
    }
    // "1.0.7" -> "v1.0.7"; "Early Access v1.2" giu nguyen; khong co phien ban thi dung so build
    public static string ChuPhienBan(GameInfo g)
    {
        string s = System.Text.RegularExpressions.Regex.Replace(g.phien_ban_game.Trim(), @"\s*\([^)]*\)$", "");   // bo ghi chu "(Offline)" cho gon
        if (s.Length > 0) return char.IsDigit(s[0]) ? "v" + s : s;
        return g.build_steam.Length > 0 ? "build " + g.build_steam : "";
    }

    // ---- ve
    protected override void OnPaint(PaintEventArgs e)
    {
        try { Ve(e.Graphics, e.ClipRectangle); } catch { }
    }
    Bitmap Dem(string khoa, Image goc, Size co, Action<Graphics> ve)
    {
        BoDem x;
        if (dem.TryGetValue(khoa, out x)) { if (x.Goc == goc && x.Anh.Size == co) return x.Anh; if (x.Anh == cuaA) cuaA = null; if (x.Anh == cuaB) cuaB = null; x.Anh.Dispose(); dem.Remove(khoa); }
        var b = new Bitmap(co.Width, co.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(b)) { Mau.ChatLuong(g); ve(g); }
        dem[khoa] = new BoDem { Goc = goc, Anh = b }; return b;
    }
    // co ve bang anh mac dinh lay mau lech nua diem anh nen bi nhoe: tat noi suy va bu lai do lech
    static void NetDiem(Graphics g, TextureBrush b) { g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half; }
    // dan anh da ve san len man hinh, dung 1:1 nen khong can noi suy (nhanh hon nhieu)
    public static void Dan(Graphics g, Bitmap b, Point goc, Rectangle vung, bool dac)
    {
        var r = Rectangle.Intersect(new Rectangle(goc, b.Size), vung); if (r.IsEmpty) return;
        var im = g.InterpolationMode; var po = g.PixelOffsetMode; var cm = g.CompositingMode;
        g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half; if (dac) g.CompositingMode = CompositingMode.SourceCopy;
        g.DrawImage(b, r, r.X - goc.X, r.Y - goc.Y, r.Width, r.Height, GraphicsUnit.Pixel);
        g.InterpolationMode = im; g.PixelOffsetMode = po; g.CompositingMode = cm;
    }
    // tron hai anh cung co theo ti le k (0..256), tu tinh tung diem anh vi ColorMatrix cua GDI+ qua cham
    Bitmap tron; int[] diemA, diemB, diemC; Bitmap cuaA, cuaB;
    static void DocDiem(Bitmap b, ref int[] d)
    {
        if (d == null || d.Length != b.Width * b.Height) d = new int[b.Width * b.Height];
        var l = b.LockBits(new Rectangle(Point.Empty, b.Size), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        Marshal.Copy(l.Scan0, d, 0, d.Length); b.UnlockBits(l);
    }
    Bitmap Tron(Bitmap a, Bitmap b, int k)
    {
        if (cuaA != a) { DocDiem(a, ref diemA); cuaA = a; } if (cuaB != b) { DocDiem(b, ref diemB); cuaB = b; }
        if (tron == null || tron.Size != a.Size) { if (tron != null) tron.Dispose(); tron = new Bitmap(a.Width, a.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb); diemC = new int[diemA.Length]; }
        uint kb = (uint)k, ka = 256 - kb; int[] da = diemA, db = diemB, dc = diemC;
        for (int i = 0; i < dc.Length; i++)
        {
            uint x = unchecked((uint)da[i]), y = unchecked((uint)db[i]);
            dc[i] = unchecked((int)((((x & 0xFF00FF) * ka + (y & 0xFF00FF) * kb) >> 8 & 0xFF00FF) | (((x >> 8) & 0xFF00FF) * ka + ((y >> 8) & 0xFF00FF) * kb & 0xFF00FF00)));
        }
        var l = tron.LockBits(new Rectangle(Point.Empty, tron.Size), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        Marshal.Copy(dc, 0, l.Scan0, dc.Length); tron.UnlockBits(l); return tron;
    }
    void Ve(Graphics g, Rectangle vung)
    {
        Mau.ChatLuong(g); g.Clear(BackColor);
        if (Width < 1 || Height < 1) return;
        Dan(g, Dem("sao", null, ClientSize, x => { x.Clear(BackColor); Mau.VeSao(x, ClientRectangle, 7, 2.2f, tl); }), Point.Empty, vung, true);
        if (Muc.Count == 0) { VeTrong(g); return; }
        if (caoNB > 0 && ODai.IntersectsWith(vung)) VeDai(g);
        if (nhom > 0) { VeTenNhom(g, vung, 0, tenDau, nhom); if (Muc.Count > nhom) VeTenNhom(g, vung, 1, tenSau, Muc.Count - nhom); }
        for (int i = 0; i < Muc.Count; i++) { var o = O(i); if (o.IntersectsWith(vung)) VeThe(g, Muc[i], o); }
        var tc = ThanhCuon();
        if (!tc.IsEmpty) using (var p = Mau.Bo(tc, tc.Width / 2f)) using (var b = new SolidBrush(keo ? Mau.Vang : Color.FromArgb(70, 80, 110))) g.FillPath(b, p);
    }
    void VeTenNhom(Graphics g, Rectangle vung, int n, string chu, int so)
    {
        var o = new Rectangle(pad, YNhom(n), Width - pad * 2, CaoTen - D(10)); if (!o.IntersectsWith(vung)) return;
        float r = g.MeasureString(chu, fNhom).Width; Mau.Chu1Dong(g, chu, fNhom, Mau.VangSang, new RectangleF(o.X, o.Y, o.Width, o.Height));
        Mau.Chu1Dong(g, so + " game", fVua, Mau.ChuMo, new RectangleF(o.X + r + D(6), o.Y + D(1), o.Width - r - D(6), o.Height));
    }
    void VeThe(Graphics g, GameInfo gi, Rectangle o)
    {
        int anhH = (int)(w * 1.5f); var va = new Rectangle(o.X, o.Y, w, anhH);
        float m; re.TryGetValue(gi.id, out m); m = m * m * (3 - 2 * m);
        Image doc = AnhDoc(gi.id), ngang = doc == null ? AnhNgang(gi.id) : null;
        Action<Graphics, float> hinh = (x, phong) =>
        {
            var r = new RectangleF(0, 0, w, anhH);
            using (var p = Mau.Bo(r, D(10)))
            {
                // cat goc tron bang co ve (muot canh), khong dung SetClip
                using (var lop = new Bitmap(w, anhH, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
                {
                    using (var y = Graphics.FromImage(lop))
                    {
                        Mau.ChatLuong(y); if (phong > 1) y.InterpolationMode = InterpolationMode.Bilinear;
                        y.Clear(Mau.The); var rp = RectangleF.Inflate(r, w * (phong - 1) / 2, anhH * (phong - 1) / 2);
                        if (doc != null) Mau.PhuKin(y, doc, rp);
                        else if (ngang != null)
                        {
                            Mau.PhuKin(y, ngang, rp);
                            using (var b = new SolidBrush(Color.FromArgb(200, 13, 16, 26))) y.FillRectangle(b, r);
                            float nh = rp.Width * ngang.Height / ngang.Width; y.DrawImage(ngang, new RectangleF(rp.X, (anhH - nh) / 2 - D(14), rp.Width, nh));
                        }
                        else Mau.Chu1Dong(y, gi.ten, fTen, Mau.ChuMo, r, StringAlignment.Center);
                        var day = new RectangleF(0, anhH * 0.68f, w, anhH * 0.32f + 1);
                        using (var b = new LinearGradientBrush(day, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(150, 8, 10, 18), 90f) { WrapMode = WrapMode.TileFlipXY }) y.FillRectangle(b, day);
                    }
                    using (var b = new TextureBrush(lop)) { if (phong <= 1) NetDiem(x, b); x.FillPath(b, p); }
                }
            }
        };
        if (m <= 0) Dan(g, Dem("the_" + gi.id, doc ?? ngang, va.Size, x => hinh(x, 1)), va.Location, va, false);
        else
        {
            // dang re chuot: ve lai voi anh phong nhe, them vien vang
            var tt = g.Save(); g.TranslateTransform(va.X, va.Y); hinh(g, 1 + 0.06f * m); g.Restore(tt);
            using (var p = Mau.Bo(va, D(10))) using (var pn = new Pen(Color.FromArgb((int)(255 * m), Mau.Vang), 2 * tl)) g.DrawPath(pn, p);
        }
        string nhan; Color mau; NhanTT(TrangThai(gi.id), out nhan, out mau); float nhanPhai = va.X;
        if (nhan.Length > 0)
        {
            var sz = g.MeasureString(nhan, fNhan);
            var rb = new RectangleF(va.X + D(9), va.Y + D(9), sz.Width + D(22), D(22)); nhanPhai = rb.Right;
            using (var p = Mau.Bo(rb, rb.Height / 2)) using (var b = new SolidBrush(Color.FromArgb(215, 12, 15, 24))) g.FillPath(b, p);
            using (var b = new SolidBrush(mau)) g.FillEllipse(b, rb.X + D(8), rb.Y + rb.Height / 2 - D(3), D(6), D(6));
            Mau.Chu1Dong(g, nhan, fNhan, mau, new RectangleF(rb.X + D(17), rb.Y, rb.Width - D(17), rb.Height));
        }
        if (Moi.Contains(gi.id))
        {
            float rong = g.MeasureString("MỚI", fNhan).Width + D(12), x = va.Right - D(9) - rong;
            var rm = new RectangleF(x, va.Y + D(9) + (x < nhanPhai + D(4) ? D(27) : 0), rong, D(22));   // chat cho thi xuong duoi nhan trang thai
            using (var p = Mau.Bo(rm, D(5))) using (var b = new SolidBrush(Mau.Vang)) g.FillPath(b, p);
            Mau.Chu1Dong(g, "MỚI", fNhan, Mau.GoDam, rm, StringAlignment.Center);
        }
        // phien ban game o goc phai duoi anh: chu trang, nen den bo goc nhe
        string nbn = ChuPhienBan(gi);
        if (nbn.Length > 0)
        {
            float rong = Math.Min(g.MeasureString(nbn, fNhan).Width + D(12), va.Width - D(16));
            var rp = new RectangleF(va.Right - D(8) - rong, va.Bottom - D(8) - D(23), rong, D(23));
            using (var p = Mau.Bo(rp, D(5))) using (var b = new SolidBrush(Color.FromArgb(217, 0, 0, 0))) g.FillPath(b, p);
            Mau.Chu1Dong(g, nbn, fNhan, Color.White, rp, StringAlignment.Center);
        }
        Mau.Chu1Dong(g, gi.ten, fTen, m > 0.5f ? Mau.VangSang : Mau.Chu, new RectangleF(o.X + 2, va.Bottom + D(6), o.Width - 4, D(24)));
        Mau.Chu1Dong(g, gi.the_loai, fPhu, Mau.ChuMo, new RectangleF(o.X + 2, va.Bottom + D(29), o.Width - 4, D(20)));
    }

    // dai lon dau trang: game vua Viet hoa
    Bitmap AnhDai(int i, Size co)
    {
        var gi = NoiBat[i]; Image nen = AnhNen(gi.id) ?? AnhNgang(gi.id);
        return Dem("dai_" + gi.id + "_" + gi.ngay, nen, co, gTron =>
        {
            using (var lop = new Bitmap(co.Width, co.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            {
                using (var g = Graphics.FromImage(lop)) { Mau.ChatLuong(g); VeAnhDai(g, gi, nen, co); }
                using (var p = Mau.Bo(new RectangleF(0, 0, co.Width, co.Height), D(12))) using (var b = new TextureBrush(lop)) { NetDiem(gTron, b); gTron.FillPath(b, p); }
            }
        });
    }
    void VeAnhDai(Graphics g, GameInfo gi, Image nen, Size co)
    {
            var r = new RectangleF(0, 0, co.Width, co.Height); g.Clear(Mau.NenPhu);
            if (nen != null) Mau.PhuKin(g, nen, r, 0.22f);   // man rong phai cat nhieu: giu phan tren, noi thuong co mat nhan vat
            var trai = new RectangleF(0, 0, co.Width * 0.75f, co.Height);
            using (var b = new LinearGradientBrush(trai, Color.FromArgb(248, 10, 15, 32), Color.FromArgb(0, 10, 15, 32), 0f) { WrapMode = WrapMode.TileFlipXY }) g.FillRectangle(b, trai);
            var day = new RectangleF(0, co.Height * 0.6f, co.Width, co.Height * 0.4f + 1);
            using (var b = new LinearGradientBrush(day, Color.FromArgb(0, 10, 15, 32), Color.FromArgb(130, 10, 15, 32), 90f) { WrapMode = WrapMode.TileFlipXY }) g.FillRectangle(b, day);
            var b0 = BoCucDai(co);
            g.TextRenderingHint = TextRenderingHint.AntiAlias;   // chu tren anh: ClearType de vien mau, GridFit lam gian chu
            string nhan = "MỚI VIỆT HÓA" + (gi.ngay.Length > 0 ? "  •  " + gi.ngay : "");
            var rn = new RectangleF(b0.X, b0.YNhan, g.MeasureString(nhan, fDaiNhan).Width + 18 * tl * b0.K, b0.CaoNhan);
            using (var p = Mau.Bo(rn, 5 * tl * b0.K)) using (var b = new SolidBrush(Mau.Vang)) g.FillPath(b, p);
            Mau.Chu1Dong(g, nhan, fDaiNhan, Mau.GoDam, rn, StringAlignment.Center);
            Mau.Chu1Dong(g, gi.ten, fDaiTen, Color.White, new RectangleF(b0.X - 3 * tl * b0.K, b0.YTen, b0.Rong, b0.CaoTen));
            using (var b = new SolidBrush(Color.FromArgb(240, 242, 248))) using (var sf = new StringFormat(StringFormatFlags.LineLimit) { Trimming = StringTrimming.EllipsisWord })
                g.DrawString(gi.gioi_thieu.Replace("\r", "").Split('\n')[0], fDaiChu, b, new RectangleF(b0.X, b0.YChu, b0.Rong, b0.CaoChu), sf);
    }
    // bo cuc chu trong dai: phong theo chieu cao dai (dai cang to chu cang to)
    class CucDai { public float K, X, Rong, YNhan, CaoNhan, YTen, CaoTen, YChu, CaoChu; public RectangleF Nut; }
    Font fDaiNhan, fDaiTen, fDaiChu, fDaiNut; float kDai = -1;
    CucDai BoCucDai(Size co)
    {
        float k = Math.Max(1f, Math.Min(1.2f, co.Height / (250f * tl))), m = tl * k;
        if (k != kDai)
        {
            foreach (var f in new[] { fDaiNhan, fDaiTen, fDaiChu, fDaiNut }) if (f != null) f.Dispose();
            fDaiNhan = Mau.F(9f * k, FontStyle.Bold); fDaiTen = Mau.F(25f * k, FontStyle.Bold); fDaiChu = Mau.F(11.5f * k); fDaiNut = Mau.F(11f * k, FontStyle.Bold); kDai = k;
        }
        var c = new CucDai { K = k, X = 30 * m, Rong = Math.Min(660 * m, co.Width * 0.64f), CaoNhan = 25 * m, CaoTen = fDaiTen.GetHeight(96f * tl) * 1.12f, CaoChu = fDaiChu.GetHeight(96f * tl) * 2.15f };
        float cao = c.CaoNhan + 4 * m + c.CaoTen + 2 * m + c.CaoChu + 10 * m + 40 * m;
        c.YNhan = Math.Max(12 * tl, (co.Height - cao) / 2); c.YTen = c.YNhan + c.CaoNhan + 4 * m; c.YChu = c.YTen + c.CaoTen + 2 * m;
        c.Nut = new RectangleF(c.X, c.YChu + c.CaoChu + 10 * m, 136 * m, 40 * m); return c;
    }
    RectangleF NutDai(Rectangle o) { var r = BoCucDai(o.Size).Nut; r.Offset(o.X, o.Y); return r; }
    RectangleF Cham(Rectangle o, int i) { float b = D(18); return new RectangleF(o.Right - D(24) - (NoiBat.Count - i) * b, o.Bottom - D(32), b, D(20)); }
    void VeDai(Graphics g)
    {
        var o = ODai; if (o.Width < 10) return; var a = AnhDai(nb, o.Size);
        using (var p = Mau.Bo(o, D(12)))
        {
            float m = pha * pha * (3 - 2 * pha);
            Dan(g, pha < 1 && nbCu >= 0 && nbCu < NoiBat.Count ? Tron(AnhDai(nbCu, o.Size), a, (int)(256 * m)) : a, o.Location, o, false);
            using (var pn = new Pen(nbTren == 0 ? Mau.Vang : Mau.Vien, nbTren == 0 ? 2 * tl : 1)) g.DrawPath(pn, p);
        }
        var n = NutDai(o);
        using (var p = Mau.Bo(n, D(9))) using (var b = new SolidBrush(nbTren == 0 ? Mau.VangSang : Mau.Vang)) g.FillPath(b, p);
        Mau.Chu1Dong(g, "Xem ngay", fDaiNut, Mau.GoDam, n, StringAlignment.Center);
        if (NoiBat.Count > 1) for (int i = 0; i < NoiBat.Count; i++)
        {
            var c = Cham(o, i); float k = i == nb ? D(10) : D(7);
            using (var b = new SolidBrush(i == nb ? Mau.Vang : Color.FromArgb(nbTren == i + 1 ? 255 : 150, 235, 238, 248))) g.FillEllipse(b, c.X + (c.Width - k) / 2, c.Y + (c.Height - k) / 2, k, k);
        }
    }

    // khong co game nao: noi ro ly do va dua nut di tiep
    RectangleF NutTrong() { float r = TextRenderer.MeasureText(TrongNut, fNut).Width + D(40); return new RectangleF((Width - r) / 2, OTrongY + D(92), r, D(42)); }
    float OTrongY { get { return Math.Max(D(24), Height * 0.28f); } }
    bool trenTrong;
    void VeTrong(Graphics g)
    {
        float y = OTrongY;
        Mau.Chu1Dong(g, TrongTo, fTo, Mau.Chu, new RectangleF(D(16), y, Width - D(32), D(36)), StringAlignment.Center);
        using (var b = new SolidBrush(Mau.ChuMo)) using (var sf = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisWord })
            g.DrawString(TrongNho, fVua, b, new RectangleF(Math.Max(D(16), (Width - D(620)) / 2f), y + D(40), Math.Min(D(620), Width - D(32)), D(46)), sf);
        if (TrongNut.Length == 0) return; var n = NutTrong();
        using (var p = Mau.Bo(n, D(9))) using (var b = new SolidBrush(trenTrong ? Mau.VangSang : Mau.Vang)) g.FillPath(b, p);
        Mau.Chu1Dong(g, TrongNut, fNut, Mau.GoDam, n, StringAlignment.Center);
    }

    // ---- chuot
    int Tai(Point p)
    {
        for (int i = 0; i < Muc.Count; i++) if (O(i).Contains(p)) return i;   // ca the chi mo trang chi tiet
        return -1;
    }
    int TaiDai(Point p)
    {
        var o = ODai; if (caoNB == 0 || !o.Contains(p)) return -1;
        if (NoiBat.Count > 1) for (int i = 0; i < NoiBat.Count; i++) if (Cham(o, i).Contains(p)) return i + 1;
        return 0;
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (keo) { int th = ThanhCuon().Height; cuon = keoCuon0 + (int)((long)(e.Y - keoY) * (tong - Height) / Math.Max(1, Height - th)); dich = cuon; Kep(); cuonThuc = dich = cuon; Invalidate(); return; }
        if (Muc.Count == 0) { bool tr = TrongNut.Length > 0 && NutTrong().Contains(e.Location); if (tr != trenTrong) { trenTrong = tr; Cursor = tr ? Cursors.Hand : Cursors.Default; Invalidate(); } return; }
        int d = TaiDai(e.Location), t = d >= 0 ? -1 : Tai(e.Location);
        if (t != tren || d != nbTren) { tren = t; nbTren = d; Cursor = t >= 0 || d >= 0 ? Cursors.Hand : Cursors.Default; VeLaiDai(); ReDoi(); }
    }
    void ReDoi()
    {
        if (CoChuyenDong) Chay(); else { re.Clear(); if (tren >= 0) re[Muc[tren].id] = 1; Invalidate(); }
    }
    protected override void OnMouseLeave(EventArgs e) { tren = nbTren = -1; if (trenTrong) { trenTrong = false; Invalidate(); } VeLaiDai(); ReDoi(); base.OnMouseLeave(e); }
    protected override void OnMouseEnter(EventArgs e) { Focus(); base.OnMouseEnter(e); }
    int nhanO = -1, nhanDai = -1; bool nhanTrong;   // cho duoc nhan chuot xuong: chi mo khi nha chuot dung cho do (tranh bam dup thanh tieu de lot vao)
    protected override void OnMouseDown(MouseEventArgs e)
    {
        var tc = ThanhCuon(); tc.Inflate(D(6), 0);
        if (!tc.IsEmpty && tc.Contains(e.Location)) { nhip.Stop(); dich = cuon; keo = true; keoY = e.Y; keoCuon0 = cuon; Capture = true; Invalidate(); }
        else if (e.Button == MouseButtons.Left) { nhanDai = TaiDai(e.Location); nhanO = nhanDai >= 0 ? -1 : Tai(e.Location); nhanTrong = Muc.Count == 0 && TrongNut.Length > 0 && NutTrong().Contains(e.Location); }
        base.OnMouseDown(e);
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (keo) { keo = false; Capture = false; Invalidate(); return; }
        int d = TaiDai(e.Location), t = d >= 0 ? -1 : Tai(e.Location), o = nhanO, od = nhanDai; bool tr = nhanTrong; nhanO = nhanDai = -1; nhanTrong = false;
        if (e.Button == MouseButtons.Left)
        {
            if (tr && Muc.Count == 0 && NutTrong().Contains(e.Location)) { if (BamTrong != null) BamTrong(); }
            else if (d > 0 && d == od) ChuyenNB(d - 1);
            else if (d == 0 && od == 0) { if (Mo != null) Mo(NoiBat[nb]); }
            else if (t >= 0 && t == o) { if (Mo != null) Mo(Muc[t]); }
        }
        base.OnMouseUp(e);
    }
    protected override void OnMouseWheel(MouseEventArgs e) { CuonToi(dich - e.Delta * D(130) / 120); base.OnMouseWheel(e); }
    protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        int b = e.KeyCode == Keys.Down ? D(130) : e.KeyCode == Keys.Up ? -D(130) : e.KeyCode == Keys.PageDown ? Height * 9 / 10 : e.KeyCode == Keys.PageUp ? -Height * 9 / 10 : e.KeyCode == Keys.Home ? -tong : e.KeyCode == Keys.End ? tong : 0;
        if (b != 0) { CuonToi(dich + b); e.Handled = true; }
        base.OnKeyDown(e);
    }
}

// ---------------------------------------------------------------- cot thong tin game (trang chi tiet, ben trai, tu cuon)
public class CotThongTin : Control
{
    public GameInfo G; public Func<string, string, Image> LayAnh = (k, u) => null;
    public string Nhan = ""; public Color MauNhan = Mau.ChuMo;
    public event Action<int> XemAnh; public event Action<string> MoLink;
    int chon, cuon, tong; bool keo; int keoY, keoCuon0;
    readonly float tl;
    readonly List<KeyValuePair<RectangleF, int>> oAnh = new List<KeyValuePair<RectangleF, int>>();
    readonly List<KeyValuePair<RectangleF, string>> oLink = new List<KeyValuePair<RectangleF, string>>();
    RectangleF oChinh;
    readonly Font fTo = Mau.F(26f, FontStyle.Bold), fMuc = Mau.F(13f, FontStyle.Bold), fChu = Mau.F(10.5f), fNho = Mau.F(9.5f), fNhan = Mau.F(9f, FontStyle.Bold), fDam = Mau.F(10f, FontStyle.Bold);

    public CotThongTin(float tl)
    {
        this.tl = tl; BackColor = Mau.Nen; nhip.Tick += delegate { Nhip(); };
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
    }
    float D(float x) { return x * tl; }
    // trang duoc ve san ra anh "trang"; Moi() = noi dung doi, phai ve lai
    Bitmap trang; bool cu = true; int dich; double thuc; long truoc; readonly Stopwatch dongHo = Stopwatch.StartNew(); readonly System.Windows.Forms.Timer nhip = new System.Windows.Forms.Timer { Interval = 15 };
    public void Moi() { cu = true; Invalidate(); }
    public void CuonXuong() { cuon = dich = Math.Max(0, tong - Height); Refresh(); }
    public void DatGame(GameInfo g) { G = g; chon = 0; cuon = dich = 0; nhip.Stop(); Moi(); }
    public void DoiGame(GameInfo g) { G = g; if (chon >= g.anh_chup.Count) chon = 0; Moi(); }   // cung game, thong tin moi: giu cho dang cuon
    protected override void OnResize(EventArgs e) { cu = true; base.OnResize(e); }
    protected override void Dispose(bool d) { if (d) { nhip.Dispose(); if (trang != null) trang.Dispose(); } base.Dispose(d); }
    void Nhip()
    {
        long nay = dongHo.ElapsedMilliseconds; double dt = Math.Min(60, nay - truoc); truoc = nay;
        thuc += (dich - thuc) * (1 - Math.Exp(-dt / 70)); if (Math.Abs(dich - thuc) < 0.8) thuc = dich;
        cuon = (int)Math.Round(thuc); if (cuon == dich) nhip.Stop(); Invalidate(); Update();
    }
    void CuonToi(int y)
    {
        dich = Math.Max(0, Math.Min(y, Math.Max(0, tong - Height))); if (dich == cuon) return;
        if (!LuoiGame.CoChuyenDong) { cuon = dich; Invalidate(); return; }
        if (!nhip.Enabled) { thuc = cuon; truoc = dongHo.ElapsedMilliseconds; nhip.Start(); }
    }
    public void ChonAnh(int i) { if (G != null && i >= 0 && i < G.anh_chup.Count) { chon = i; Moi(); } }
    void Kep() { dich = Math.Max(0, Math.Min(dich, Math.Max(0, tong - Height))); cuon = Math.Max(0, Math.Min(cuon, Math.Max(0, tong - Height))); }

    Image Chup(int i, bool lon)
    {
        if (lon && i < G.anh_chup_lon.Count) { var im = LayAnh("L_" + G.id + "_" + i, G.anh_chup_lon[i]); if (im != null) return im; }
        return i < G.anh_chup.Count ? LayAnh("s_" + G.id + "_" + i, G.anh_chup[i]) : null;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        try { VeRa(e.Graphics, e.ClipRectangle); } catch { }
    }
    void VeRa(Graphics g, Rectangle vung)
    {
        if (Width < 1 || Height < 1) return;
        if (cu || trang == null)
        {
            // lan dau do chieu cao, roi ve vao anh vua khit
            int cao = Math.Max(Height, tong > 0 ? tong : Height * 3);
            for (int lan = 0; lan < 3; lan++)
            {
                if (trang == null || trang.Width != Width || trang.Height != cao) { if (trang != null) trang.Dispose(); trang = null; trang = new Bitmap(Width, cao, System.Drawing.Imaging.PixelFormat.Format32bppPArgb); }
                using (var x = Graphics.FromImage(trang)) Ve(x);
                int can = Math.Max(Height, tong); if (can == cao) break; cao = can;
            }
            cu = false; Kep();
        }
        LuoiGame.Dan(g, trang, new Point(0, -cuon), vung, true);
        if (tong > Height)
        {
            int thh = Math.Max((int)D(40), (int)((long)Height * Height / tong)), ty2 = (int)((long)(Height - thh) * cuon / Math.Max(1, tong - Height)); Mau.ChatLuong(g);
            using (var p = Mau.Bo(new RectangleF(Width - D(7), ty2, D(5), thh), D(2.5f))) using (var b = new SolidBrush(keo ? Mau.Vang : Color.FromArgb(70, 80, 110))) g.FillPath(b, p);
        }
    }
    void Ve(Graphics g)
    {
        Mau.ChatLuong(g); g.Clear(BackColor); Mau.VeSao(g, new Rectangle(0, 0, trang.Width, trang.Height), 11, 1.6f, tl);
        oAnh.Clear(); oLink.Clear();
        if (G == null) return;
        float W = Width - D(16), y = 0;

        // --- banner: anh nen lon + bia doc + ten
        float bh = D(300); var rb = new RectangleF(0, y, W, bh);
        using (var p = Mau.Bo(rb, D(14)))
        {
            var clip = g.Clip; g.SetClip(p, CombineMode.Intersect);
            using (var b = new SolidBrush(Mau.NenPhu)) g.FillRectangle(b, rb);
            var nen = LayAnh("nen_" + G.id, G.anh_nen) ?? LayAnh("ngang_" + G.id, G.anh);
            if (nen != null) Mau.PhuKin(g, nen, rb);
            using (var b = new LinearGradientBrush(rb, Color.FromArgb(240, 13, 16, 26), Color.FromArgb(60, 13, 16, 26), 0f)) g.FillRectangle(b, rb);
            var day = new RectangleF(rb.X, rb.Y + bh * 0.45f, rb.Width, bh * 0.55f + 1);
            using (var b = new LinearGradientBrush(day, Color.FromArgb(0, 13, 16, 26), Color.FromArgb(230, 13, 16, 26), 90f)) g.FillRectangle(b, day);
            g.Clip = clip;
            using (var pn = new Pen(Mau.Vien)) g.DrawPath(pn, p);
        }
        float pad = D(24), ch = bh - pad * 2, cw = ch / 1.5f, x = pad;
        var doc = LayAnh("doc_" + G.id, G.anh_doc);
        if (doc != null)
        {
            var o = new RectangleF(pad, y + pad, cw, ch);
            using (var sh = Mau.Bo(new RectangleF(o.X + D(4), o.Y + D(6), o.Width, o.Height), D(10))) using (var b = new SolidBrush(Color.FromArgb(130, 0, 0, 0))) g.FillPath(b, sh);
            using (var p = Mau.Bo(o, D(10))) { var clip = g.Clip; g.SetClip(p, CombineMode.Intersect); Mau.PhuKin(g, doc, o); g.Clip = clip; using (var pn = new Pen(Color.FromArgb(70, 255, 255, 255))) g.DrawPath(pn, p); }
            x = pad + cw + D(26);
        }
        float ty = y + bh - pad - D(118);
        if (Nhan.Length > 0)
        {
            var sz = g.MeasureString(Nhan, fNhan); var r = new RectangleF(x, ty - D(34), sz.Width + D(26), D(26));
            using (var p = Mau.Bo(r, r.Height / 2)) using (var b = new SolidBrush(Color.FromArgb(220, 12, 15, 24))) using (var pn = new Pen(Color.FromArgb(110, MauNhan))) { g.FillPath(b, p); g.DrawPath(pn, p); }
            using (var b = new SolidBrush(MauNhan)) g.FillEllipse(b, r.X + D(10), r.Y + r.Height / 2 - D(3.5f), D(7), D(7));
            Mau.Chu1Dong(g, Nhan, fNhan, MauNhan, new RectangleF(r.X + D(21), r.Y, r.Width - D(21), r.Height));
        }
        Mau.Chu1Dong(g, G.ten, fTo, Color.White, new RectangleF(x, ty, W - x - pad, D(52)));
        string tl1 = G.the_loai_steam.Length > 0 ? G.the_loai_steam : G.the_loai;
        Mau.Chu1Dong(g, tl1, fChu, Color.FromArgb(220, 224, 232), new RectangleF(x, ty + D(56), W - x - pad, D(26)));
        string tl2 = (G.nha_phat_trien.Length > 0 ? G.nha_phat_trien : "") + (G.ngay_ra_mat.Length > 0 ? "   •   Ra mắt " + G.ngay_ra_mat : "");
        Mau.Chu1Dong(g, tl2, fNho, Mau.ChuMo, new RectangleF(x, ty + D(84), W - x - pad, D(24)));
        y += bh + D(26);

        // --- ban dich moi co gi (toi da 3 ban gan nhat)
        if (G.thay_doi.Count > 0)
        {
            Mau.Chu1Dong(g, "Bản Việt hóa có gì mới", fMuc, Mau.Chu, new RectangleF(0, y, W, D(30))); y += D(38);
            var cao = new List<float>(); float rongChu = W - D(58), tongCao = D(14);
            foreach (var t in G.thay_doi.Take(3)) { tongCao += D(28); foreach (var m in t.muc) { float hm = g.MeasureString(m, fChu, (int)rongChu).Height + D(4); cao.Add(hm); tongCao += hm; } tongCao += D(10); }
            var kh = new RectangleF(0, y, W, tongCao);
            using (var p = Mau.Bo(kh, D(12))) using (var b = new SolidBrush(Mau.NenPhu)) using (var pn = new Pen(Color.FromArgb(120, Mau.Vang))) { g.FillPath(b, p); g.DrawPath(pn, p); }
            float yy = y + D(12); int so = 0;
            foreach (var t in G.thay_doi.Take(3))
            {
                Mau.Chu1Dong(g, "Bản " + t.ban + (t.ngay.Length > 0 ? "  •  " + t.ngay : ""), fDam, Mau.Vang, new RectangleF(D(18), yy, W - D(36), D(24))); yy += D(28);
                foreach (var m in t.muc)
                {
                    using (var b = new SolidBrush(Mau.Vang)) g.FillEllipse(b, D(22), yy + fChu.GetHeight(g) / 2 - D(1), D(5), D(5));
                    using (var b = new SolidBrush(Color.FromArgb(222, 226, 236))) g.DrawString(m, fChu, b, new RectangleF(D(38), yy, rongChu, cao[so]));
                    yy += cao[so++];
                }
                yy += D(10);
            }
            y += tongCao + D(24);
        }

        // --- gioi thieu
        string gt = G.gioi_thieu.Length > 0 ? G.gioi_thieu : G.mo_ta;
        if (gt.Length > 0)
        {
            Mau.Chu1Dong(g, "Giới thiệu", fMuc, Mau.Chu, new RectangleF(0, y, W, D(30))); y += D(36);
            float rt = Math.Min(W, D(980)); var sz = g.MeasureString(gt, fChu, (int)rt);   // dong dai qua kho doc
            using (var b = new SolidBrush(Color.FromArgb(214, 218, 228))) g.DrawString(gt, fChu, b, new RectangleF(0, y, rt, sz.Height + 4));
            y += sz.Height + D(24);
        }

        // --- hinh anh
        if (G.anh_chup.Count > 0)
        {
            Mau.Chu1Dong(g, "Hình ảnh", fMuc, Mau.Chu, new RectangleF(0, y, W, D(30))); y += D(38);
            // du rong thi anh nho nam ben phai anh lon, ca khoi vua mot man hinh
            int n = G.anh_chup.Count; bool ngang = W >= D(860) && n > 1; float gap = D(8);
            float mw = ngang ? Math.Max(W * 0.5f, Math.Min(W * 0.68f, Height * 0.62f * 16 / 9f)) : W, mh = mw * 9 / 16f; oChinh = new RectangleF(0, y, mw, mh);
            using (var p = Mau.Bo(oChinh, D(12)))
            {
                var clip = g.Clip; g.SetClip(p, CombineMode.Intersect);
                using (var b = new SolidBrush(Mau.The)) g.FillRectangle(b, oChinh);
                var im = Chup(chon, true); if (im != null) Mau.PhuKin(g, im, oChinh);
                g.Clip = clip;
            }
            // mui ten trai/phai
            foreach (int huong in new[] { -1, 1 })
            {
                var r = new RectangleF(huong < 0 ? D(12) : mw - D(52), y + mh / 2 - D(20), D(40), D(40));
                using (var b = new SolidBrush(Color.FromArgb(160, 10, 12, 20))) g.FillEllipse(b, r);
                Mau.Chu1Dong(g, huong < 0 ? "‹" : "›", Mau.F(18f, FontStyle.Bold), Color.White, new RectangleF(r.X, r.Y - D(3), r.Width, r.Height), StringAlignment.Center);
                oAnh.Add(new KeyValuePair<RectangleF, int>(r, huong < 0 ? -2 : -3));
            }
            oAnh.Add(new KeyValuePair<RectangleF, int>(oChinh, -1));
            int k = Math.Min(5, n); float xn = 0, yn = y + mh + D(10), rn = W;
            if (ngang) { xn = mw + D(12); yn = y; rn = W - xn; k = 1; while (k < n) { float cao1 = (rn - gap * (k - 1)) / k * 9 / 16f; if ((n + k - 1) / k * (cao1 + gap) - gap <= mh + 1) break; k++; } }
            float tw = (rn - gap * (k - 1)) / k, th = tw * 9 / 16f;
            for (int i = 0; i < G.anh_chup.Count; i++)
            {
                var r = new RectangleF(xn + (i % k) * (tw + gap), yn + (i / k) * (th + gap), tw, th);
                using (var p = Mau.Bo(r, D(8)))
                {
                    var clip = g.Clip; g.SetClip(p, CombineMode.Intersect);
                    using (var b = new SolidBrush(Mau.The)) g.FillRectangle(b, r);
                    var im = Chup(i, false); if (im != null) Mau.PhuKin(g, im, r);
                    if (i != chon) using (var b = new SolidBrush(Color.FromArgb(90, 13, 16, 26))) g.FillRectangle(b, r);
                    g.Clip = clip;
                    if (i == chon) using (var pn = new Pen(Mau.Vang, D(2))) g.DrawPath(pn, p);
                }
                oAnh.Add(new KeyValuePair<RectangleF, int>(r, i));
            }
            y = Math.Max(y + mh, yn + (n + k - 1) / k * (th + gap) - gap) + D(28);
        }

        // --- thong tin
        Mau.Chu1Dong(g, "Thông tin", fMuc, Mau.Chu, new RectangleF(0, y, W, D(30))); y += D(38);
        var dong = new List<string[]>();
        if (G.nha_phat_trien.Length > 0) dong.Add(new[] { "Nhà phát triển", G.nha_phat_trien });
        if (G.nha_phat_hanh.Length > 0) dong.Add(new[] { "Nhà phát hành", G.nha_phat_hanh });
        if (G.ngay_ra_mat.Length > 0) dong.Add(new[] { "Ngày phát hành", G.ngay_ra_mat });
        if (G.the_loai_steam.Length > 0) dong.Add(new[] { "Thể loại", G.the_loai_steam });
        if (G.link_steam.Length > 0) dong.Add(new[] { "Trang Steam", G.link_steam, "link" });
        if (G.web.Length > 0) dong.Add(new[] { "Trang chủ", G.web, "link" });
        float rh = D(36);
        var khung = new RectangleF(0, y, W, rh * dong.Count + D(8));
        using (var p = Mau.Bo(khung, D(12))) using (var b = new SolidBrush(Mau.NenPhu)) using (var pn = new Pen(Mau.Vien)) { g.FillPath(b, p); g.DrawPath(pn, p); }
        y += D(4);
        for (int i = 0; i < dong.Count; i++)
        {
            var d = dong[i]; var r = new RectangleF(D(18), y, W - D(36), rh);
            if (i > 0) using (var pn = new Pen(Color.FromArgb(40, 255, 255, 255))) g.DrawLine(pn, r.X, r.Y, r.Right, r.Y);
            Mau.Chu1Dong(g, d[0], fNho, Mau.ChuMo, new RectangleF(r.X, r.Y, D(150), rh));
            bool la = d.Length > 2;
            var rv = new RectangleF(r.X + D(160), r.Y, r.Width - D(160), rh);
            Mau.Chu1Dong(g, la ? d[1].Replace("https://", "").Replace("http://", "").TrimEnd('/') : d[1], la ? fDam : fChu, la ? Mau.XanhDuong : Mau.Chu, rv);
            if (la) oLink.Add(new KeyValuePair<RectangleF, string>(rv, d[1]));
            y += rh;
        }
        y += D(30);
        tong = (int)y;
    }

    protected override void OnMouseWheel(MouseEventArgs e) { CuonToi(dich - (int)(e.Delta * D(130) / 120)); }
    protected override void OnMouseEnter(EventArgs e) { Focus(); base.OnMouseEnter(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (tong > Height && e.X > Width - D(14)) { nhip.Stop(); keo = true; keoY = e.Y; keoCuon0 = cuon; Capture = true; }
        else if (e.Button == MouseButtons.Left) daNhan = true;
        base.OnMouseDown(e);
    }
    bool daNhan;
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (keo) { int thh = Math.Max((int)D(40), Height * Height / tong); cuon = keoCuon0 + (int)((long)(e.Y - keoY) * (tong - Height) / Math.Max(1, Height - thh)); cuon = Math.Max(0, Math.Min(cuon, tong - Height)); dich = cuon; Invalidate(); return; }
        bool tay = oAnh.Any(kv => kv.Key.Contains(e.X, e.Y + cuon)) || oLink.Any(kv => kv.Key.Contains(e.X, e.Y + cuon));
        Cursor = tay ? Cursors.Hand : Cursors.Default;
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (keo) { keo = false; Capture = false; Invalidate(); return; }
        if (!daNhan) return; daNhan = false;
        foreach (var kv in oLink) if (kv.Key.Contains(e.X, e.Y + cuon)) { if (MoLink != null) MoLink(kv.Value); return; }
        // mui ten truoc, roi anh nho, roi anh chinh
        foreach (var kv in oAnh.OrderBy(k => k.Value == -1 ? 1 : 0))
        {
            if (!kv.Key.Contains(e.X, e.Y + cuon)) continue;
            int n = G.anh_chup.Count;
            if (kv.Value == -2) chon = (chon - 1 + n) % n;
            else if (kv.Value == -3) chon = (chon + 1) % n;
            else if (kv.Value == -1) { if (XemAnh != null) XemAnh(chon); }
            else chon = kv.Value;
            Moi(); return;
        }
    }
}

// ---------------------------------------------------------------- xem anh lon
public class XemAnhForm : Form
{
    readonly GameInfo g; int i; readonly Func<string, string, Image> lay; readonly System.Windows.Forms.Timer dh = new System.Windows.Forms.Timer { Interval = 250 };
    public XemAnhForm(GameInfo g, int i, Func<string, string, Image> lay)
    {
        this.g = g; this.i = i; this.lay = lay;
        FormBorderStyle = FormBorderStyle.None; WindowState = FormWindowState.Maximized; BackColor = Color.FromArgb(8, 10, 16); KeyPreview = true; ShowInTaskbar = false;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        dh.Tick += delegate { Invalidate(); }; dh.Start();
    }
    Image Anh()
    {
        var im = i < g.anh_chup_lon.Count ? lay("L_" + g.id + "_" + i, g.anh_chup_lon[i]) : null;
        return im ?? lay("s_" + g.id + "_" + i, g.anh_chup[i]);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var gr = e.Graphics; Mau.ChatLuong(gr); gr.Clear(BackColor);
        var im = Anh();
        if (im != null)
        {
            float tl = Math.Min((Width - 160f) / im.Width, (Height - 120f) / im.Height);
            float w = im.Width * tl, h = im.Height * tl;
            gr.DrawImage(im, (Width - w) / 2, (Height - h) / 2, w, h);
        }
        using (var f = Mau.F(11f)) Mau.Chu1Dong(gr, g.ten + "   •   " + (i + 1) + " / " + g.anh_chup.Count + "      ←  →  xem ảnh khác   •   Esc hoặc bấm để đóng", f, Mau.ChuMo, new RectangleF(0, Height - 50, Width, 40), StringAlignment.Center);
        using (var f = Mau.F(40f)) { Mau.Chu1Dong(gr, "‹", f, Color.FromArgb(180, 255, 255, 255), new RectangleF(10, 0, 70, Height), StringAlignment.Center); Mau.Chu1Dong(gr, "›", f, Color.FromArgb(180, 255, 255, 255), new RectangleF(Width - 80, 0, 70, Height), StringAlignment.Center); }
    }
    void Doi(int d) { i = (i + d + g.anh_chup.Count) % g.anh_chup.Count; Invalidate(); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.Left) Doi(-1); else if (e.KeyCode == Keys.Right) Doi(1);
    }
    protected override void OnMouseClick(MouseEventArgs e)
    {
        if (e.X < 100) Doi(-1); else if (e.X > Width - 100) Doi(1); else Close();
    }
    protected override void Dispose(bool d) { if (d) dh.Dispose(); base.Dispose(d); }
}

// ---------------------------------------------------------------- the bo goc (nen cho cot cai dat)
public class TheBo : Panel
{
    public TheBo() { DoubleBuffered = true; BackColor = Mau.NenPhu; SetStyle(ControlStyles.ResizeRedraw, true); }
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics; Mau.ChatLuong(g);
        using (var b = new SolidBrush(Mau.Nen)) g.FillRectangle(b, ClientRectangle);
        using (var p = Mau.Bo(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 14)) using (var b = new SolidBrush(Mau.NenPhu)) using (var pn = new Pen(Color.FromArgb(150, Mau.Go))) { g.FillPath(b, p); g.DrawPath(pn, p); }
    }
}

// ---------------------------------------------------------------- cua so chinh
public class DBPanel : Panel { public DBPanel() { DoubleBuffered = true; } }

public class MainForm : Form
{
    Catalog cat; Dictionary<string, string> thuMuc; readonly Dictionary<string, string> trangThai = new Dictionary<string, string>();
    readonly Dictionary<string, Image> anh = new Dictionary<string, Image>(); readonly HashSet<string> dangTaiAnh = new HashSet<string>();
    readonly float tl = 1f; string chonSau, dirSau; bool dangLam, dangDo; GameInfo dangXem;

    DBPanel tren, trangLuoi, dauLuoi, trangCT; LuoiGame luoi; OBo oTim, oDir, oLog; Label lblDong, lnkNhatKy; HopSo kieu; Label lblDem, lblBao;
    CotThongTin cot; TheBo khungCai, khungQR; Label lblQR; PictureBox picQR; Label lblBanDich, lblThongSo, lblMoTa, lblTT, lblSau, lblThuMuc;
    NutBo btnVe, btnCai, btnGo, btnMo, btnChon, btnTim, btnChoi, btnCapHet, btnHuy, btnDung; bool choiChinh; readonly Font fNutLon = Mau.F(12.5f, FontStyle.Bold), fNutNho = Mau.F(10f, FontStyle.Bold); ThanhTienDo thanh;
    Action xepTren, xepDau; DBPanel thanhMoi; Label lblMoi; NutBo btnMoi; bool dangCapNhat; public static bool SauCapNhat;
    readonly Image logoAnh = AnhNhung("logo.png"); int bienPhai; Label lnkYeuCau, lnkBaoLoi;

    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int s);

    public MainForm(string chon, string dir)
    {
        chonSau = chon; dirSau = dir;
        Text = "Xóm Trọ Việt Hóa";
        Font = Mau.F(10f); BackColor = Mau.Nen; ForeColor = Mau.Chu;
        AutoScaleMode = AutoScaleMode.None;   // tu nhan ti le bang D(): kieu tu dong cua WinForms bo sot cac o them sau
        using (var gr = CreateGraphics()) tl = gr.DpiX / 96f;
        var man = Screen.FromPoint(Cursor.Position).WorkingArea;
        Size = new Size(Math.Min((int)(1400 * tl), man.Width * 9 / 10), Math.Min((int)(900 * tl), man.Height * 9 / 10));
        MinimumSize = new Size(Math.Min((int)(980 * tl), man.Width), Math.Min((int)(680 * tl), man.Height)); StartPosition = FormStartPosition.CenterScreen; DocCua();
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        DoubleBuffered = true;

        // --- thanh tren
        tren = new DBPanel { Dock = DockStyle.Top, Height = D(76), BackColor = Mau.NenPhu };
        tren.Paint += delegate (object s, PaintEventArgs e)
        {
            var g = e.Graphics; Mau.ChatLuong(g);
            var r = tren.ClientRectangle;
            using (var b = new LinearGradientBrush(r, Color.FromArgb(10, 16, 34), Mau.NenPhu, 90f)) g.FillRectangle(b, r);
            Mau.VeSao(g, r, 3, 5f, tl);
            // logo trong khung go, co quang den am phia sau cho noi len tren nen dem
            var oLogo = new RectangleF(D(16), D(8), D(60), D(60));
            using (var gp = new GraphicsPath())
            {
                var hq = RectangleF.Inflate(oLogo, D(14), D(14)); gp.AddEllipse(hq);
                using (var b = new PathGradientBrush(gp) { CenterColor = Color.FromArgb(70, Mau.Vang), SurroundColors = new[] { Color.FromArgb(0, Mau.Vang) } }) g.FillPath(b, gp);
            }
            using (var p = Mau.Bo(oLogo, D(8))) using (var b = new SolidBrush(Mau.Go)) using (var pn = new Pen(Mau.GoDam, D(2))) { g.FillPath(b, p); g.DrawPath(pn, p); }
            var oAnhLogo = RectangleF.Inflate(oLogo, -D(3), -D(3));
            if (logoAnh != null)
                using (var p = Mau.Bo(oAnhLogo, D(6))) { var clip = g.Clip; g.SetClip(p, CombineMode.Intersect); g.InterpolationMode = InterpolationMode.NearestNeighbor; g.DrawImage(logoAnh, oAnhLogo); g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.Clip = clip; }
            using (var p = Mau.Bo(oAnhLogo, D(6))) using (var pn = new Pen(Color.FromArgb(150, Mau.VangSang), 1)) g.DrawPath(pn, p);
            // ten nhom tren tam bien go, nhu logo
            using (var f = Mau.F(14f, FontStyle.Bold))
            {
                var sz = TextRenderer.MeasureText("Xóm Trọ Việt Hóa", f);
                var bien = new RectangleF(oLogo.Right + D(14), D(10), sz.Width + D(30), D(34));
                Mau.VeBienGo(g, bien, tl);
                TextRenderer.DrawText(g, "Xóm Trọ Việt Hóa", f, Rectangle.Round(new RectangleF(bien.X + 1, bien.Y + 2, bien.Width, bien.Height)), Color.FromArgb(120, 40, 15, 5), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "Xóm Trọ Việt Hóa", f, Rectangle.Round(bien), Mau.ChuGo, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                // dong phu: sao vang + chu mau kem am, can giua theo bien
                using (var f2 = Mau.F(9f, FontStyle.Bold))
                {
                    string phu = "✦ Việt hóa game miễn phí • v" + Program.PHIEN_BAN + " ✦";
                    var s2 = TextRenderer.MeasureText(phu, f2);
                    TextRenderer.DrawText(g, phu, f2, new Point((int)Math.Max(oLogo.Right + D(6), bien.X + (bien.Width - s2.Width) / 2), (int)bien.Bottom + D(4)), Color.FromArgb(232, 206, 150));
                }
                bienPhai = (int)bien.Right;
            }
            // vien duoi mau go
            using (var b = new SolidBrush(Mau.GoToi)) g.FillRectangle(b, 0, tren.Height - D(3), tren.Width, D(3));
            using (var b = new SolidBrush(Color.FromArgb(90, Mau.Vang))) g.FillRectangle(b, 0, tren.Height - D(3), tren.Width, 1);
        };
        oTim = new OBo(false, tl) { Size = new Size(D(340), D(40)), BackColor = Mau.NenPhu };
        oTim.O.TextChanged += delegate { Loc(); };
        tren.Controls.Add(oTim);
        var bLoi = new NutBo("Báo lỗi", 0) { Size = new Size(D(92), D(38)) }; bLoi.Click += delegate { GuiDiscord("bao_loi", null); };
        var bDon = new NutBo("Dọn Việt hóa sót", 0) { Size = new Size(D(150), D(38)) }; bDon.Click += delegate { DonMoCoi(); };
        var bCapNhat = new NutBo("⟳  Yêu cầu cập nhật", 0) { Size = new Size(D(170), D(38)) }; bCapNhat.Click += delegate { GuiDiscord("cap_nhat", null); };
        var bDeXuat = new NutBo("✚  Đề xuất game", 1) { Size = new Size(D(150), D(38)) }; bDeXuat.Click += delegate { GuiDiscord("de_xuat", null); };
        tren.Controls.Add(bLoi); tren.Controls.Add(bDon); tren.Controls.Add(bCapNhat); tren.Controls.Add(bDeXuat);
        xepTren = delegate
        {
            int trai = Math.Max(D(300), bienPhai + D(30));
            // cua so hep: rut gon chu tren nut cho du cho o tim game
            for (int gon = 0; gon < 2; gon++)
            {
                bool g2 = gon == 1;
                bDeXuat.Text = g2 ? "✚  Đề xuất" : "✚  Đề xuất game"; bDeXuat.Width = D(g2 ? 112 : 150);
                bCapNhat.Text = g2 ? "⟳  Cập nhật" : "⟳  Yêu cầu cập nhật"; bCapNhat.Width = D(g2 ? 118 : 170);
                bDon.Text = g2 ? "Dọn file sót" : "Dọn Việt hóa sót"; bDon.Width = D(g2 ? 116 : 150);
                int r = tren.ClientSize.Width - D(18), k = D(g2 ? 8 : 10);
                bLoi.Location = new Point(r - bLoi.Width, (tren.Height - bLoi.Height) / 2); r = bLoi.Left - k;
                bDon.Location = new Point(r - bDon.Width, bLoi.Top); r = bDon.Left - k;
                bCapNhat.Location = new Point(r - bCapNhat.Width, bLoi.Top); r = bCapNhat.Left - k;
                bDeXuat.Location = new Point(r - bDeXuat.Width, bLoi.Top);
                if (bDeXuat.Left - D(24) - trai >= D(220)) break;
            }
            int phai = bDeXuat.Left - D(20);
            oTim.Width = Math.Min(D(420), phai - trai);
            oTim.Visible = oTim.Width >= D(110);   // hep qua thi an o tim, khong de len nut
            oTim.Location = new Point(trai + Math.Max(0, (phai - trai - oTim.Width) / 2), (tren.Height - oTim.Height) / 2);
        };
        tren.Resize += delegate { xepTren(); };

        // --- trang luoi
        trangLuoi = new DBPanel { Dock = DockStyle.Fill, BackColor = Mau.Nen };
        dauLuoi = new DBPanel { Dock = DockStyle.Top, Height = D(64), BackColor = Mau.Nen };
        dauLuoi.Paint += delegate (object s, PaintEventArgs e) { Mau.VeSao(e.Graphics, dauLuoi.ClientRectangle, 5, 2.2f, tl); };
        var lblThuVien = new Label { Text = "Thư viện Việt hóa", AutoSize = true, Location = new Point(D(22), D(18)), Font = Mau.F(16f, FontStyle.Bold), ForeColor = Mau.Chu, BackColor = Color.Transparent };
        lblDem = new Label { AutoSize = true, Font = Mau.F(10f), ForeColor = Mau.ChuMo, BackColor = Color.Transparent };
        lblBao = new Label { AutoSize = true, Font = Mau.F(9.5f, FontStyle.Bold), ForeColor = Mau.Do, Cursor = Cursors.Hand, Visible = false, BackColor = Color.Transparent };
        lblBao.Click += delegate { DonMoCoi(); };
        // mot nut so doc gop het: ba cach xep giong trang web, roi hai cach loc theo may nguoi dung
        kieu = new HopSo(tl) { Height = D(38), Chon = "ten" }; kieu.Doi += delegate { Loc(); };
        kieu.Muc.Add(new MucSo("ten", "Tên A–Z", false)); kieu.Muc.Add(new MucSo("moi", "Mới nhất", false)); kieu.Muc.Add(new MucSo("choi", "Nhiều người chơi nhất", false));
        kieu.Muc.Add(new MucSo("co_may", "Có trên máy", true)); kieu.Muc.Add(new MucSo("da_cai", "Đã cài Việt hóa", false));
        btnCapHet = new NutBo("", 1) { Height = D(38), Visible = false }; btnCapHet.Click += delegate { CapHet(); }; dauLuoi.Controls.Add(btnCapHet);
        btnDung = new NutBo("Dừng", 0) { Size = new Size(D(84), D(38)), Visible = false }; btnDung.Click += delegate { HuyTai(); }; dauLuoi.Controls.Add(btnDung);
        dauLuoi.Controls.Add(lblThuVien); dauLuoi.Controls.Add(lblDem); dauLuoi.Controls.Add(lblBao); dauLuoi.Controls.Add(kieu);
        xepDau = delegate
        {
            lblDem.Location = new Point(lblThuVien.Right + D(10), lblThuVien.Top + (lblThuVien.Height - lblDem.Height) * 2 / 3);
            lblBao.Location = new Point(lblDem.Right + D(18), lblDem.Top);
            kieu.Width = kieu.RongCan; kieu.Location = new Point(dauLuoi.ClientSize.Width - kieu.Width - D(26), (dauLuoi.Height - kieu.Height) / 2);
            btnCapHet.Width = TextRenderer.MeasureText(btnCapHet.Text.Length > 0 ? "Cập nhật 88 bản Việt hóa" : "", btnCapHet.Font).Width + D(30);
            btnCapHet.Location = new Point(kieu.Left - btnCapHet.Width - D(12), kieu.Top); btnDung.Location = new Point(btnCapHet.Left - btnDung.Width - D(8), kieu.Top); btnDung.Visible = dangCapHet;
            // hep qua thi an dong nhac don dep (nut "Don" tren cung van con)
            lblBao.Visible = lblBao.Text.Length > 0 && lblBao.Right < (dangCapHet ? btnDung.Left : btnCapHet.Visible ? btnCapHet.Left : kieu.Left) - D(8);
        };
        dauLuoi.Resize += delegate { xepDau(); };
        luoi = new LuoiGame(tl) { Dock = DockStyle.Fill };
        luoi.TrangThai = id => trangThai.ContainsKey(id) ? trangThai[id] : "khong_thay";
        luoi.AnhDoc = id => { var g = Game(id); return g == null ? null : LayAnh("doc_" + id, g.anh_doc); };
        luoi.AnhNgang = id => { var g = Game(id); return g == null ? null : LayAnh("ngang_" + id, g.anh); };
        luoi.Mo += g => MoChiTiet(g);
        luoi.AnhNen = id => { var g = Game(id); return g == null ? null : LayAnh("nen_" + id, g.anh_nen); };
        luoi.BamTrong += delegate { if (lamTrong != null) lamTrong(); };
        trangLuoi.Controls.Add(luoi); trangLuoi.Controls.Add(dauLuoi);

        // --- trang chi tiet: trai = thong tin game, phai = cai Viet hoa
        trangCT = new DBPanel { Dock = DockStyle.Fill, BackColor = Mau.Nen, Visible = false };
        trangCT.Paint += delegate (object s, PaintEventArgs e) { Mau.VeSao(e.Graphics, trangCT.ClientRectangle, 9, 1.6f, tl); };
        btnVe = new NutBo("←  Thư viện", 0) { Size = new Size(D(130), D(36)) }; btnVe.Click += delegate { VeLuoi(); };
        cot = new CotThongTin(tl);
        cot.LayAnh = LayAnh;
        cot.XemAnh += i => { using (var f = new XemAnhForm(dangXem, i, LayAnh)) f.ShowDialog(this); };
        cot.MoLink += u => { try { if (u.StartsWith("http")) Process.Start(u); } catch { } };
        khungCai = new TheBo();
        lblBanDich = new Label { Text = "Bản Việt hóa", AutoSize = true, Font = Mau.F(14f, FontStyle.Bold), ForeColor = Mau.Vang, BackColor = Mau.NenPhu };
        lblThongSo = new Label { AutoSize = false, Font = Mau.F(10f), ForeColor = Mau.Chu, BackColor = Mau.NenPhu };
        lblMoTa = new Label { AutoSize = false, Font = Mau.F(9.5f), ForeColor = Mau.ChuMo, BackColor = Mau.NenPhu };
        lblThuMuc = new Label { Text = "Thư mục game", AutoSize = true, Font = Mau.F(10f, FontStyle.Bold), ForeColor = Mau.ChuMo, BackColor = Mau.NenPhu };
        oDir = new OBo(false, tl) { Height = D(40) };
        oDir.O.Leave += delegate { DoiThuMuc(oDir.O.Text.Trim()); };
        oDir.O.KeyDown += delegate (object s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { DoiThuMuc(oDir.O.Text.Trim()); e.SuppressKeyPress = true; } };
        btnChon = new NutBo("Chọn thư mục...", 0) { Height = D(36) }; btnChon.Click += delegate { ChonThuMuc(); };
        btnTim = new NutBo("Tự tìm lại", 0) { Height = D(36) }; btnTim.Click += delegate { DoGame(true); };
        lblTT = new Label { AutoSize = false, Font = Mau.F(10f, FontStyle.Bold), BackColor = Mau.NenPhu };
        btnCai = new NutBo("Cài Việt hóa", 1) { Height = D(52), Font = fNutLon }; btnCai.Click += delegate { Lam(true); };
        btnGo = new NutBo("Gỡ", 2) { Height = D(40) }; btnGo.Click += delegate { Lam(false); };
        btnMo = new NutBo("Mở thư mục game", 0) { Height = D(40) }; btnMo.Click += delegate { MoThuMuc(); };
        btnChoi = new NutBo("▶  Chơi", 0) { Height = D(40), Font = fNutNho }; btnChoi.Click += delegate { Choi(); };
        thanh = new ThanhTienDo { Height = D(8), Visible = false };
        btnHuy = new NutBo("Hủy tải", 0) { Size = new Size(D(84), D(30)), Font = Mau.F(9.5f, FontStyle.Bold), Visible = false }; btnHuy.Click += delegate { HuyTai(); };
        lblSau = new Label { AutoSize = false, ForeColor = Mau.Vang, Font = Mau.F(9.5f), BackColor = Mau.NenPhu };
        oLog = new OBo(true) { BackColor = Mau.NenPhu, Dock = DockStyle.Fill };
        lblDong = new Label { AutoSize = false, Font = Mau.F(9.5f), ForeColor = Mau.ChuMo, BackColor = Mau.NenPhu, AutoEllipsis = true };
        lnkNhatKy = new Label { Text = "Xem nhật ký", AutoSize = true, Font = Mau.F(9f), ForeColor = Mau.XanhDuong, BackColor = Mau.NenPhu, Cursor = Cursors.Hand };
        lnkNhatKy.Click += delegate { XemNhatKy(); };
        lnkYeuCau = new Label { Text = "⟳ Yêu cầu cập nhật", AutoSize = true, Font = Mau.F(9f), ForeColor = Mau.Vang, BackColor = Mau.NenPhu, Cursor = Cursors.Hand };
        lnkYeuCau.Click += delegate { GuiDiscord("cap_nhat", dangXem); };
        lnkBaoLoi = new Label { Text = "Báo lỗi game này", AutoSize = true, Font = Mau.F(9f), ForeColor = Color.FromArgb(244, 130, 104), BackColor = Mau.NenPhu, Cursor = Cursors.Hand };
        lnkBaoLoi.Click += delegate { GuiDiscord("bao_loi", dangXem); };
        foreach (Control c in new Control[] { lblBanDich, lblThongSo, lblMoTa, lblThuMuc, oDir, btnChon, btnTim, lblTT, btnCai, btnChoi, btnGo, btnMo, thanh, lblDong, btnHuy, lblSau, lnkNhatKy, lnkYeuCau, lnkBaoLoi }) khungCai.Controls.Add(c);
        // the ung ho: QR ngan hang, lap cho trong duoi khung cai
        khungQR = new TheBo();
        lblQR = new Label { AutoSize = false, Font = Mau.F(10f), ForeColor = Mau.Chu, BackColor = Mau.NenPhu, TextAlign = ContentAlignment.MiddleCenter,
            Text = "☕  Thấy bản Việt hóa hay? Ủng hộ Xóm Trọ một ly cà phê nhé. Cảm ơn bạn!" };
        picQR = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, Padding = new Padding(D(6)), Cursor = Cursors.Hand };
        picQR.Click += delegate { UngHo(); };
        khungQR.Controls.Add(lblQR); khungQR.Controls.Add(picQR);
        trangCT.Controls.Add(btnVe); trangCT.Controls.Add(cot); trangCT.Controls.Add(khungCai); trangCT.Controls.Add(khungQR);
        trangCT.Resize += delegate { XepChiTiet(); };

        // dai bao co launcher ban moi (an, chi hien khi catalog ghi ban moi hon)
        thanhMoi = new DBPanel { Dock = DockStyle.Top, Height = D(46), BackColor = Mau.Vang, Visible = false, Cursor = Cursors.Hand };
        lblMoi = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = Mau.F(10.5f, FontStyle.Bold), ForeColor = Mau.GoDam, BackColor = Color.Transparent, Cursor = Cursors.Hand };
        btnMoi = new NutBo("Cập nhật ngay", 0) { Dock = DockStyle.Right, Width = D(150), Visible = false }; btnMoi.Click += delegate { if (coBanMoi) CapNhatLauncher(); else DaXem(); };
        thanhMoi.Padding = new Padding(D(8), D(5), D(12), D(5));
        thanhMoi.Controls.Add(lblMoi); thanhMoi.Controls.Add(btnMoi);
        EventHandler moTai = delegate { if (!dangCapNhat && coBanMoi) MoTrangTai(); else if (coThongBao && (cat.thong_bao.link ?? "").StartsWith("https://")) { try { Process.Start(cat.thong_bao.link); } catch { } } };
        thanhMoi.Click += moTai; lblMoi.Click += moTai;
        Controls.Add(trangCT); Controls.Add(trangLuoi); Controls.Add(thanhMoi); Controls.Add(tren);
        oTim.O.Goi = "Tìm game...";
    }

    int D(float x) { return (int)(x * tl); }

    // ---- cap nhat launcher
    bool coBanMoi;
    void MoTrangTai() { try { if (cat != null && cat.launcher_url.StartsWith("https://")) Process.Start(cat.launcher_url); } catch { } }
    void HienBanMoi()
    {
        coBanMoi = true; bool tu = CapNhat.CoThe(cat);
        lblMoi.Text = "✦  Đã có launcher bản " + cat.launcher_ban + " (bạn đang dùng " + Program.PHIEN_BAN + ")" + (tu ? "" : ". Bấm vào đây để tải bản mới.") + "  ✦";
        coThongBao = false; btnMoi.Text = "Cập nhật ngay"; btnMoi.Visible = tu; btnMoi.Enabled = true; thanhMoi.Visible = true;
    }
    void CapNhatLauncher()
    {
        if (dangCapNhat) return;
        if (dangLam) { HopThoai.Mo(this, HopThoai.Tin, "Launcher đang bận", "Đang cài hoặc gỡ Việt hóa. Hãy chờ xong rồi cập nhật launcher.", new[] { "Đóng" }); return; }
        string exe = Application.ExecutablePath;
        dangCapNhat = true; CaiDat.Huy = false; btnMoi.Enabled = false; lblMoi.Text = "Đang tải launcher bản " + cat.launcher_ban + "...";
        Action<string> bao = s => { try { BeginInvoke(new Action(delegate { Log(s); lblMoi.Text = s; })); } catch { } };
        var th = new Thread(delegate ()
        {
            bool ok = false; string loi = "";
            try
            {
                if (!CaiDat.GhiDuoc(Path.GetDirectoryName(exe))) throw new Exception("Launcher đang nằm trong thư mục không có quyền ghi.");
                string moi = CapNhat.Tai(cat, bao, (da, tong) => { try { BeginInvoke(new Action(delegate { lblMoi.Text = "Đang tải launcher bản " + cat.launcher_ban + "...  " + (tong > 0 ? da * 100 / tong : 0) + "%"; ThanhTac.Dat(this, da, tong); })); } catch { } });
                ok = CapNhat.Thay(exe, moi, bao);
                if (!ok) loi = "Bản mới không mở được nên đã giữ lại bản cũ. Có thể phần mềm diệt virus đang chặn.";
            }
            catch (Exception e) { loi = e.Message; }
            try
            {
                GuiVe(new Action(delegate
                {
                    dangCapNhat = false; ThanhTac.Tat(this);
                    if (ok) { Close(); return; }
                    Log("LỖI cập nhật launcher: " + loi); HienBanMoi();
                    if (HopThoai.Mo(this, HopThoai.Canh, "Chưa cập nhật được launcher", loi + "\n\nBạn có thể tải bản mới bằng tay từ trang tải.", new[] { "Mở trang tải", "Để sau" }) == 0) MoTrangTai();
                }));
            }
            catch { }
        });
        th.IsBackground = true; th.Start();
    }
    string TepCua { get { return Path.Combine(Kho.Goc, "cua_so.txt"); } }
    bool nhoCua = true;
    void DocCua()
    {
        try
        {
            var a = File.ReadAllText(TepCua).Split(' '); int r = (int)(int.Parse(a[0]) * tl), c = (int)(int.Parse(a[1]) * tl); var man = Screen.FromPoint(Cursor.Position).WorkingArea;
            Size = new Size(Math.Max(MinimumSize.Width, Math.Min(r, man.Width)), Math.Max(MinimumSize.Height, Math.Min(c, man.Height))); if (a[2] == "1") WindowState = FormWindowState.Maximized;
        }
        catch { }
    }
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (nhoCua) try { var b = WindowState == FormWindowState.Normal ? Size : RestoreBounds.Size; Directory.CreateDirectory(Kho.Goc); File.WriteAllText(TepCua, (int)(b.Width / tl) + " " + (int)(b.Height / tl) + " " + (WindowState == FormWindowState.Maximized ? 1 : 0)); } catch { }
        base.OnFormClosed(e);
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // dang thay file thi cho xong, tat ngang co the mat exe
        if (dangCapNhat && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        else if (dangLam && e.CloseReason == CloseReason.UserClosing && HopThoai.Mo(this, HopThoai.Canh, dangTai ? "Đang tải Việt hóa" : "Đang cài hoặc gỡ Việt hóa", dangTai ? "Phần đã tải được giữ lại, lần sau sẽ tải tiếp. Vẫn đóng launcher?" : "Đóng lúc này có thể làm dở dang. Vẫn đóng launcher?", new[] { "Ở lại", "Vẫn đóng" }) != 1) e.Cancel = true;
        base.OnFormClosing(e);
    }

    // ---- ma QR ung ho: tai mot lan roi luu, chi hien khi dung ma SHA256 ghi trong exe
    void NapQR()
    {
        ThreadPool.QueueUserWorkItem(delegate
        {
            Image kq = null;
            try
            {
                string f = Path.Combine(Kho.Anh, "qr_" + Program.QR_SHA256.Substring(0, 8) + ".png");
                if (!File.Exists(f) || CaiDat.ShaFile(f) != Program.QR_SHA256)
                    using (var wc = new WebHan(30000)) { File.WriteAllBytes(f, wc.DownloadData(Program.QR_URL)); }
                if (CaiDat.ShaFile(f) != Program.QR_SHA256) { File.Delete(f); return; }
                using (var st = File.OpenRead(f)) using (var a = Image.FromStream(st)) kq = new Bitmap(a);
            }
            catch { }
            if (kq != null) try { BeginInvoke(new Action(delegate { picQR.Image = kq; XepChiTiet(); })); } catch { }
        });
    }

    void XepChiTiet() { XepChiTiet(false); }
    void XepChiTiet(bool anMoTa)
    {
        int W = trangCT.ClientSize.Width, H = trangCT.ClientSize.Height, m = D(24), k = D(10);
        btnVe.Location = new Point(m, D(14));
        int pw = Math.Min(D(400), W / 3), top = btnVe.Bottom + D(14);
        cot.SetBounds(m, top, W - m * 3 - pw, H - top - D(16));
        khungCai.SetBounds(W - m - pw, top, pw, khungCai.Height);
        int x = D(20), cw = pw - D(40), y = D(18);
        lblBanDich.Location = new Point(x, y); y = lblBanDich.Bottom + D(8);
        int hs = TextRenderer.MeasureText(lblThongSo.Text.Length > 0 ? lblThongSo.Text : "a\nb\nc", lblThongSo.Font, new Size(cw, 1000), TextFormatFlags.WordBreak).Height + D(4);
        lblThongSo.SetBounds(x, y, cw, hs); y = lblThongSo.Bottom + D(4);
        lblMoTa.Visible = !anMoTa;
        int hm = !anMoTa && lblMoTa.Text.Length > 0 ? TextRenderer.MeasureText(lblMoTa.Text, lblMoTa.Font, new Size(cw, 1000), TextFormatFlags.WordBreak).Height + D(2) : 0;
        lblMoTa.SetBounds(x, y, cw, hm); y = lblMoTa.Bottom + (hm > 0 ? D(12) : D(6));
        lblThuMuc.Location = new Point(x, y); y = lblThuMuc.Bottom + D(6);
        oDir.SetBounds(x, y, cw, D(40)); y = oDir.Bottom + D(8);
        int nua = (cw - k) / 2;
        btnChon.SetBounds(x, y, nua, D(36)); btnTim.SetBounds(x + nua + k, y, cw - nua - k, D(36)); y = btnChon.Bottom + D(12);
        lblTT.SetBounds(x, y, cw, Math.Max(D(22), Math.Min(D(42), TextRenderer.MeasureText(lblTT.Text.Length > 0 ? lblTT.Text : "a", lblTT.Font, new Size(cw, 1000), TextFormatFlags.WordBreak).Height + D(2)))); y = lblTT.Bottom + D(6);
        // da cai xong thi nut lon la "Choi ngay", con lai nut lon la cai / cap nhat
        NutBo lon = choiChinh ? btnChoi : btnCai, nhoTrai = choiChinh ? btnCai : btnChoi;
        lon.SetBounds(x, y, cw, D(52)); y = lon.Bottom + D(8);
        int ba = (cw - D(8) * 2) / 3; btnMo.Text = ba >= D(108) ? "Mở thư mục" : "Thư mục";
        nhoTrai.SetBounds(x, y, ba, D(40)); btnGo.SetBounds(x + ba + D(8), y, ba, D(40)); btnMo.SetBounds(btnGo.Right + D(8), y, cw - ba * 2 - D(16), D(40)); y = btnGo.Bottom + D(10);
        if (dangLam)
        {
            // dang tai: thanh tien do va nut Huy chung mot hang, chu so o hang duoi cho du rong
            btnHuy.Location = new Point(x + cw - btnHuy.Width, y); thanh.SetBounds(x, y + (dangTai ? (btnHuy.Height - D(8)) / 2 : 0), cw - (dangTai ? btnHuy.Width + D(12) : 0), D(8)); y += (dangTai ? btnHuy.Height : D(8)) + D(6);
            lblDong.SetBounds(x, y, cw, D(22)); y = lblDong.Bottom + D(6);
        }
        lblDong.Visible = dangLam; btnHuy.Visible = dangLam && dangTai;
        lblSau.Visible = lblSau.Text.Length > 0 && !dangLam;   // dang cai thi nhuong cho cho tien do, cai xong co bang nhac lai
        if (lblSau.Visible)
        {
            var sz = TextRenderer.MeasureText(lblSau.Text, lblSau.Font, new Size(cw, 1000), TextFormatFlags.WordBreak);
            lblSau.SetBounds(x, y, cw, sz.Height + D(2)); y = lblSau.Bottom + D(10);
        }
        lnkYeuCau.Location = new Point(x, y); lnkBaoLoi.Location = new Point(lnkYeuCau.Right + D(14), y);
        // hep: "Xem nhat ky" xuong dong rieng, khong de len link khac
        lnkNhatKy.Text = "Xem nhật ký"; if (lnkBaoLoi.Right + D(12) > x + cw - lnkNhatKy.Width) lnkNhatKy.Text = "Nhật ký";
        if (lnkBaoLoi.Right + D(6) > x + cw - lnkNhatKy.Width) { y = lnkBaoLoi.Bottom + D(6); }
        lnkNhatKy.Location = new Point(x + cw - lnkNhatKy.Width, y);
        // dang cai ma cua so thap: tam an hang link, khong de bi cat ngang
        bool coLink = !dangLam || lnkNhatKy.Bottom + D(6) <= H - top - D(16); lnkYeuCau.Visible = lnkBaoLoi.Visible = lnkNhatKy.Visible = coLink; y = (coLink ? lnkNhatKy.Bottom : lblDong.Bottom) + D(16);
        // thap: an dong mo ta ban dich de khung khong tran
        if (y > H - top - D(16) && !anMoTa && lblMoTa.Height > 0) { XepChiTiet(true); return; }
        khungCai.Height = Math.Min(y, H - top - D(16));
        // the QR: chi hien khi con du cho
        int qy = khungCai.Bottom + D(14), con = H - qy - D(16), ht = D(46);
        float tlqr = picQR.Image != null ? (float)picQR.Image.Height / picQR.Image.Width : 1f;   // anh QR co the doc
        int qh = Math.Min(con - ht - D(44), (int)(Math.Min(cw, D(300)) * tlqr)), qw = (int)(qh / tlqr);
        khungQR.Visible = picQR.Image != null && qw >= D(120);
        if (khungQR.Visible)
        {
            khungQR.SetBounds(khungCai.Left, qy, pw, ht + qh + D(44));
            lblQR.SetBounds(x, D(14), cw, ht);
            picQR.SetBounds((pw - qw) / 2, D(14) + ht + D(8), qw, qh);
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try { int v = 1; DwmSetWindowAttribute(Handle, 20, ref v, 4); int c = ColorTranslator.ToWin32(Mau.NenPhu); DwmSetWindowAttribute(Handle, 35, ref c, 4); int bo = 2; DwmSetWindowAttribute(Handle, 33, ref bo, 4); } catch { }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        XepTren(); XepChiTiet();
        if (SauCapNhat)
        {
            CapNhat.BaoDaMo(); lblMoi.Text = "✦  Đã cập nhật launcher lên bản " + Program.PHIEN_BAN + "  ✦"; thanhMoi.Visible = true;
            var dh = new System.Windows.Forms.Timer { Interval = 8000 }; dh.Tick += delegate { dh.Stop(); SauCapNhat = false; if (!coBanMoi) { thanhMoi.Visible = false; if (cat != null) HienThongBao(); } }; dh.Start();
        }
        CapNhat.DonBanCu(); NapQR();
        Log("Chào bạn! Launcher sẽ sao lưu file gốc của game trước khi cài, gỡ lúc nào cũng được.");
        thuMuc = Kho.DocCaiDat();
        Catalog san = null; try { san = Kho.DocSan(Log); } catch (Exception ex) { Log("LỖI: " + ex.Message); }
        if (san != null) ApDung(san, true);
        else { luoi.TrongTo = "Đang tải danh sách game..."; luoi.TrongNho = "Lần đầu mở nên cần mạng một chút."; luoi.TrongNut = ""; luoi.Invalidate(); }
        if (!Kho.CatalogCanhExe) TaiDanhSach();
        DonAnhCu();
    }

    // tai danh sach moi o phia sau, launcher van dung duoc trong luc cho
    void TaiDanhSach()
    {
        ThreadPool.QueueUserWorkItem(delegate
        {
            var moi = Kho.TaiMoi(Log);
            try { BeginInvoke(new Action(delegate { NhanDanhSach(moi); })); } catch { }
        });
    }
    void NhanDanhSach(Catalog moi)
    {
        if (moi == null)
        {
            if (cat != null) { Log("Đang dùng danh sách đã lưu lần trước."); return; }
            luoi.TrongTo = "Chưa tải được danh sách game"; luoi.TrongNho = "Kiểm tra kết nối mạng rồi thử lại."; luoi.TrongNut = "Thử lại";
            lamTrong = delegate { luoi.TrongTo = "Đang tải danh sách game..."; luoi.TrongNho = ""; luoi.TrongNut = ""; luoi.Invalidate(); TaiDanhSach(); }; luoi.Invalidate(); return;
        }
        if (cat != null && moi.phien_ban_catalog == cat.phien_ban_catalog && moi.phien_ban_catalog.Length > 0) return;
        if (dangLam || dangDo || dangCapNhat) { var cho = new System.Windows.Forms.Timer { Interval = 1500 }; cho.Tick += delegate { cho.Dispose(); NhanDanhSach(moi); }; cho.Start(); return; }   // dang ban thi doi xong moi thay
        ApDung(moi, cat == null);
    }
    void ApDung(Catalog c, bool dau)
    {
        cat = c; string dangMo = dangXem != null ? dangXem.id : null;
        foreach (var r in Kho.MoiBanGhi()) if (!thuMuc.ContainsKey(r.id) || !TimGame.HopLe(r.dau_hieu, thuMuc[r.id])) thuMuc[r.id] = r.thu_muc;
        if (dau && chonSau != null && dirSau != null) thuMuc[chonSau] = dirSau;
        // catalog cu chua co so nguoi choi thi bot muc do di
        bool coSo = cat.games.Any(x => x.nguoi_choi > 0); int vt = kieu.Muc.FindIndex(m => m.Ma == "choi");
        if (!coSo && vt >= 0) kieu.Muc.RemoveAt(vt); else if (coSo && vt < 0) kieu.Muc.Insert(2, new MucSo("choi", "Nhiều người chơi nhất", false));
        trangThai.Clear(); TinhTrangThai(); Loc();
        Version moi; if (Version.TryParse(cat.launcher_ban, out moi) && moi > new Version(Program.PHIEN_BAN)) HienBanMoi(); else HienThongBao();
        if (dau && chonSau != null) { var g = Game(chonSau); if (g != null) MoChiTiet(g); }
        else if (dangMo != null) { var g = Game(dangMo); if (g != null) { dangXem = g; cot.DoiGame(g); HienChiTiet(); } else VeLuoi(); }
        DoGame(false);
    }

    // dong nhan tu Xom Tro (truong thong_bao trong catalog), bam "Da xem" thi khong hien lai
    string TepDaXem { get { return Path.Combine(Kho.Goc, "da_xem.txt"); } }
    void HienThongBao()
    {
        if (coBanMoi || SauCapNhat) return; var tb = cat.thong_bao; string chu = (tb.chu ?? "").Trim(); DateTime den;
        bool het = DateTime.TryParseExact(tb.den ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out den) && DateTime.Today > den, xem = false;
        try { xem = File.Exists(TepDaXem) && File.ReadAllText(TepDaXem, Encoding.UTF8) == chu; } catch { }
        coThongBao = chu.Length > 0 && !het && !xem;
        if (coThongBao) { lblMoi.Text = chu; btnMoi.Text = "Đã xem"; btnMoi.Visible = btnMoi.Enabled = true; }
        thanhMoi.Visible = coThongBao;
    }
    bool coThongBao;
    void DaXem() { try { File.WriteAllText(TepDaXem, (cat.thong_bao.chu ?? "").Trim(), new UTF8Encoding(false)); } catch { } coThongBao = false; thanhMoi.Visible = false; }

    // anh luu tren may: bo file theo cach dat ten cu, va giu tong duoi 300 MB
    void DonAnhCu()
    {
        ThreadPool.QueueUserWorkItem(delegate
        {
            try
            {
                var ds = new DirectoryInfo(Kho.Anh).GetFiles().Where(f => !f.Name.StartsWith("qr_")).ToList();
                foreach (var f in ds.ToList()) if (!System.Text.RegularExpressions.Regex.IsMatch(f.Name, "_[0-9a-f]{8}\\.jpg$") && (DateTime.UtcNow - f.LastWriteTimeUtc).TotalMinutes > 10) { try { f.Delete(); ds.Remove(f); } catch { } }
                long tong = ds.Sum(f => f.Length);
                foreach (var f in ds.OrderBy(f => f.LastWriteTimeUtc)) { if (tong <= 300L << 20) break; try { long n = f.Length; f.Delete(); tong -= n; } catch { } }
            }
            catch { }
        });
    }
    void XepTren() { if (xepTren != null) xepTren(); if (xepDau != null) xepDau(); }
    GameInfo Game(string id) { return cat == null ? null : cat.games.FirstOrDefault(x => x.id == id); }

    // ---- anh: lay tu bo nho, khong co thi tai ngam (luu vao anh\) roi ve lai
    static string MaLink(string u) { using (var h = System.Security.Cryptography.SHA256.Create()) return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(u)), 0, 4).Replace("-", "").ToLowerInvariant(); }
    Image LayAnh(string khoa, string url)
    {
        Image im;
        if (anh.TryGetValue(khoa, out im)) return im;
        if (string.IsNullOrEmpty(url) || dangTaiAnh.Contains(khoa)) return null;
        dangTaiAnh.Add(khoa);
        ThreadPool.QueueUserWorkItem(delegate
        {
            // ten kem ma cua link: doi anh trong catalog la launcher tai anh moi
            string f = Path.Combine(Kho.Anh, khoa + "_" + MaLink(url) + ".jpg");
            Image kq = null;
            try
            {
                if (!File.Exists(f) || new FileInfo(f).Length == 0)
                    using (var wc = new WebHan(30000)) { wc.DownloadFile(url, f + ".tmp"); File.Copy(f + ".tmp", f, true); File.Delete(f + ".tmp"); }
                using (var st = File.OpenRead(f)) using (var a = Image.FromStream(st)) kq = a.Width > 2560 ? new Bitmap(a, 2560, a.Height * 2560 / a.Width) : new Bitmap(a);
            }
            catch (ArgumentException) { try { File.Delete(f); } catch { } }   // file anh hong: xoa de lan sau tai lai
            catch { }
            try { BeginInvoke(new Action(delegate { if (kq != null) anh[khoa] = kq; luoi.Invalidate(); cot.Moi(); foreach (Form o in Application.OpenForms) if (o is XemAnhForm) o.Invalidate(); })); } catch { }
        });
        return null;
    }

    // ---- danh sach
    void TinhTrangThai()
    {
        foreach (var g in cat.games) trangThai[g.id] = CaiDat.TrangThai(g, Dir(g));
        int moCoi = trangThai.Values.Count(v => v == "mo_coi");
        lblBao.Text = moCoi > 0 ? "● " + moCoi + " game đã xóa còn Việt hóa sót, bấm để dọn" : ""; lblBao.Visible = moCoi > 0;
        HienCapHet();
    }
    string Dir(GameInfo g) { string d; return thuMuc != null && thuMuc.TryGetValue(g.id, out d) ? d : null; }

    static string BoDau(string s)
    {
        var n = s.Normalize(NormalizationForm.FormD); var sb = new StringBuilder();
        foreach (var c in n) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        return sb.ToString().Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
    }

    Action lamTrong;   // viec cua nut o man hinh trong
    void Loc()
    {
        if (cat == null) return;
        string q = BoDau(oTim.O.Text.Trim());
        var ds = cat.games.Where(g =>
        {
            if (q.Length > 0 && !BoDau(g.ten + " " + g.the_loai + " " + g.the_loai_steam).Contains(q)) return false;
            string t = trangThai.ContainsKey(g.id) ? trangThai[g.id] : "khong_thay";
            if (kieu.Chon == "co_may") return t != "khong_thay" && t != "mo_coi";
            if (kieu.Chon == "da_cai") return CaiDat.DaCaiRoi(t);
            return true;
        }).ToList();
        if (kieu.Chon == "moi") ds = ds.OrderByDescending(g => g.NgayViet).ThenBy(g => g.ten, StringComparer.OrdinalIgnoreCase).ToList();
        else if (kieu.Chon == "choi") ds = ds.OrderByDescending(g => g.nguoi_choi).ThenBy(g => g.ten, StringComparer.OrdinalIgnoreCase).ToList();
        else ds = ds.OrderBy(g => g.ten, StringComparer.OrdinalIgnoreCase).ToList();
        // muc nao cung chia nhom cung mot kieu, nhung theo y cua muc do nen khong lam sai thu tu
        Func<GameInfo, string> tt = g => trangThai.ContainsKey(g.id) ? trangThai[g.id] : "khong_thay"; Func<GameInfo, bool> dauNhom; string tenDau, tenSau;
        if (q.Length > 0) { dauNhom = g => true; tenDau = "Kết quả tìm kiếm"; tenSau = ""; }
        else if (kieu.Chon == "moi") { dauNhom = g => (DateTime.Today - g.NgayViet).TotalDays <= 7; tenDau = "Trong 7 ngày qua"; tenSau = "Trước đó"; }
        else if (kieu.Chon == "choi") { var top = new HashSet<string>(ds.Where(g => g.nguoi_choi > 0).Take(10).Select(g => g.id)); dauNhom = g => top.Contains(g.id); tenDau = "Đông người chơi nhất"; tenSau = "Các game khác"; }
        else if (kieu.Chon == "co_may") { dauNhom = g => !CaiDat.DaCaiRoi(tt(g)); tenDau = "Chưa cài Việt hóa"; tenSau = "Đã cài Việt hóa"; }
        else if (kieu.Chon == "da_cai") { dauNhom = g => tt(g) != "da_cai"; tenDau = "Cần xem lại"; tenSau = "Đang dùng bản mới nhất"; }
        else { dauNhom = g => tt(g) == "chua" || CaiDat.DaCaiRoi(tt(g)); tenDau = "Có trên máy bạn"; tenSau = "Bản Việt hóa khác"; }
        int soNhom = ds.Count(dauNhom); ds = ds.Where(dauNhom).Concat(ds.Where(g => !dauNhom(g))).ToList();
        // man hinh trong: noi ro vi sao va dua loi di tiep
        Action veHet = delegate { oTim.O.Text = ""; kieu.Dat("ten"); };
        if (q.Length > 0 && kieu.Chon != "co_may" && kieu.Chon != "da_cai") { luoi.TrongTo = "Chưa có bản Việt hóa cho “" + oTim.O.Text.Trim() + "”"; luoi.TrongNho = "Thử gõ tên ngắn hơn, hoặc đề xuất để Xóm Trọ dịch game này."; luoi.TrongNut = "Đề xuất game"; lamTrong = delegate { GuiDiscord("de_xuat", null); }; }
        else if (q.Length > 0) { luoi.TrongTo = "Không thấy “" + oTim.O.Text.Trim() + "” trong mục này"; luoi.TrongNho = "Bạn đang chỉ xem mục “" + kieu.Text + "”."; luoi.TrongNut = "Tìm trong tất cả game"; lamTrong = delegate { kieu.Dat("ten"); }; }
        else if (kieu.Chon == "da_cai") { luoi.TrongTo = "Bạn chưa cài bản Việt hóa nào"; luoi.TrongNho = "Mở một game có trên máy rồi bấm “Cài Việt hóa”."; luoi.TrongNut = "Xem game có trên máy"; lamTrong = delegate { kieu.Dat("co_may"); }; }
        else { luoi.TrongTo = "Chưa thấy game nào trên máy"; luoi.TrongNho = "Nếu game nằm ở chỗ khác, mở trang của game đó rồi bấm “Chọn thư mục...”."; luoi.TrongNut = "Xem tất cả game"; lamTrong = veHet; }
        // dai noi bat: chi hien khi dang xem ca thu vien
        var moi = cat.games.Where(g => g.NgayViet > DateTime.MinValue).OrderByDescending(g => g.NgayViet).ThenBy(g => g.ten, StringComparer.OrdinalIgnoreCase).ToList();
        luoi.Moi = new HashSet<string>(moi.Where(g => (DateTime.Today - g.NgayViet).TotalDays <= 7).Take(8).Select(g => g.id));
        luoi.DatNoiBat(q.Length == 0 && kieu.Chon != "co_may" && kieu.Chon != "da_cai" ? moi.Take(4).ToList() : new List<GameInfo>());
        luoi.DatMuc(ds, soNhom, tenDau, tenSau);
        lblDem.Text = ds.Count + " / " + cat.games.Count + " game";
        XepTren();
        if (q.Length > 0 && trangCT.Visible) VeLuoi();
    }

    // che do thu: tu chup luoi + trang chi tiet ra file anh roi dong
    public void ChupThu(string id, string thuMucRa, bool nho = false)
    {
        nhoCua = false; WindowState = FormWindowState.Normal; var dh = new System.Windows.Forms.Timer { Interval = 7000 };
        int buoc = 0;
        Action<string> chup = ten => { using (var b = new Bitmap(Width, Height)) { DrawToBitmap(b, new Rectangle(0, 0, Width, Height)); b.Save(Path.Combine(thuMucRa, ten)); } };
        dh.Tick += delegate
        {
            if (buoc == 0) { chup("1_luoi.png"); foreach (var m in kieu.Muc) { kieu.Dat(m.Ma); chup("1_" + m.Ma + ".png"); } kieu.Dat("ten");
                using (var bs = kieu.TaoBang()) using (var b = new Bitmap(bs.Width, bs.Height)) { bs.DrawToBitmap(b, new Rectangle(Point.Empty, bs.Size)); b.Save(Path.Combine(thuMucRa, "1_bang.png")); } var g = Game(id); if (g != null) MoChiTiet(g); buoc = 1; dh.Interval = 6000; return; }
            if (buoc == 1) { chup("2_chi_tiet.png"); cot.CuonXuong(); buoc = 2; dh.Interval = 500; return; }
            chup("3_chi_tiet_duoi.png"); dh.Stop(); Close();
        };
        Shown += delegate { if (nho) Size = MinimumSize; else WindowState = FormWindowState.Maximized; dh.Start(); };
    }

    void VeLuoi() { dangXem = null; trangCT.Visible = false; trangLuoi.Visible = true; luoi.Invalidate(); luoi.Focus(); }

    void MoChiTiet(GameInfo g)
    {
        dangXem = g; trangLuoi.Visible = false; trangCT.Visible = true; XepChiTiet();
        cot.DatGame(g);
        HienChiTiet();
    }

    void HienChiTiet()
    {
        var g = dangXem; if (g == null) return;
        var r = Kho.DocBanGhi(g.id);
        string mo = CaiDat.MoTaBanGame(g);
        lblThongSo.Text = (mo.Length > 0 ? "Dành cho game:  " + mo : "Dành cho game:  bản mới nhất lúc dịch" + (g.ngay.Length > 0 ? " (" + g.ngay + ")" : "")) +
            "\nDung lượng tải:  " + Kho.MB(g.tai.size) +
            "\n" + (r != null ? "Đã cài lúc " + r.ngay : "Người dịch:  Xóm Trọ Việt Hóa");
        // so phien ban da ghi o tren, bo cau lap lai trong mo ta
        lblMoTa.Text = g.phien_ban_game.Length == 0 ? g.mo_ta : System.Text.RegularExpressions.Regex.Replace(g.mo_ta, @"Dành cho game bản v?[\w.]*\w( \([^)]*\))?\.(\s+|$)", "").Trim();
        lblSau.Text = g.sau_khi_cai.Length > 0 ? "Sau khi cài:  " + g.sau_khi_cai : "";
        oDir.O.Text = r != null ? r.thu_muc : (Dir(g) ?? "");
        CapNhatNut(); XepChiTiet();
    }

    void CapNhatNut()
    {
        var g = dangXem; if (g == null) return;
        string t = trangThai.ContainsKey(g.id) ? trangThai[g.id] : "khong_thay";
        string nhan; Color mau; LuoiGame.NhanTT(t, out nhan, out mau);
        cot.Nhan = nhan; cot.MauNhan = mau; cot.Moi();
        string tt; Color mtt = mau;
        switch (t)
        {
            case "da_cai": tt = "Đã cài bản Việt hóa mới nhất."; string bg = CaiDat.BuildSteam(g, oDir.O.Text.Trim());
                if (bg != null && g.build_steam.Length > 0 && bg != g.build_steam) { mtt = Mau.Cam; tt = "Đã cài, nhưng bản Việt hóa này làm cho bản game khác. Có thể còn chữ lỗi."; } break;
            case "game_moi": tt = "Game đã lên bản khác từ lúc cài Việt hóa. Nếu chữ bị lỗi, bấm \"Gỡ\" và chờ Xóm Trọ cập nhật."; break;
            case "co_ban_moi": tt = "Có bản Việt hóa mới, bấm \"Cập nhật Việt hóa\"."; break;
            case "bi_ghi_de": tt = "Một phần Việt hóa đã bị game ghi đè. Bấm \"Cài lại\", launcher sẽ kiểm phiên bản trước."; break;
            case "chua": tt = g.LaTrinhCaiRieng ? "Có trên máy. Game này dùng trình cài riêng." : "Đã tìm thấy game, sẵn sàng cài."; mtt = Mau.Xanh; break;
            case "mo_coi": tt = "Game đã bị xóa nhưng còn Việt hóa sót. Bấm \"Dọn Việt hóa sót\" ở trên."; break;
            default: mtt = Mau.ChuMo; tt = dangDo ? "Đang dò game trên máy..." : oDir.O.Text.Length == 0 ? "Chưa tìm thấy game trên máy. Bấm \"Chọn thư mục...\"." : "Thư mục này không phải thư mục cài " + g.ten + "."; break;
        }
        if (g.CanLauncherMoi && t != "mo_coi") { mtt = Mau.Cam; tt = "Bản Việt hóa này cần launcher mới hơn. Hãy cập nhật launcher trước."; }
        lblTT.ForeColor = mtt; lblTT.Text = tt;
        bool ranh = !dangLam;
        if (g.LaTrinhCaiRieng) { btnCai.Text = "Mở trình cài"; btnCai.Enabled = ranh && t == "chua"; btnGo.Enabled = false; }
        else
        {
            btnCai.Text = t == "co_ban_moi" ? "Cập nhật Việt hóa" : CaiDat.DaCaiRoi(t) ? "Cài lại" : "Cài Việt hóa";
            btnCai.Enabled = ranh && (t == "chua" || CaiDat.DaCaiRoi(t));
            btnGo.Enabled = ranh && CaiDat.DaCaiRoi(t);
        }
        if (g.CanLauncherMoi) btnCai.Enabled = false;
        choiChinh = t == "da_cai" || t == "game_moi"; btnChoi.Enabled = ranh && !dangMoGame && (t == "chua" || CaiDat.DaCaiRoi(t));
        btnChoi.Text = dangMoGame ? "Đang mở..." : choiChinh ? "▶  Chơi ngay" : "▶  Chơi";
        if (btnChoi.Kieu != (choiChinh ? 1 : 0)) { btnChoi.Kieu = choiChinh ? 1 : 0; btnCai.Kieu = choiChinh ? 0 : 1; btnChoi.Font = choiChinh ? fNutLon : fNutNho; btnCai.Font = choiChinh ? fNutNho : fNutLon; }
        btnMo.Enabled = Directory.Exists(oDir.O.Text.Trim());
        btnChon.Enabled = btnTim.Enabled = btnVe.Enabled = ranh; oDir.O.ReadOnly = !ranh;
    }

    bool dangMoGame;
    void Choi()
    {
        var g = dangXem; if (g == null || dangLam || dangMoGame) return;
        string d = oDir.O.Text.Trim();
        if (CaiDat.GameDangChay(d)) { HopThoai.Mo(this, HopThoai.Tin, g.ten + " đang chạy rồi", "", new[] { "Đóng" }); return; }
        string dich = ChoiGame.Tim(g, d);
        if (dich == null)
        {
            string cho = d; try { if (Directory.GetFiles(d, "*.exe").Length == 0) cho = Path.GetDirectoryName(d.TrimEnd('\\')) ?? d; } catch { }   // thu muc khong co exe thi mo san thu muc cha
            using (var o = new OpenFileDialog { Title = "Chọn file chạy của " + g.ten + " (launcher sẽ nhớ cho lần sau)", Filter = "File chạy game (*.exe)|*.exe", InitialDirectory = cho })
            {
                if (o.ShowDialog(this) != DialogResult.OK) return;
                dich = o.FileName; ChoiGame.Nho(g.id, dich);
            }
        }
        try { ChoiGame.Mo(dich); Log("Mở game: " + dich); }
        catch (Exception e) { Log("LỖI mở game: " + e.Message); BaoHong("Chưa mở được " + g.ten, e.Message, g); return; }
        // khoa nut vai giay de khong bam mo hai lan
        dangMoGame = true; CapNhatNut(); var dh = new System.Windows.Forms.Timer { Interval = 6000 }; dh.Tick += delegate { dh.Dispose(); dangMoGame = false; CapNhatNut(); }; dh.Start();
    }

    List<GameInfo> CanCap() { return cat == null ? new List<GameInfo>() : cat.games.Where(g => !g.LaTrinhCaiRieng && !g.CanLauncherMoi && trangThai.ContainsKey(g.id) && trangThai[g.id] == "co_ban_moi").ToList(); }
    void HienCapHet()
    {
        int n = CanCap().Count; btnCapHet.Visible = n > 0 || dangCapHet;
        if (!dangCapHet) { btnCapHet.Text = "Cập nhật " + n + " bản Việt hóa"; btnCapHet.Enabled = !dangLam; }
        if (xepDau != null) xepDau();
    }
    bool dangCapHet;
    void CapHet()
    {
        if (dangLam || dangCapNhat) return; var ds = CanCap(); if (ds.Count == 0) return;
        if (HopThoai.Mo(this, HopThoai.Hoi, "Cập nhật Việt hóa cho " + ds.Count + " game?", "Tải khoảng " + Kho.MB(ds.Sum(g => g.tai.size)) + ":\n\n" + string.Join("\n", ds.Take(12).Select(g => "  •  " + g.ten)) + (ds.Count > 12 ? "\n  •  và " + (ds.Count - 12) + " game khác" : ""), new[] { "Cập nhật", "Để sau" }) != 0) return;
        var viec = ds.Select(g => new KeyValuePair<GameInfo, string>(g, (Kho.DocBanGhi(g.id) ?? new BanGhi { thu_muc = Dir(g) ?? "" }).thu_muc)).ToList();
        dangLam = dangCapHet = true; dangTai = false; CaiDat.Huy = false; btnCapHet.Enabled = false; thanh.GiaTri = 0; thanh.Visible = true; CapNhatNut(); XepChiTiet(); HienCapHet(); int dangSo = -1;
        var th = new Thread(delegate ()
        {
            List<KetQuaCap> kq = null; string loi = "";
            try { kq = CapNhatHet.Chay(viec, Log, (i, da, tong) => GuiVe(new Action(delegate
                {
                    if (!dangCapHet) return;
                    if (da < 0) { BatDauCai(); btnCapHet.Text = "Đang cài " + (i + 1) + "/" + viec.Count; return; }
                    if (i != dangSo) { dangSo = i; BatDauTai(); }
                    BaoTai(da, tong); btnCapHet.Text = CaiDat.Huy ? "Đang dừng..." : "Đang tải " + (i + 1) + "/" + viec.Count + "  •  " + (tong > 0 ? da * 100 / tong : 0) + "%";
                }))); }
            catch (Exception e) { loi = e.Message; }
            try
            {
                GuiVe(new Action(delegate
                {
                    dangLam = dangCapHet = dangTai = false; ThanhTac.Tat(this); thanh.Visible = false; thanh.GiaTri = 0; XepChiTiet(); TinhTrangThai(); Loc(); if (dangXem != null) HienChiTiet();
                    if (kq == null) { BaoHong("Chưa cập nhật được", loi, null); return; }
                    var hong = kq.Where(k => !k.Ok).ToList();
                    HopThoai.Mo(this, hong.Count > 0 ? HopThoai.Canh : HopThoai.Xong, "Đã cập nhật " + (kq.Count - hong.Count) + " / " + kq.Count + " game", hong.Count > 0 ? "Chưa cập nhật:\n" + string.Join("\n", hong.Select(k => "•  " + k.G.ten + ": " + k.LyDo)) : "Tất cả bản Việt hóa đã là bản mới nhất.", new[] { "Đóng" });
                }));
            }
            catch { }
        });
        th.IsBackground = true; th.Start();
    }

    void DoiThuMuc(string d)
    {
        var g = dangXem; if (g == null || dangLam) return;
        if (Kho.DocBanGhi(g.id) != null && trangThai[g.id] != "mo_coi") { HienChiTiet(); return; }
        if (d.Length > 0 && !TimGame.HopLe(g.dau_hieu, d))
        {
            foreach (var c in new[] { Path.GetDirectoryName(d), Path.GetDirectoryName(Path.GetDirectoryName(d) ?? "") })
                if (!string.IsNullOrEmpty(c) && TimGame.HopLe(g.dau_hieu, c)) { d = c; break; }
            try { if (!TimGame.HopLe(g.dau_hieu, d) && Directory.Exists(d)) foreach (var c in Directory.GetDirectories(d)) if (TimGame.HopLe(g.dau_hieu, c)) { d = c; break; } } catch { }
        }
        oDir.O.Text = d;
        if (TimGame.HopLe(g.dau_hieu, d)) { thuMuc[g.id] = d; Kho.LuuCaiDat(thuMuc); }
        trangThai[g.id] = CaiDat.TrangThai(g, d);
        CapNhatNut();
    }

    void ChonThuMuc()
    {
        var g = dangXem; if (g == null) return;
        using (var f = new FolderBrowserDialog { Description = "Chọn thư mục cài " + g.ten + ".\nSteam: chuột phải game > Manage > Browse local files để biết đường dẫn.", ShowNewFolderButton = false })
        {
            if (Directory.Exists(oDir.O.Text.Trim())) f.SelectedPath = oDir.O.Text.Trim();
            if (f.ShowDialog(this) == DialogResult.OK) DoiThuMuc(f.SelectedPath);
        }
    }

    void DoGame(bool tatCa)
    {
        if (cat == null || dangDo) return;
        var can = cat.games.Where(g => tatCa ? Kho.DocBanGhi(g.id) == null : trangThai[g.id] == "khong_thay").ToList();
        if (can.Count == 0) return;
        dangDo = true; CapNhatNut();
        var th = new Thread(delegate ()
        {
            Dictionary<string, string> kq = null;
            try { kq = TimGame.Tim(can, null); } catch { }
            GuiVe(new Action(delegate
            {
                dangDo = false;
                if (kq != null)
                {
                    foreach (var kv in kq) thuMuc[kv.Key] = kv.Value;
                    Kho.LuuCaiDat(thuMuc);
                    int moi = kq.Count(kv => trangThai[kv.Key] == "khong_thay");
                    TinhTrangThai();
                    if (tatCa || moi > 0) Log("Đã dò xong: thấy " + kq.Count + " game có trên máy.");
                }
                Loc(); if (dangXem != null) HienChiTiet();
            }));
        });
        th.IsBackground = true; th.Start();
    }

    // ---- tien do tai, dung chung cho cai mot game va cap nhat tat ca
    bool dangTai; DoToc toc = new DoToc();
    void BatDauTai() { dangTai = true; toc = new DoToc(); btnHuy.Enabled = btnDung.Enabled = true; btnHuy.Text = "Hủy tải"; XepChiTiet(); }
    void BatDauCai() { dangTai = false; btnDung.Enabled = false; thanh.ChayVo(); ThanhTac.ChayVo(this); XepChiTiet(); }
    void BaoTai(long da, long tong)
    {
        if (!dangLam || !dangTai || CaiDat.Huy) return;
        thanh.GiaTri = tong > 0 ? (int)(da * 100 / tong) : 0; lblDong.Text = toc.Chu(da, tong); ThanhTac.Dat(this, da, tong);
    }
    void HuyTai()
    {
        if (!dangLam || !dangTai) return; btnHuy.Enabled = btnDung.Enabled = false; lblDong.Text = "Đang dừng...";
        ThreadPool.QueueUserWorkItem(delegate { CaiDat.HuyTai(); });   // ngat ket noi co the phai cho, khong lam dung cua so
    }

    // ---- bao loi: noi ro ly do, chep san noi dung de dan len Discord
    void BaoHong(string to, string lyDo, GameInfo g)
    {
        if (lyDo.Length == 0) lyDo = "Chưa rõ lý do, chi tiết nằm trong nhật ký.";
        if (HopThoai.Mo(this, HopThoai.Canh, to, lyDo + "\n\nNếu thử lại vẫn bị, bấm “Chép báo lỗi” rồi dán vào kênh báo lỗi trên Discord.", new[] { "Chép báo lỗi và mở Discord", "Đóng" }, 1) != 0) return;
        try { Clipboard.SetDataObject(ChuBaoLoi(to, lyDo, g), true, 5, 100); }
        catch { HopThoai.Mo(this, HopThoai.Canh, "Chưa chép được", "Có chương trình khác đang giữ bộ nhớ tạm. Hãy mở “Xem nhật ký” và chép bằng tay.", new[] { "Đóng" }); return; }
        GuiDiscord("bao_loi", g);
    }
    string ChuBaoLoi(string to, string lyDo, GameInfo g)
    {
        var sb = new StringBuilder(); sb.AppendLine("**" + to + "**"); sb.AppendLine(lyDo);
        sb.AppendLine("Launcher " + Program.PHIEN_BAN + ", " + Environment.OSVersion.VersionString + (Environment.Is64BitOperatingSystem ? " 64-bit" : " 32-bit"));
        if (g != null)
        {
            var r = Kho.DocBanGhi(g.id); string d = r != null ? r.thu_muc : oDir.O.Text.Trim();
            sb.AppendLine("Bản Việt hóa " + g.ban + " (" + CaiDat.MoTaBanGame(g) + "), build Steam trên máy: " + (CaiDat.BuildSteam(g, d) ?? "không có")); sb.AppendLine("Thư mục: " + d);
        }
        // Discord chi nhan 2000 chu: lay phan cuoi nhat ky
        string dau = sb.ToString(), nk = oLog.O.Text.Trim(); if (dau.Length > 900) dau = dau.Substring(0, 900) + "\n"; int con = 1800 - dau.Length; if (nk.Length > con) nk = "..." + nk.Substring(nk.Length - con);
        return GiauTen(dau + "```\n" + nk + "\n```");
    }
    // khong de lo ten nguoi dung Windows khi dan len Discord
    static string GiauTen(string s)
    {
        string nha = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return nha.Length < 4 ? s : System.Text.RegularExpressions.Regex.Replace(s, System.Text.RegularExpressions.Regex.Escape(nha), "%USERPROFILE%", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }

    // ---- cai / go
    void Lam(bool cai)
    {
        var g = dangXem; if (g == null || dangLam || dangCapNhat) return;
        var r = Kho.DocBanGhi(g.id);
        string d = r != null ? r.thu_muc : oDir.O.Text.Trim();
        if (!TimGame.HopLe(g.dau_hieu, d) && cai) { CapNhatNut(); return; }
        if (CaiDat.GameDangChay(d)) { HopThoai.Mo(this, HopThoai.Canh, g.ten + " đang chạy", "Hãy thoát game rồi thử lại.", new[] { "Đóng" }); return; }
        if (!cai && HopThoai.Mo(this, HopThoai.Hoi, "Gỡ bản Việt hóa " + g.ten + "?", "Launcher sẽ trả các file gốc đã sao lưu về cho game.", new[] { "Gỡ Việt hóa", "Giữ lại" }) != 0) return;
        if (!CaiDat.GhiDuoc(d))
        {
            if (HopThoai.Mo(this, HopThoai.Canh, "Cần quyền quản trị", "Windows không cho ghi vào thư mục game này (thường do game nằm trong Program Files). Launcher cần mở lại với quyền quản trị, Windows sẽ hỏi bạn một lần.", new[] { "Mở lại launcher", "Để sau" }) == 0)
            {
                try { Process.Start(new ProcessStartInfo(Application.ExecutablePath, "--chon " + g.id + " " + Program.BocNhay(d)) { Verb = "runas", UseShellExecute = true }); Close(); }
                catch (Exception ex) { Log("Chưa mở được với quyền quản trị: " + ex.Message); }
            }
            return;
        }
        dangLam = true; dangTai = false; CaiDat.Huy = false; CapNhatNut();
        Log(""); Log((cai ? "=== CÀI VIỆT HÓA " : "=== GỠ VIỆT HÓA ") + g.ten.ToUpper() + " ===");
        thanh.GiaTri = 0; thanh.Visible = cai; lblDong.Text = ""; XepChiTiet();
        var th = new Thread(delegate ()
        {
            bool ok = false, huy = false; string loi = "";
            Action<string> ghi = s => { if (s.StartsWith("DỪNG: ")) loi = s.Substring(6); else if (s.StartsWith("Còn ") || s.StartsWith("Chưa ")) loi = s; Log(s); };
            try
            {
                if (cai)
                {
                    // kiem phien ban game truoc khi tai/cai: lech thi hoi nguoi choi
                    if (!g.LaTrinhCaiRieng)
                    {
                        Log("Kiểm tra phiên bản game...");
                        string canh = CaiDat.KiemPhienBan(g, d);
                        if (canh != null)
                        {
                            Log("Lệch phiên bản: " + canh);
                            bool tiep = (bool)Invoke(new Func<bool>(delegate
                            {
                                return HopThoai.Mo(this, HopThoai.Canh, "Phiên bản game khác bản Việt hóa", canh + "\n\nCài vào bản game khác có thể làm game lỗi hoặc hiện chữ sai. Launcher vẫn sao lưu file gốc nên gỡ được.",
                                    new[] { "Không cài", "Vẫn cài" }) == 1;
                            }));
                            if (!tiep) { Log("Đã hủy cài."); huy = true; throw new OperationCanceledException(); }
                        }
                        else Log("Phiên bản game khớp" + (CaiDat.MoTaBanGame(g).Length > 0 ? " (" + CaiDat.MoTaBanGame(g) + ")." : "."));
                    }
                    GuiVe(new Action(BatDauTai)); string z = CaiDat.TaiGoi(g, ghi, (da, tong) => GuiVe(new Action(delegate { BaoTai(da, tong); })));
                    CaiDat.XemHuy(); GuiVe(new Action(BatDauCai));
                    Log("Đang cài...");
                    ok = CaiDat.Cai(g, d, z, ghi);
                }
                else ok = CaiDat.Go(g.id, ghi);
            }
            catch (OperationCanceledException) { if (!huy) { huy = true; Log("Đã hủy tải, phần đã tải được giữ lại để lần sau tải tiếp."); } }
            catch (Exception e) { Log("LỖI: " + e.Message); loi = CaiDat.GiaiThich(e); }
            GuiVe(new Action(delegate
            {
                dangLam = dangTai = false; ThanhTac.Tat(this); thanh.Visible = false; thanh.GiaTri = 0; XepChiTiet();
                if (huy) { CapNhatNut(); return; }
                trangThai[g.id] = CaiDat.TrangThai(g, d); HienCapHet(); luoi.Invalidate(); if (dangXem == g) HienChiTiet();
                if (ok && cai && !g.LaTrinhCaiRieng) { if (HopThoai.Mo(this, HopThoai.Xong, "Cài xong Việt hóa " + g.ten, g.sau_khi_cai, new[] { "▶  Chơi ngay", "Đóng" }) == 0 && dangXem == g) Choi(); }
                else if (ok && !cai) HopThoai.Mo(this, HopThoai.Xong, "Đã gỡ bản Việt hóa " + g.ten, "", new[] { "Đóng" });
                else if (!ok) BaoHong(cai ? "Chưa cài được Việt hóa " + g.ten : "Chưa gỡ được Việt hóa " + g.ten, loi, g);
            }));
        });
        th.IsBackground = true; th.Start();
    }

    void DonMoCoi()
    {
        if (cat == null || dangLam) return;
        var ds = CaiDat.DanhSachMoCoi(cat);
        var thua = CaiDat.GoiThua(cat);
        long a = CaiDat.DungLuongMoCoi(ds), b = thua.Sum(x => Kho.DungLuong(x));
        if (ds.Count == 0 && b == 0) { HopThoai.Mo(this, HopThoai.Xong, "Máy sạch rồi", "Không có Việt hóa nào sót lại của game đã xóa.", new[] { "Đóng" }); return; }
        var sb = new StringBuilder();
        if (ds.Count > 0)
        {
            sb.AppendLine("Game đã bị xóa khỏi máy nhưng còn file Việt hóa và bản sao lưu (" + Kho.MB(a) + "):");
            foreach (var r in ds) sb.AppendLine("  • " + r.ten + "  (" + r.thu_muc + ")");
            sb.AppendLine();
        }
        if (b > 0) sb.AppendLine("Gói Việt hóa đã tải của game không còn cài: " + Kho.MB(b) + ".\n");
        if (HopThoai.Mo(this, HopThoai.Hoi, "Dọn Việt hóa sót?", sb.ToString().Trim(), new[] { "Xóa hết", "Giữ lại" }, 1) != 0) return;
        Log(""); Log("=== DỌN VIỆT HÓA SÓT ===");
        CaiDat.Don(ds, true, cat, Log);
        TinhTrangThai(); Loc(); if (dangXem != null) HienChiTiet();
        HopThoai.Mo(this, HopThoai.Xong, "Đã dọn xong", "", new[] { "Đóng" });
    }

    void XemNhatKy()
    {
        using (var f = new Form { Text = "Nhật ký - Xóm Trọ Việt Hóa", BackColor = Mau.NenPhu, ForeColor = Mau.Chu, StartPosition = FormStartPosition.CenterParent, ShowInTaskbar = false, MinimizeBox = false, MaximizeBox = false, Size = new Size(D(640), D(420)), Icon = Icon, Padding = new Padding(D(12)) })
        {
            f.HandleCreated += delegate { try { int v = 1; DwmSetWindowAttribute(f.Handle, 20, ref v, 4); int c = ColorTranslator.ToWin32(Mau.NenPhu); DwmSetWindowAttribute(f.Handle, 35, ref c, 4); } catch { } };
            f.Controls.Add(oLog);
            f.Shown += delegate { oLog.O.SelectionStart = oLog.O.TextLength; oLog.O.ScrollToCaret(); };
            f.ShowDialog(this);
            f.Controls.Remove(oLog);
        }
    }

    void MoThuMuc() { try { Process.Start("explorer.exe", "\"" + oDir.O.Text.Trim() + "\""); } catch { } }

    // goi ve luong giao dien tu luong khac; cua so da dong thi bo qua, khong lam vang chuong trinh
    void GuiVe(Delegate v, params object[] ts) { try { if (!IsDisposed && IsHandleCreated) BeginInvoke(v, ts); } catch (InvalidOperationException) { } }

    void Log(string s)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { GuiVe(new Action<string>(Log), s); return; }
        oLog.O.AppendText(s + Environment.NewLine);
        if (dangLam && s.Trim().Length > 0 && !s.StartsWith("===")) lblDong.Text = s.Trim();
    }

    static Image AnhNhung(string ten)
    {
        try { using (var st = Assembly.GetExecutingAssembly().GetManifestResourceStream(ten)) using (var im = Image.FromStream(st)) return new Bitmap(im); }
        catch { return null; }
    }

    public void UngHo()
    {
        using (var f = new Form { Text = "Ủng hộ Xóm Trọ Việt Hóa", Font = Font, BackColor = Mau.NenPhu, ForeColor = Mau.Chu, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(D(400), D(660)), Icon = Icon })
        {
            f.HandleCreated += delegate { try { int v = 1; DwmSetWindowAttribute(f.Handle, 20, ref v, 4); int c = ColorTranslator.ToWin32(Mau.NenPhu); DwmSetWindowAttribute(f.Handle, 35, ref c, 4); } catch { } };
            f.Controls.Add(new Label { Location = new Point(D(20), D(14)), Size = new Size(D(360), D(64)), TextAlign = ContentAlignment.MiddleCenter, Font = Mau.F(10.5f),
                Text = "Nếu bạn thấy bản Việt hóa này hay, có thể ủng hộ Xóm Trọ Việt Hóa một ly cà phê ☕. Cảm ơn bạn!" });
            var khung = new Panel { Location = new Point(D(30), D(84)), Size = new Size(D(340), D(500)), BackColor = Color.White, Padding = new Padding(D(6)) };
            khung.Controls.Add(new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = picQR.Image, BackColor = Color.White });
            f.Controls.Add(khung);
            f.Controls.Add(new Label { Location = new Point(D(20), D(590)), Size = new Size(D(360), D(20)), TextAlign = ContentAlignment.MiddleCenter, Font = Mau.F(9f), ForeColor = Mau.ChuMo, Text = "Mở app ngân hàng → Quét QR" });
            var dong = new NutBo("Đóng", 0) { Location = new Point(D(150), D(616)), Size = new Size(D(100), D(34)) }; dong.Click += delegate { f.Close(); };
            f.Controls.Add(dong);
            f.ShowDialog(this);
        }
    }

    // Moi nut gop y (de xuat, yeu cau cap nhat, bao loi) deu mo thang Discord Xom Tro, khong hoi gi.
    void GuiDiscord(string loai, GameInfo g)
    {
        string link = cat != null && cat.bao_loi.StartsWith("https://") ? cat.bao_loi : "https://discord.gg/R8jsG7nxeh";
        try { Process.Start(link); } catch { HopThoai.Mo(this, HopThoai.Canh, "Chưa mở được trình duyệt", "Link Discord của Xóm Trọ:\n" + link, new[] { "Đóng" }); }
    }
}