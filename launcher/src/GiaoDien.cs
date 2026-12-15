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
    public static void PhuKin(Graphics g, Image im, RectangleF o)
    {
        float tl = Math.Max(o.Width / im.Width, o.Height / im.Height);
        float w = o.Width / tl, h = o.Height / tl;
        g.DrawImage(im, o, new RectangleF((im.Width - w) / 2, (im.Height - h) / 2, w, h), GraphicsUnit.Pixel);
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
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

// ---------------------------------------------------------------- o nhap bo goc
public class OBo : Panel
{
    public readonly TextBox O;
    public OBo(bool nhieuDong)
    {
        DoubleBuffered = true; BackColor = Mau.Nen; Padding = new Padding(12, 8, 8, 6);
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        O = new TextBox { BorderStyle = BorderStyle.None, BackColor = Mau.The, ForeColor = Mau.Chu, Font = Mau.F(10.5f), Multiline = nhieuDong, Dock = nhieuDong ? DockStyle.Fill : DockStyle.None };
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
public class TheLoc : Control
{
    public string[] Muc = { "Tất cả", "Có trên máy", "Đã cài" };
    public int Chon; public event Action Doi; int tren = -1;
    public TheLoc() { DoubleBuffered = true; Font = Mau.F(10f, FontStyle.Bold); Cursor = Cursors.Hand; SetStyle(ControlStyles.ResizeRedraw, true); }
    RectangleF[] O(Graphics g)
    {
        var kq = new RectangleF[Muc.Length]; float x = 2, pad = Height * 0.55f;
        for (int i = 0; i < Muc.Length; i++) { float w = TextRenderer.MeasureText(Muc[i], Font).Width + pad * 2; kq[i] = new RectangleF(x, 2, w, Height - 4); x += w + 6; }
        return kq;
    }
    public int RongCan { get { using (var g = CreateGraphics()) { var o = O(g); return (int)o[o.Length - 1].Right + 4; } } }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; Mau.ChatLuong(g); g.Clear(Parent.BackColor);
        var o = O(g);
        for (int i = 0; i < o.Length; i++)
        {
            bool c = i == Chon;
            using (var p = Mau.Bo(o[i], o[i].Height / 2)) using (var b = new SolidBrush(c ? Mau.Vang : i == tren ? Mau.TheSang : Mau.The)) g.FillPath(b, p);
            TextRenderer.DrawText(g, Muc[i], Font, Rectangle.Round(o[i]), c ? Mau.GoDam : Mau.Chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
    int Tai(Point p) { using (var g = CreateGraphics()) { var o = O(g); for (int i = 0; i < o.Length; i++) if (o[i].Contains(p)) return i; } return -1; }
    protected override void OnMouseMove(MouseEventArgs e) { int t = Tai(e.Location); if (t != tren) { tren = t; Invalidate(); } }
    protected override void OnMouseLeave(EventArgs e) { tren = -1; Invalidate(); }
    protected override void OnMouseClick(MouseEventArgs e) { int t = Tai(e.Location); if (t >= 0 && t != Chon) { Chon = t; Invalidate(); if (Doi != null) Doi(); } }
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

// ---------------------------------------------------------------- luoi the game
public class LuoiGame : Control
{
    public List<GameInfo> Muc = new List<GameInfo>();
    public Func<string, string> TrangThai = id => "khong_thay";
    public Func<string, Image> AnhDoc = id => null, AnhNgang = id => null;
    public event Action<GameInfo> Mo, BamNut;
    int cuon, tren = -1, cot = 1, w, h, gap, pad, tong; bool trenNut, keo; int keoY, keoCuon0;
    readonly float tl;
    readonly Font fTen = Mau.F(10.5f, FontStyle.Bold), fPhu = Mau.F(8.8f), fNhan = Mau.F(8.3f, FontStyle.Bold), fNut = Mau.F(9.5f, FontStyle.Bold), fTo = Mau.F(13f, FontStyle.Bold);

    public LuoiGame(float tl)
    {
        this.tl = tl;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        BackColor = Mau.Nen;
    }
    int D(float x) { return (int)(x * tl); }
    public void DatMuc(List<GameInfo> m) { Muc = m; cuon = 0; BoCuc(); Invalidate(); }
    void BoCuc()
    {
        pad = D(22); gap = D(18);
        int W = Width - pad * 2 - D(8), minW = D(180);
        cot = Math.Max(1, (W + gap) / (minW + gap)); w = Math.Max(D(120), (W - gap * (cot - 1)) / cot);
        h = (int)(w * 1.5f) + D(96);
        int hang = (Muc.Count + cot - 1) / cot;
        tong = pad * 2 + hang * h + Math.Max(0, hang - 1) * gap;
        Kep();
    }
    void Kep() { cuon = Math.Max(0, Math.Min(cuon, Math.Max(0, tong - Height))); }
    protected override void OnResize(EventArgs e) { BoCuc(); base.OnResize(e); }
    Rectangle O(int i) { int r = i / cot, c = i % cot; return new Rectangle(pad + c * (w + gap), pad + r * (h + gap) - cuon, w, h); }
    Rectangle Nut(Rectangle o) { int bh = D(36); return new Rectangle(o.X, o.Bottom - bh, o.Width, bh); }
    Rectangle ThanhCuon()
    {
        if (tong <= Height) return Rectangle.Empty;
        int th = Math.Max(D(40), Height * Height / tong), y = (int)((long)(Height - th) * cuon / (tong - Height));
        return new Rectangle(Width - D(8), y, D(5), th);
    }

    public static void NhanTT(string t, out string nhan, out Color mau)
    {
        switch (t)
        {
            case "da_cai": nhan = "Đã cài"; mau = Mau.Xanh; break;
            case "co_ban_moi": nhan = "Có bản mới"; mau = Mau.Cam; break;
            case "bi_ghi_de": nhan = "Cần cài lại"; mau = Mau.Cam; break;
            case "chua": nhan = "Có trên máy"; mau = Mau.XanhDuong; break;
            case "mo_coi": nhan = "Còn Việt hóa sót"; mau = Mau.Do; break;
            default: nhan = ""; mau = Mau.ChuMo; break;
        }
    }
    public static string ChuNut(GameInfo g, string t)
    {
        // chi la nhan thong bao trang thai, khong bam duoc
        if (t == "da_cai") return "✓  Đã cài Việt hóa";
        if (t == "co_ban_moi") return "Có bản Việt hóa mới";
        if (t == "bi_ghi_de") return "Việt hóa bị ghi đè";
        if (t == "chua") return "Chưa cài Việt hóa";
        if (t == "mo_coi") return "Còn file Việt hóa sót";
        return "Chưa thấy game trên máy";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        try { Ve(e.Graphics); } catch { }
    }
    void Ve(Graphics g)
    {
        Mau.ChatLuong(g); g.Clear(BackColor); Mau.VeSao(g, ClientRectangle, 7, 2.2f, tl);
        if (Muc.Count == 0)
        {
            Mau.Chu1Dong(g, "Không có game nào khớp.", fTo, Mau.ChuMo, new RectangleF(0, D(40), Width, D(40)), StringAlignment.Center);
            return;
        }
        int anhH = (int)(w * 1.5f);
        for (int i = 0; i < Muc.Count; i++)
        {
            var o = O(i); if (o.Bottom < 0 || o.Top > Height) continue;
            var gi = Muc[i]; string t = TrangThai(gi.id); bool hv = i == tren;
            var va = new RectangleF(o.X, o.Y, o.Width, anhH);
            if (hv) va.Inflate(0, 0);
            using (var p = Mau.Bo(va, D(10)))
            {
                var clip = g.Clip; g.SetClip(p, CombineMode.Intersect);
                using (var b = new SolidBrush(Mau.The)) g.FillRectangle(b, va);
                Image doc = AnhDoc(gi.id), ngang = AnhNgang(gi.id);
                if (doc != null) Mau.PhuKin(g, doc, va);
                else if (ngang != null)
                {
                    Mau.PhuKin(g, ngang, va);
                    using (var b = new SolidBrush(Color.FromArgb(200, 13, 16, 26))) g.FillRectangle(b, va);
                    float nh = va.Width * ngang.Height / ngang.Width;
                    g.DrawImage(ngang, new RectangleF(va.X, va.Y + (va.Height - nh) / 2 - D(14), va.Width, nh));
                }
                else Mau.Chu1Dong(g, gi.ten, fTen, Mau.ChuMo, va, StringAlignment.Center);
                // lop toi duoi day + nhan trang thai
                var day = new RectangleF(va.X, va.Bottom - va.Height * 0.32f, va.Width, va.Height * 0.32f + 1);
                using (var b = new LinearGradientBrush(day, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(190, 8, 10, 18), 90f)) g.FillRectangle(b, day);
                if (hv) using (var b = new SolidBrush(Color.FromArgb(22, 255, 255, 255))) g.FillRectangle(b, va);
                g.Clip = clip;
                if (hv) using (var pn = new Pen(Mau.Vang, 2 * tl)) g.DrawPath(pn, p);
            }
            string nhan; Color mau; NhanTT(t, out nhan, out mau);
            if (nhan.Length > 0)
            {
                var sz = g.MeasureString(nhan, fNhan);
                var rb = new RectangleF(va.X + D(9), va.Y + D(9), sz.Width + D(22), D(22));
                using (var p = Mau.Bo(rb, rb.Height / 2)) using (var b = new SolidBrush(Color.FromArgb(215, 12, 15, 24))) g.FillPath(b, p);
                using (var b = new SolidBrush(mau)) g.FillEllipse(b, rb.X + D(8), rb.Y + rb.Height / 2 - D(3), D(6), D(6));
                Mau.Chu1Dong(g, nhan, fNhan, mau, new RectangleF(rb.X + D(17), rb.Y, rb.Width - D(17), rb.Height));
            }
            // ban dich o goc phai duoi anh
            string nb = gi.phien_ban_game.Length > 0 ? "v" + gi.phien_ban_game : gi.build_steam.Length > 0 ? "build " + gi.build_steam : "";
            if (nb.Length > 0) Mau.Chu1Dong(g, nb, fPhu, Color.FromArgb(220, 230, 230, 230), new RectangleF(va.X + D(10), va.Bottom - D(28), va.Width - D(20), D(22)), StringAlignment.Far);
            Mau.Chu1Dong(g, gi.ten, fTen, Mau.Chu, new RectangleF(o.X + 2, va.Bottom + D(6), o.Width - 4, D(24)));
            Mau.Chu1Dong(g, gi.the_loai, fPhu, Mau.ChuMo, new RectangleF(o.X + 2, va.Bottom + D(29), o.Width - 4, D(20)));
            // nhan trang thai (khong phai nut): nen trong, vien mong theo mau trang thai
            var rn = Nut(o);
            Color chu = mau == Mau.ChuMo ? Mau.ChuMo : mau;
            using (var p = Mau.Bo(rn, D(8)))
            {
                using (var b = new SolidBrush(Color.FromArgb(28, chu))) g.FillPath(b, p);
                using (var pn = new Pen(Color.FromArgb(110, chu), 1f * tl)) g.DrawPath(pn, p);
            }
            Mau.Chu1Dong(g, ChuNut(gi, t), fNhan, chu, rn, StringAlignment.Center);
        }
        var tc = ThanhCuon();
        if (!tc.IsEmpty) using (var p = Mau.Bo(tc, tc.Width / 2f)) using (var b = new SolidBrush(keo ? Mau.Vang : Color.FromArgb(70, 80, 110))) g.FillPath(b, p);
    }

    int Tai(Point p, out bool nut)
    {
        nut = false;
        for (int i = 0; i < Muc.Count; i++) { var o = O(i); if (o.Contains(p)) return i; }   // ca the chi mo trang chi tiet
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (keo) { int th = ThanhCuon().Height; cuon = keoCuon0 + (int)((long)(e.Y - keoY) * (tong - Height) / Math.Max(1, Height - th)); Kep(); Invalidate(); return; }
        bool n; int t = Tai(e.Location, out n);
        if (t != tren || n != trenNut) { tren = t; trenNut = n; Cursor = t >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }
    protected override void OnMouseLeave(EventArgs e) { tren = -1; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseEnter(EventArgs e) { Focus(); base.OnMouseEnter(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        var tc = ThanhCuon(); tc.Inflate(D(6), 0);
        if (!tc.IsEmpty && tc.Contains(e.Location)) { keo = true; keoY = e.Y; keoCuon0 = cuon; Capture = true; Invalidate(); }
        else if (e.Button == MouseButtons.Left) { bool n; nhanO = Tai(e.Location, out n); nhanNut = n; }
        base.OnMouseDown(e);
    }
    int nhanO = -1; bool nhanNut;   // the duoc nhan chuot xuong: chi mo khi nha chuot tren dung the do (tranh bam dup thanh tieu de lot vao)
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (keo) { keo = false; Capture = false; Invalidate(); return; }
        bool n; int t = Tai(e.Location, out n);
        bool dung = t >= 0 && t == nhanO && n == nhanNut; nhanO = -1;
        if (dung && e.Button == MouseButtons.Left) { if (n && BamNut != null) BamNut(Muc[t]); else if (Mo != null) Mo(Muc[t]); }
        base.OnMouseUp(e);
    }
    protected override void OnMouseWheel(MouseEventArgs e) { cuon -= e.Delta * D(110) / 120; Kep(); Invalidate(); base.OnMouseWheel(e); }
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
        this.tl = tl; BackColor = Mau.Nen;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
    }
    float D(float x) { return x * tl; }
    public void CuonXuong() { cuon = Math.Max(0, tong - Height); Refresh(); }
    public void DatGame(GameInfo g) { G = g; chon = 0; cuon = 0; Invalidate(); }
    public void ChonAnh(int i) { if (G != null && i >= 0 && i < G.anh_chup.Count) { chon = i; Invalidate(); } }
    void Kep() { cuon = Math.Max(0, Math.Min(cuon, Math.Max(0, tong - Height))); }

    Image Chup(int i, bool lon)
    {
        if (lon && i < G.anh_chup_lon.Count) { var im = LayAnh("L_" + G.id + "_" + i, G.anh_chup_lon[i]); if (im != null) return im; }
        return i < G.anh_chup.Count ? LayAnh("s_" + G.id + "_" + i, G.anh_chup[i]) : null;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        try { Ve(e.Graphics); } catch { }
    }
    void Ve(Graphics g)
    {
        Mau.ChatLuong(g); g.Clear(BackColor); Mau.VeSao(g, ClientRectangle, 11, 1.6f, tl);
        oAnh.Clear(); oLink.Clear();
        if (G == null) return;
        float W = Width - D(16), y = -cuon;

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

        // --- hinh anh
        if (G.anh_chup.Count > 0)
        {
            Mau.Chu1Dong(g, "Hình ảnh", fMuc, Mau.Chu, new RectangleF(0, y, W, D(30))); y += D(38);
            float mh = W * 9 / 16f; oChinh = new RectangleF(0, y, W, mh);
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
                var r = new RectangleF(huong < 0 ? D(12) : W - D(52), y + mh / 2 - D(20), D(40), D(40));
                using (var b = new SolidBrush(Color.FromArgb(160, 10, 12, 20))) g.FillEllipse(b, r);
                Mau.Chu1Dong(g, huong < 0 ? "‹" : "›", Mau.F(18f, FontStyle.Bold), Color.White, new RectangleF(r.X, r.Y - D(3), r.Width, r.Height), StringAlignment.Center);
                oAnh.Add(new KeyValuePair<RectangleF, int>(r, huong < 0 ? -2 : -3));
            }
            oAnh.Add(new KeyValuePair<RectangleF, int>(oChinh, -1));
            y += mh + D(10);
            int k = Math.Min(5, G.anh_chup.Count); float gap = D(8), tw = (W - gap * (k - 1)) / k, th = tw * 9 / 16f;
            for (int i = 0; i < G.anh_chup.Count; i++)
            {
                var r = new RectangleF((i % k) * (tw + gap), y + (i / k) * (th + gap), tw, th);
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
            y += ((G.anh_chup.Count + k - 1) / k) * (th + gap) + D(22);
        }

        // --- gioi thieu
        string gt = G.gioi_thieu.Length > 0 ? G.gioi_thieu : G.mo_ta;
        if (gt.Length > 0)
        {
            Mau.Chu1Dong(g, "Giới thiệu", fMuc, Mau.Chu, new RectangleF(0, y, W, D(30))); y += D(36);
            var sz = g.MeasureString(gt, fChu, (int)W);
            using (var b = new SolidBrush(Color.FromArgb(214, 218, 228))) g.DrawString(gt, fChu, b, new RectangleF(0, y, W, sz.Height + 4));
            y += sz.Height + D(24);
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
        tong = (int)(y + cuon); Kep();
        if (tong > Height)
        {
            int thh = Math.Max((int)D(40), Height * Height / tong), ty2 = (int)((long)(Height - thh) * cuon / Math.Max(1, tong - Height));
            using (var p = Mau.Bo(new RectangleF(Width - D(7), ty2, D(5), thh), D(2.5f))) using (var b = new SolidBrush(keo ? Mau.Vang : Color.FromArgb(70, 80, 110))) g.FillPath(b, p);
        }
    }

    protected override void OnMouseWheel(MouseEventArgs e) { cuon -= (int)(e.Delta * D(100) / 120); Kep(); Invalidate(); }
    protected override void OnMouseEnter(EventArgs e) { Focus(); base.OnMouseEnter(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (tong > Height && e.X > Width - D(14)) { keo = true; keoY = e.Y; keoCuon0 = cuon; Capture = true; }
        else if (e.Button == MouseButtons.Left) daNhan = true;
        base.OnMouseDown(e);
    }
    bool daNhan;
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (keo) { int thh = Math.Max((int)D(40), Height * Height / tong); cuon = keoCuon0 + (int)((long)(e.Y - keoY) * (tong - Height) / Math.Max(1, Height - thh)); Kep(); Invalidate(); return; }
        bool tay = oAnh.Any(kv => kv.Key.Contains(e.Location)) || oLink.Any(kv => kv.Key.Contains(e.Location));
        Cursor = tay ? Cursors.Hand : Cursors.Default;
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (keo) { keo = false; Capture = false; Invalidate(); return; }
        if (!daNhan) return; daNhan = false;
        foreach (var kv in oLink) if (kv.Key.Contains(e.Location)) { if (MoLink != null) MoLink(kv.Value); return; }
        // mui ten truoc, roi anh nho, roi anh chinh
        foreach (var kv in oAnh.OrderBy(k => k.Value == -1 ? 1 : 0))
        {
            if (!kv.Key.Contains(e.Location)) continue;
            int n = G.anh_chup.Count;
            if (kv.Value == -2) chon = (chon - 1 + n) % n;
            else if (kv.Value == -3) chon = (chon + 1) % n;
            else if (kv.Value == -1) { if (XemAnh != null) XemAnh(chon); }
            else chon = kv.Value;
            Invalidate(); return;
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

    DBPanel tren, trangLuoi, dauLuoi, trangCT; LuoiGame luoi; OBo oTim, oDir, oLog; Label lblDong, lnkNhatKy; TheLoc loc; Label lblDem, lblBao;
    CotThongTin cot; TheBo khungCai, khungQR; Label lblQR; PictureBox picQR; Label lblBanDich, lblThongSo, lblMoTa, lblTT, lblSau, lblThuMuc;
    NutBo btnVe, btnCai, btnGo, btnMo, btnChon, btnTim; ThanhTienDo thanh;
    Action xepTren, xepDau; DBPanel thanhMoi; Label lblMoi;
    readonly Image logoAnh = AnhNhung("logo.png"); int bienPhai; Label lnkYeuCau, lnkBaoLoi;

    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int s);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, string l);

    public MainForm(string chon, string dir)
    {
        chonSau = chon; dirSau = dir;
        Text = "Xóm Trọ Việt Hóa";
        Font = Mau.F(10f); BackColor = Mau.Nen; ForeColor = Mau.Chu;
        AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96f, 96f);
        using (var gr = CreateGraphics()) tl = gr.DpiX / 96f;
        var man = Screen.FromPoint(Cursor.Position).WorkingArea;
        Size = new Size(Math.Min((int)(1400 * tl), man.Width * 9 / 10), Math.Min((int)(900 * tl), man.Height * 9 / 10));
        MinimumSize = new Size((int)(980 * tl), (int)(680 * tl)); StartPosition = FormStartPosition.CenterScreen;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        DoubleBuffered = true;

        // --- thanh tren
        tren = new DBPanel { Dock = DockStyle.Top, Height = 76, BackColor = Mau.NenPhu };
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
                    string phu = "✦  Việt hóa game miễn phí  ✦";
                    var s2 = TextRenderer.MeasureText(phu, f2);
                    TextRenderer.DrawText(g, phu, f2, new Point((int)(bien.X + (bien.Width - s2.Width) / 2), (int)bien.Bottom + D(4)), Color.FromArgb(232, 206, 150));
                }
                bienPhai = (int)bien.Right;
            }
            // vien duoi mau go
            using (var b = new SolidBrush(Mau.GoToi)) g.FillRectangle(b, 0, tren.Height - D(3), tren.Width, D(3));
            using (var b = new SolidBrush(Color.FromArgb(90, Mau.Vang))) g.FillRectangle(b, 0, tren.Height - D(3), tren.Width, 1);
        };
        oTim = new OBo(false) { Size = new Size(340, 40), BackColor = Mau.NenPhu };
        oTim.O.TextChanged += delegate { Loc(); };
        tren.Controls.Add(oTim);
        var bLoi = new NutBo("Báo lỗi", 0) { Size = new Size(92, 38) }; bLoi.Click += delegate { GuiDiscord("bao_loi", null); };
        var bDon = new NutBo("Dọn Việt hóa sót", 0) { Size = new Size(150, 38) }; bDon.Click += delegate { DonMoCoi(); };
        var bCapNhat = new NutBo("⟳  Yêu cầu cập nhật", 0) { Size = new Size(170, 38) }; bCapNhat.Click += delegate { GuiDiscord("cap_nhat", null); };
        var bDeXuat = new NutBo("✚  Đề xuất game", 1) { Size = new Size(150, 38) }; bDeXuat.Click += delegate { GuiDiscord("de_xuat", null); };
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
        dauLuoi = new DBPanel { Dock = DockStyle.Top, Height = 64, BackColor = Mau.Nen };
        dauLuoi.Paint += delegate (object s, PaintEventArgs e) { Mau.VeSao(e.Graphics, dauLuoi.ClientRectangle, 5, 2.2f, tl); };
        var lblThuVien = new Label { Text = "Thư viện Việt hóa", AutoSize = true, Location = new Point(22, 18), Font = Mau.F(16f, FontStyle.Bold), ForeColor = Mau.Chu, BackColor = Color.Transparent };
        lblDem = new Label { AutoSize = true, Font = Mau.F(10f), ForeColor = Mau.ChuMo, BackColor = Color.Transparent };
        lblBao = new Label { AutoSize = true, Font = Mau.F(9.5f, FontStyle.Bold), ForeColor = Mau.Do, Cursor = Cursors.Hand, Visible = false, BackColor = Color.Transparent };
        lblBao.Click += delegate { DonMoCoi(); };
        loc = new TheLoc { Height = 34 }; loc.Doi += delegate { Loc(); };
        dauLuoi.Controls.Add(lblThuVien); dauLuoi.Controls.Add(lblDem); dauLuoi.Controls.Add(lblBao); dauLuoi.Controls.Add(loc);
        xepDau = delegate
        {
            lblDem.Location = new Point(lblThuVien.Right + 10, lblThuVien.Top + 10);
            lblBao.Location = new Point(lblDem.Right + 18, lblDem.Top);
            loc.Width = loc.RongCan; loc.Location = new Point(dauLuoi.ClientSize.Width - loc.Width - 26, 16);
        };
        dauLuoi.Resize += delegate { xepDau(); };
        luoi = new LuoiGame(tl) { Dock = DockStyle.Fill };
        luoi.TrangThai = id => trangThai.ContainsKey(id) ? trangThai[id] : "khong_thay";
        luoi.AnhDoc = id => { var g = Game(id); return g == null ? null : LayAnh("doc_" + id, g.anh_doc); };
        luoi.AnhNgang = id => { var g = Game(id); return g == null ? null : LayAnh("ngang_" + id, g.anh); };
        luoi.Mo += g => MoChiTiet(g);
        luoi.BamNut += g =>
        {
            string t = trangThai.ContainsKey(g.id) ? trangThai[g.id] : "";
            MoChiTiet(g);
            if (t == "chua" || t == "co_ban_moi" || t == "bi_ghi_de") Lam(true);
            else if (t == "mo_coi") DonMoCoi();
        };
        trangLuoi.Controls.Add(luoi); trangLuoi.Controls.Add(dauLuoi);

        // --- trang chi tiet: trai = thong tin game, phai = cai Viet hoa
        trangCT = new DBPanel { Dock = DockStyle.Fill, BackColor = Mau.Nen, Visible = false };
        trangCT.Paint += delegate (object s, PaintEventArgs e) { Mau.VeSao(e.Graphics, trangCT.ClientRectangle, 9, 1.6f, tl); };
        btnVe = new NutBo("←  Thư viện", 0) { Size = new Size(130, 36) }; btnVe.Click += delegate { VeLuoi(); };
        cot = new CotThongTin(tl);
        cot.LayAnh = LayAnh;
        cot.XemAnh += i => { using (var f = new XemAnhForm(dangXem, i, LayAnh)) f.ShowDialog(this); };
        cot.MoLink += u => { try { if (u.StartsWith("http")) Process.Start(u); } catch { } };
        khungCai = new TheBo();
        lblBanDich = new Label { Text = "Bản Việt hóa", AutoSize = true, Font = Mau.F(14f, FontStyle.Bold), ForeColor = Mau.Vang, BackColor = Mau.NenPhu };
        lblThongSo = new Label { AutoSize = false, Font = Mau.F(10f), ForeColor = Mau.Chu, BackColor = Mau.NenPhu };
        lblMoTa = new Label { AutoSize = false, Font = Mau.F(9.5f), ForeColor = Mau.ChuMo, BackColor = Mau.NenPhu };
        lblThuMuc = new Label { Text = "Thư mục game", AutoSize = true, Font = Mau.F(10f, FontStyle.Bold), ForeColor = Mau.ChuMo, BackColor = Mau.NenPhu };
        oDir = new OBo(false) { Height = 40 };
        oDir.O.Leave += delegate { DoiThuMuc(oDir.O.Text.Trim()); };
        oDir.O.KeyDown += delegate (object s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { DoiThuMuc(oDir.O.Text.Trim()); e.SuppressKeyPress = true; } };
        btnChon = new NutBo("Chọn thư mục...", 0) { Height = 36 }; btnChon.Click += delegate { ChonThuMuc(); };
        btnTim = new NutBo("Tự tìm lại", 0) { Height = 36 }; btnTim.Click += delegate { DoGame(true); };
        lblTT = new Label { AutoSize = false, Font = Mau.F(10f, FontStyle.Bold), BackColor = Mau.NenPhu };
        btnCai = new NutBo("Cài Việt hóa", 1) { Height = 52, Font = Mau.F(12.5f, FontStyle.Bold) }; btnCai.Click += delegate { Lam(true); };
        btnGo = new NutBo("Gỡ Việt hóa", 2) { Height = 40 }; btnGo.Click += delegate { Lam(false); };
        btnMo = new NutBo("Mở thư mục game", 0) { Height = 40 }; btnMo.Click += delegate { MoThuMuc(); };
        thanh = new ThanhTienDo { Height = 8, Visible = false };
        lblSau = new Label { AutoSize = false, ForeColor = Mau.Vang, Font = Mau.F(9.5f), BackColor = Mau.NenPhu };
        oLog = new OBo(true) { BackColor = Mau.NenPhu, Dock = DockStyle.Fill };
        lblDong = new Label { AutoSize = false, Font = Mau.F(9.5f), ForeColor = Mau.ChuMo, BackColor = Mau.NenPhu, AutoEllipsis = true };
        lnkNhatKy = new Label { Text = "Xem nhật ký", AutoSize = true, Font = Mau.F(9f), ForeColor = Mau.XanhDuong, BackColor = Mau.NenPhu, Cursor = Cursors.Hand };
        lnkNhatKy.Click += delegate { XemNhatKy(); };
        lnkYeuCau = new Label { Text = "⟳ Yêu cầu cập nhật", AutoSize = true, Font = Mau.F(9f), ForeColor = Mau.Vang, BackColor = Mau.NenPhu, Cursor = Cursors.Hand };
        lnkYeuCau.Click += delegate { GuiDiscord("cap_nhat", dangXem); };
        lnkBaoLoi = new Label { Text = "Báo lỗi game này", AutoSize = true, Font = Mau.F(9f), ForeColor = Color.FromArgb(244, 130, 104), BackColor = Mau.NenPhu, Cursor = Cursors.Hand };
        lnkBaoLoi.Click += delegate { GuiDiscord("bao_loi", dangXem); };
        foreach (Control c in new Control[] { lblBanDich, lblThongSo, lblMoTa, lblThuMuc, oDir, btnChon, btnTim, lblTT, btnCai, btnGo, btnMo, thanh, lblDong, lblSau, lnkNhatKy, lnkYeuCau, lnkBaoLoi }) khungCai.Controls.Add(c);
        // the ung ho: QR ngan hang, lap cho trong duoi khung cai
        khungQR = new TheBo();
        lblQR = new Label { AutoSize = false, Font = Mau.F(10f), ForeColor = Mau.Chu, BackColor = Mau.NenPhu, TextAlign = ContentAlignment.MiddleCenter,
            Text = "☕  Thấy bản Việt hóa hay? Ủng hộ Xóm Trọ một ly cà phê nhé. Cảm ơn bạn!" };
        picQR = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, Image = AnhNhung("qr.png"), BackColor = Color.White, Padding = new Padding(6), Cursor = Cursors.Hand };
        picQR.Click += delegate { UngHo(); };
        khungQR.Controls.Add(lblQR); khungQR.Controls.Add(picQR);
        trangCT.Controls.Add(btnVe); trangCT.Controls.Add(cot); trangCT.Controls.Add(khungCai); trangCT.Controls.Add(khungQR);
        trangCT.Resize += delegate { XepChiTiet(); };

        // dai bao co launcher ban moi (an, chi hien khi catalog ghi ban moi hon)
        thanhMoi = new DBPanel { Dock = DockStyle.Top, Height = 38, BackColor = Mau.Vang, Visible = false, Cursor = Cursors.Hand };
        lblMoi = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = Mau.F(10.5f, FontStyle.Bold), ForeColor = Mau.GoDam, BackColor = Color.Transparent, Cursor = Cursors.Hand };
        thanhMoi.Controls.Add(lblMoi);
        EventHandler moTai = delegate { try { if (cat != null && cat.launcher_url.StartsWith("https://")) Process.Start(cat.launcher_url); } catch { } };
        thanhMoi.Click += moTai; lblMoi.Click += moTai;
        Controls.Add(trangCT); Controls.Add(trangLuoi); Controls.Add(thanhMoi); Controls.Add(tren);
        try { SendMessage(oTim.O.Handle, 0x1501, (IntPtr)1, "Tìm game..."); } catch { }
    }

    int D(float x) { return (int)(x * tl); }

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
        lblTT.SetBounds(x, y, cw, D(42)); y = lblTT.Bottom + D(6);
        btnCai.SetBounds(x, y, cw, D(52)); y = btnCai.Bottom + D(8);
        btnGo.SetBounds(x, y, nua, D(40)); btnMo.SetBounds(x + nua + k, y, cw - nua - k, D(40)); y = btnGo.Bottom + D(10);
        if (dangLam)
        {
            thanh.SetBounds(x, y, cw, D(8)); y = thanh.Bottom + D(6);
            lblDong.SetBounds(x, y, cw, D(22)); y = lblDong.Bottom + D(6);
        }
        lblDong.Visible = dangLam;
        lblSau.Visible = lblSau.Text.Length > 0;
        if (lblSau.Visible)
        {
            var sz = TextRenderer.MeasureText(lblSau.Text, lblSau.Font, new Size(cw, 1000), TextFormatFlags.WordBreak);
            lblSau.SetBounds(x, y, cw, sz.Height + D(2)); y = lblSau.Bottom + D(10);
        }
        lnkYeuCau.Location = new Point(x, y); lnkBaoLoi.Location = new Point(lnkYeuCau.Right + D(14), y);
        // hep: "Xem nhat ky" xuong dong rieng, khong de len link khac
        if (lnkBaoLoi.Right + D(12) > x + cw - lnkNhatKy.Width) { y = lnkBaoLoi.Bottom + D(6); }
        lnkNhatKy.Location = new Point(x + cw - lnkNhatKy.Width, y); y = lnkNhatKy.Bottom + D(16);
        // thap: an dong mo ta ban dich de khung khong tran
        if (y > H - top - D(16) && !anMoTa && lblMoTa.Height > 0) { XepChiTiet(true); return; }
        khungCai.Height = Math.Min(y, H - top - D(16));
        // the QR: chi hien khi con du cho
        int qy = khungCai.Bottom + D(14), con = H - qy - D(16), ht = D(46);
        float tlqr = picQR.Image != null ? (float)picQR.Image.Height / picQR.Image.Width : 1f;   // anh QR co the doc
        int qh = Math.Min(con - ht - D(44), (int)(Math.Min(cw, D(300)) * tlqr)), qw = (int)(qh / tlqr);
        khungQR.Visible = qw >= D(120);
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
        Log("Chào bạn! Launcher sẽ sao lưu file gốc của game trước khi cài, gỡ lúc nào cũng được.");
        try { cat = Kho.DocCatalog(Log); }
        catch (Exception ex) { Log("LỖI: " + ex.Message); MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        thuMuc = Kho.DocCaiDat();
        foreach (var r in Kho.MoiBanGhi()) if (!thuMuc.ContainsKey(r.id) || !TimGame.HopLe(r.dau_hieu, thuMuc[r.id])) thuMuc[r.id] = r.thu_muc;
        if (chonSau != null && dirSau != null) thuMuc[chonSau] = dirSau;
        TinhTrangThai(); Loc();
        try
        {
            Version moi, cu = new Version(Program.PHIEN_BAN);
            if (Version.TryParse(cat.launcher_ban, out moi) && moi > cu)
            {
                lblMoi.Text = "✦  Đã có launcher bản " + cat.launcher_ban + " (bạn đang dùng " + Program.PHIEN_BAN + "). Bấm vào đây để tải bản mới.  ✦";
                thanhMoi.Visible = true;
            }
        }
        catch { }
        if (chonSau != null) { var g = Game(chonSau); if (g != null) MoChiTiet(g); }
        DoGame(false);
    }
    void XepTren() { if (xepTren != null) xepTren(); if (xepDau != null) xepDau(); }
    GameInfo Game(string id) { return cat == null ? null : cat.games.FirstOrDefault(x => x.id == id); }

    // ---- anh: lay tu bo nho, khong co thi tai ngam (luu vao anh\) roi ve lai
    Image LayAnh(string khoa, string url)
    {
        Image im;
        if (anh.TryGetValue(khoa, out im)) return im;
        if (string.IsNullOrEmpty(url) || dangTaiAnh.Contains(khoa)) return null;
        dangTaiAnh.Add(khoa);
        ThreadPool.QueueUserWorkItem(delegate
        {
            string f = Path.Combine(Kho.Anh, khoa + ".jpg");
            Image kq = null;
            try
            {
                if (!File.Exists(f) || new FileInfo(f).Length == 0)
                    using (var wc = new WebClient()) { wc.Headers[HttpRequestHeader.UserAgent] = "XomTroVietHoa-Launcher/" + Program.PHIEN_BAN; wc.DownloadFile(url, f + ".tmp"); File.Copy(f + ".tmp", f, true); File.Delete(f + ".tmp"); }
                using (var st = File.OpenRead(f)) using (var a = Image.FromStream(st)) kq = new Bitmap(a);
            }
            catch { }
            try { BeginInvoke(new Action(delegate { if (kq != null) anh[khoa] = kq; luoi.Invalidate(); cot.Invalidate(); foreach (Form o in Application.OpenForms) if (o is XemAnhForm) o.Invalidate(); })); } catch { }
        });
        return null;
    }

    // ---- danh sach
    void TinhTrangThai()
    {
        foreach (var g in cat.games) trangThai[g.id] = CaiDat.TrangThai(g, Dir(g));
        int moCoi = trangThai.Values.Count(v => v == "mo_coi");
        lblBao.Text = moCoi > 0 ? "● " + moCoi + " game đã xóa còn Việt hóa sót, bấm để dọn" : ""; lblBao.Visible = moCoi > 0;
    }
    string Dir(GameInfo g) { string d; return thuMuc != null && thuMuc.TryGetValue(g.id, out d) ? d : null; }

    static string BoDau(string s)
    {
        var n = s.Normalize(NormalizationForm.FormD); var sb = new StringBuilder();
        foreach (var c in n) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        return sb.ToString().Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
    }

    void Loc()
    {
        if (cat == null) return;
        string q = BoDau(oTim.O.Text.Trim());
        var ds = cat.games.Where(g =>
        {
            if (q.Length > 0 && !BoDau(g.ten + " " + g.the_loai + " " + g.the_loai_steam).Contains(q)) return false;
            string t = trangThai.ContainsKey(g.id) ? trangThai[g.id] : "khong_thay";
            if (loc.Chon == 1) return t != "khong_thay" && t != "mo_coi";
            if (loc.Chon == 2) return t == "da_cai" || t == "co_ban_moi" || t == "bi_ghi_de";
            return true;
        }).ToList();
        ds = ds.OrderBy(g => { string t = trangThai.ContainsKey(g.id) ? trangThai[g.id] : ""; return t == "khong_thay" ? 1 : 0; }).ThenBy(g => g.ten, StringComparer.OrdinalIgnoreCase).ToList();
        luoi.DatMuc(ds);
        lblDem.Text = ds.Count + " / " + cat.games.Count + " game";
        XepTren();
        if (q.Length > 0 && trangCT.Visible) VeLuoi();
    }

    // che do thu: tu chup luoi + trang chi tiet ra file anh roi dong
    public void ChupThu(string id, string thuMucRa, bool nho = false)
    {
        var dh = new System.Windows.Forms.Timer { Interval = 7000 };
        int buoc = 0;
        Action<string> chup = ten => { using (var b = new Bitmap(Width, Height)) { DrawToBitmap(b, new Rectangle(0, 0, Width, Height)); b.Save(Path.Combine(thuMucRa, ten)); } };
        dh.Tick += delegate
        {
            if (buoc == 0) { chup("1_luoi.png"); var g = Game(id); if (g != null) MoChiTiet(g); buoc = 1; dh.Interval = 6000; return; }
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
            "\n" + (r != null ? "Đã cài lúc " + r.ngay : "Nhóm dịch:  Xóm Trọ Việt Hóa");
        lblMoTa.Text = g.mo_ta;
        lblSau.Text = g.sau_khi_cai.Length > 0 ? "Sau khi cài:  " + g.sau_khi_cai : "";
        oDir.O.Text = r != null ? r.thu_muc : (Dir(g) ?? "");
        CapNhatNut(); XepChiTiet();
    }

    void CapNhatNut()
    {
        var g = dangXem; if (g == null) return;
        string t = trangThai.ContainsKey(g.id) ? trangThai[g.id] : "khong_thay";
        string nhan; Color mau; LuoiGame.NhanTT(t, out nhan, out mau);
        cot.Nhan = nhan; cot.MauNhan = mau; cot.Invalidate();
        string tt; Color mtt = mau;
        switch (t)
        {
            case "da_cai": tt = "Đã cài bản Việt hóa mới nhất."; break;
            case "co_ban_moi": tt = "Có bản Việt hóa mới, bấm \"Cập nhật Việt hóa\"."; break;
            case "bi_ghi_de": tt = "Game vừa cập nhật nên một phần Việt hóa bị ghi đè, bấm \"Cài lại\"."; break;
            case "chua": tt = g.LaTrinhCaiRieng ? "Có trên máy. Game này dùng trình cài riêng." : "Đã tìm thấy game, sẵn sàng cài."; mtt = Mau.Xanh; break;
            case "mo_coi": tt = "Game đã bị xóa nhưng còn Việt hóa sót. Bấm \"Dọn Việt hóa sót\" ở trên."; break;
            default: mtt = Mau.ChuMo; tt = dangDo ? "Đang dò game trên máy..." : oDir.O.Text.Length == 0 ? "Chưa tìm thấy game trên máy. Bấm \"Chọn thư mục...\"." : "Thư mục này không phải thư mục cài " + g.ten + "."; break;
        }
        lblTT.ForeColor = mtt; lblTT.Text = tt;
        bool ranh = !dangLam;
        if (g.LaTrinhCaiRieng) { btnCai.Text = "Mở trình cài"; btnCai.Enabled = ranh && t == "chua"; btnGo.Enabled = false; }
        else
        {
            btnCai.Text = t == "co_ban_moi" ? "Cập nhật Việt hóa" : (t == "da_cai" || t == "bi_ghi_de") ? "Cài lại" : "Cài Việt hóa";
            btnCai.Enabled = ranh && (t == "chua" || t == "da_cai" || t == "co_ban_moi" || t == "bi_ghi_de");
            btnGo.Enabled = ranh && (t == "da_cai" || t == "co_ban_moi" || t == "bi_ghi_de");
        }
        btnMo.Enabled = Directory.Exists(oDir.O.Text.Trim());
        btnChon.Enabled = btnTim.Enabled = btnVe.Enabled = ranh; oDir.O.ReadOnly = !ranh;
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
            BeginInvoke(new Action(delegate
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

    // ---- cai / go
    void Lam(bool cai)
    {
        var g = dangXem; if (g == null || dangLam) return;
        var r = Kho.DocBanGhi(g.id);
        string d = r != null ? r.thu_muc : oDir.O.Text.Trim();
        if (!TimGame.HopLe(g.dau_hieu, d) && cai) { CapNhatNut(); return; }
        if (CaiDat.GameDangChay(d)) { MessageBox.Show(g.ten + " đang chạy. Hãy thoát game rồi thử lại.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!cai && MessageBox.Show("Gỡ bản Việt hóa " + g.ten + " và trả game về bản gốc?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        if (!GhiDuoc(d))
        {
            if (MessageBox.Show("Không có quyền ghi vào thư mục game (thường do game nằm trong Program Files).\nMở lại launcher với quyền quản trị (Administrator)?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo(Application.ExecutablePath, "--chon " + g.id + " \"" + d + "\"") { Verb = "runas", UseShellExecute = true }); Close(); } catch { }
            }
            return;
        }
        dangLam = true; CapNhatNut(); UseWaitCursor = true;
        Log(""); Log((cai ? "=== CÀI VIỆT HÓA " : "=== GỠ VIỆT HÓA ") + g.ten.ToUpper() + " ===");
        thanh.GiaTri = 0; thanh.Visible = cai; lblDong.Text = ""; XepChiTiet();
        var th = new Thread(delegate ()
        {
            bool ok = false, huy = false;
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
                                return MessageBox.Show(this, canh + "\n\nCài vào bản game khác có thể làm game lỗi hoặc hiện chữ sai. Launcher vẫn sao lưu file gốc nên gỡ được.\n\nVẫn cài?",
                                    "Phiên bản game khác bản Việt hóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
                            }));
                            if (!tiep) { Log("Đã hủy cài."); huy = true; throw new OperationCanceledException(); }
                        }
                        else Log("Phiên bản game khớp" + (CaiDat.MoTaBanGame(g).Length > 0 ? " (" + CaiDat.MoTaBanGame(g) + ")." : "."));
                    }
                    string z = CaiDat.TaiGoi(g, Log, (da, tong) => BeginInvoke(new Action(delegate { thanh.GiaTri = tong > 0 ? (int)(da * 100 / tong) : 0; })));
                    BeginInvoke(new Action(delegate { thanh.ChayVo(); }));
                    Log("Đang cài...");
                    ok = CaiDat.Cai(g, d, z, Log);
                }
                else ok = CaiDat.Go(g.id, Log);
            }
            catch (OperationCanceledException) { }
            catch (Exception e) { Log("LỖI: " + e.Message); }
            BeginInvoke(new Action(delegate
            {
                dangLam = false; UseWaitCursor = false; thanh.Visible = false; thanh.GiaTri = 0; XepChiTiet();
                if (huy) { CapNhatNut(); return; }
                trangThai[g.id] = CaiDat.TrangThai(g, d); luoi.Invalidate(); if (dangXem == g) HienChiTiet();
                if (ok && cai && !g.LaTrinhCaiRieng) MessageBox.Show("Cài xong!\n\n" + g.sau_khi_cai, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                else if (ok && !cai) MessageBox.Show("Đã gỡ bản Việt hóa " + g.ten + ".", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                else if (!ok) MessageBox.Show("Chưa xong, xem chi tiết trong khung nhật ký.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        if (ds.Count == 0 && b == 0) { MessageBox.Show("Máy sạch rồi: không có Việt hóa nào sót lại của game đã xóa.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        var sb = new StringBuilder();
        if (ds.Count > 0)
        {
            sb.AppendLine("Game đã bị xóa khỏi máy nhưng còn file Việt hóa và bản sao lưu (" + Kho.MB(a) + "):");
            foreach (var r in ds) sb.AppendLine("  • " + r.ten + "  (" + r.thu_muc + ")");
            sb.AppendLine();
        }
        if (b > 0) sb.AppendLine("Gói Việt hóa đã tải của game không còn cài: " + Kho.MB(b) + ".\n");
        sb.Append("Xóa hết những thứ trên?");
        if (MessageBox.Show(sb.ToString(), "Dọn Việt hóa sót", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        Log(""); Log("=== DỌN VIỆT HÓA SÓT ===");
        CaiDat.Don(ds, true, cat, Log);
        TinhTrangThai(); Loc(); if (dangXem != null) HienChiTiet();
        MessageBox.Show("Đã dọn xong.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    static bool GhiDuoc(string d)
    {
        try { string f = Path.Combine(d, "_xomtro_thu_ghi.tmp"); File.WriteAllText(f, "x"); File.Delete(f); return true; }
        catch (UnauthorizedAccessException) { return false; }
        catch { return true; }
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

    void Log(string s)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(new Action<string>(Log), s); return; }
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
        using (var f = new Form { Text = "Ủng hộ Xóm Trọ Việt Hóa", Font = Font, BackColor = Mau.NenPhu, ForeColor = Mau.Chu, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, AutoScaleMode = AutoScaleMode.Dpi, AutoScaleDimensions = new SizeF(96f, 96f), ClientSize = new Size(400, 660), Icon = Icon })
        {
            f.HandleCreated += delegate { try { int v = 1; DwmSetWindowAttribute(f.Handle, 20, ref v, 4); int c = ColorTranslator.ToWin32(Mau.NenPhu); DwmSetWindowAttribute(f.Handle, 35, ref c, 4); } catch { } };
            f.Controls.Add(new Label { Location = new Point(20, 14), Size = new Size(360, 64), TextAlign = ContentAlignment.MiddleCenter, Font = Mau.F(10.5f),
                Text = "Nếu bạn thấy bản Việt hóa này hay, có thể ủng hộ Xóm Trọ Việt Hóa một ly cà phê ☕. Cảm ơn bạn!" });
            var khung = new Panel { Location = new Point(30, 84), Size = new Size(340, 500), BackColor = Color.White, Padding = new Padding(6) };
            khung.Controls.Add(new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = AnhNhung("qr.png"), BackColor = Color.White });
            f.Controls.Add(khung);
            f.Controls.Add(new Label { Location = new Point(20, 590), Size = new Size(360, 20), TextAlign = ContentAlignment.MiddleCenter, Font = Mau.F(9f), ForeColor = Mau.ChuMo, Text = "Mở app ngân hàng → Quét QR" });
            var dong = new NutBo("Đóng", 0) { Location = new Point(150, 616), Size = new Size(100, 34) }; dong.Click += delegate { f.Close(); };
            f.Controls.Add(dong);
            f.ShowDialog(this);
        }
    }

    // Moi nut gop y (de xuat, yeu cau cap nhat, bao loi) deu mo thang Discord Xom Tro, khong hoi gi.
    void GuiDiscord(string loai, GameInfo g)
    {
        string link = cat != null && cat.bao_loi.StartsWith("https://") ? cat.bao_loi : "https://discord.gg/R8jsG7nxeh";
        try { Process.Start(link); } catch { MessageBox.Show("Không mở được trình duyệt. Link Discord:\n" + link, Text); }
    }
}