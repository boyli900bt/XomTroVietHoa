// Xom Tro Viet Hoa - Launcher tai va cai Viet hoa (WinForms, .NET Framework 4.x, C# 5).
// Danh sach game doc tu catalog.json (tren mang, hoac file catalog.json dat canh exe de thu).
// Moi du lieu cua launcher nam o %LOCALAPPDATA%\XomTroVietHoa:
//   catalog.json (ban luu), cai_dat.json (thu muc game da chon), anh\, tai\<id>\ (goi zip da tai = ban luu Viet hoa),
//   sao_luu\<id>\ (file goc cua game truoc khi cai), da_cai\<id>.json (ghi lai moi file da dung toi de go cho sach).
// Bien dich: build.py
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Xóm Trọ Việt Hóa - Launcher")]
[assembly: AssemblyProduct("Xóm Trọ Việt Hóa")]
[assembly: AssemblyDescription("Tải và cài bản Việt hóa game của Xóm Trọ Việt Hóa")]
[assembly: AssemblyCompany("Xóm Trọ Việt Hóa")]
[assembly: AssemblyCopyright("© 2026 Xóm Trọ Việt Hóa")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]
[assembly: AssemblyInformationalVersion("1.1.0")]
[assembly: System.Runtime.InteropServices.ComVisible(false)]

public static class Program
{
    public const string PHIEN_BAN = "1.1.0";
    // Link catalog tren mang. De trong thi chi dung catalog.json canh exe hoac ban da luu.
    // Dia chi thu hai (trang web cua Xom Tro) de phong khi mang chan GitHub raw.
    public static string[] CATALOG_URLS = { "https://raw.githubusercontent.com/boyli900bt/XomTroVietHoa/main/catalog.json", "https://xomtroviethoa.com/catalog.json" };
    // Ma QR ung ho tai tu mang, khong nhung vao exe. Ma SHA256 ghi cung o day: anh khac ma nay thi launcher khong hien.
    public const string QR_URL = "https://raw.githubusercontent.com/boyli900bt/XomTroVietHoa/main/launcher/anh/qr.png";
    public const string QR_SHA256 = "408c873600cfac57df435bc358f88f54cb22bf0d7a4102f5d37725197e928400";

    [STAThread]
    public static void Main(string[] args)
    {
        try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch { }
        ServicePointManager.DefaultConnectionLimit = 8;   // mac dinh chi 2 ket noi moi may chu, anh tai rat cham
        try { SetProcessDPIAware(); } catch { }
        if (args.Length >= 1 && args[0] == "--thu") { ThuKhongGiaoDien(args); return; }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += delegate (object s, ThreadExceptionEventArgs e) { BaoLoi(e.Exception); };
        AppDomain.CurrentDomain.UnhandledException += delegate (object s, UnhandledExceptionEventArgs e) { BaoLoi(e.ExceptionObject as Exception); };
        string chon = null, dir = null;
        if (args.Length >= 3 && args[0] == "--chon") { chon = args[1]; dir = args[2]; }
        if (args.Length >= 3 && args[0] == "--chup") { var mf = new MainForm(null, null); mf.ChupThu(args[1], args[2], args.Length > 3 && args[3] == "nho"); Application.Run(mf); return; }
        if (args.Length >= 1 && args[0] == "--sau-cap-nhat") MainForm.SauCapNhat = true;
        // mo lan thu hai thi dua cua so dang mo len, khong chay song song (tranh hai ben cung cai mot game)
        bool dau = true; Mutex khoa = null;
        if (args.Length == 0) { khoa = new Mutex(true, "Local\\XomTroVietHoa_mot_cua_so", out dau); if (!dau && DuaLen()) return; }
        Application.Run(new MainForm(chon, dir)); GC.KeepAlive(khoa);
    }

    // Boc tham so dong lenh; duong dan ket thuc bang dau gach cheo nguoc phai nhan doi so dau do, khong thi dau nhay bi nuot mat.
    public static string BocNhay(string s) { return "\"" + s + new string('\\', s.Length - s.TrimEnd('\\').Length) + "\""; }

    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    static bool DuaLen()
    {
        using (var toi = Process.GetCurrentProcess())
            foreach (var p in Process.GetProcessesByName(toi.ProcessName))
                try { if (p.Id != toi.Id && p.SessionId == toi.SessionId && p.MainWindowHandle != IntPtr.Zero) { if (IsIconic(p.MainWindowHandle)) ShowWindow(p.MainWindowHandle, 9); SetForegroundWindow(p.MainWindowHandle); return true; } } catch { }
        return false;   // khong thay cua so nao thi cu mo binh thuong
    }
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    static void BaoLoi(Exception e)
    {
        try { Directory.CreateDirectory(Kho.Goc); File.WriteAllText(Path.Combine(Kho.Goc, "loi.txt"), DateTime.Now + "\r\n" + e, new UTF8Encoding(true)); } catch { }
        MessageBox.Show("Launcher gặp lỗi:\n" + (e != null ? e.Message : "?") + "\n\nChi tiết lưu ở " + Path.Combine(Kho.Goc, "loi.txt") + ". Hãy gửi file này lên Discord để Xóm Trọ sửa.", "Xóm Trọ Việt Hóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    // --thu <cai|go|don|tim|trangthai> <id|-> <thu muc|-> <file nhat ky>
    static void ThuKhongGiaoDien(string[] a)
    {
        var sb = new StringBuilder(); Action<string> log = s => sb.AppendLine(s);
        try
        {
            var cat = Kho.DocCatalog(log);
            GameInfo g = a[2] == "-" ? null : cat.games.First(x => x.id == a[2]);
            string dir = a[3] == "-" ? null : a[3];
            if (a[1] == "cai") { string z = CaiDat.TaiGoi(g, log, null); log("KQ=" + CaiDat.Cai(g, dir, z, log)); }
            else if (a[1] == "go") log("KQ=" + CaiDat.Go(g.id, log));
            else if (a[1] == "trangthai") log("KQ=" + CaiDat.TrangThai(g, dir));
            else if (a[1] == "kiem") { log("build steam: " + (CaiDat.BuildSteam(g, dir) ?? "-")); log("KQ=" + (CaiDat.KiemPhienBan(g, dir) ?? "KHOP")); }
            else if (a[1] == "cap_nhat") { string m = CapNhat.Tai(cat, log, null); log("KQ=" + CapNhat.Thay(Application.ExecutablePath, m, log)); }
            else if (a[1] == "choi") log("KQ=" + (ChoiGame.Tim(g, dir) ?? "HOI"));
            else if (a[1] == "in") log("THAMSO=" + a[3]);
            else if (a[1] == "quyen")
            {
                log("GHI=" + CaiDat.GhiDuoc(dir));
                using (var p = Process.Start(new ProcessStartInfo(Application.ExecutablePath, "--thu in - " + BocNhay(dir) + " " + BocNhay(a[4] + ".2")) { UseShellExecute = false })) p.WaitForExit(20000);
                log(File.ReadAllText(a[4] + ".2", Encoding.UTF8).Trim());
            }
            else if (a[1] == "tim") { var kq = TimGame.Tim(cat.games, log); foreach (var kv in kq) log(kv.Key + " = " + kv.Value); }
            else if (a[1] == "don") { var ds = CaiDat.DanhSachMoCoi(cat); log("mo coi: " + string.Join(", ", ds.Select(r => r.id))); log("KQ=" + CaiDat.Don(ds, true, cat, log)); }
        }
        catch (Exception e) { log("LOI: " + e); }
        File.WriteAllText(a[4], sb.ToString(), new UTF8Encoding(true));
    }
}

// ---------------------------------------------------------------- du lieu
// WebClient co han cho (mac dinh .NET cho toi 100 giay)
public class WebHan : WebClient
{
    readonly int han; public WebHan(int ms) { han = ms; }
    protected override WebRequest GetWebRequest(Uri u)
    {
        var r = base.GetWebRequest(u); r.Timeout = han; var h = r as HttpWebRequest;
        if (h != null) { h.ReadWriteTimeout = han; h.UserAgent = "XomTroVietHoa-Launcher/" + Program.PHIEN_BAN; }
        return r;
    }
}
public class ThongBao { public string chu = "", link = "", den = ""; }   // dong nhan nguoi choi, het ngay "den" (dd/MM/yyyy) thi tu an
public class Catalog { public ThongBao thong_bao = new ThongBao(); public string phien_ban_catalog = "", bao_loi = "", link_de_xuat = "", link_cap_nhat = ""; public string launcher_ban = "", launcher_url = "", launcher_exe = "", launcher_sha256 = ""; public long launcher_size; public List<GameInfo> games = new List<GameInfo>(); }
public class GameInfo
{
    public string id = "", ten = "", ban = "", ngay = "", the_loai = "", mo_ta = "", anh = "", anh_doc = "", anh_nen = "", sau_khi_cai = "";
    public string phien_ban_game = "", build_steam = "";
    public List<Kiem> kiem = new List<Kiem>();
    public string gioi_thieu = "", nha_phat_trien = "", nha_phat_hanh = "", ngay_ra_mat = "", the_loai_steam = "", link_steam = "", web = "";
    public List<string> anh_chup = new List<string>(), anh_chup_lon = new List<string>();
    public int appid, nguoi_choi;   // nguoi_choi: so nguoi dang choi tren Steam luc lam catalog
    public DateTime NgayViet { get { DateTime d; return DateTime.TryParseExact(ngay ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ? d : DateTime.MinValue; } }
    public List<string> dau_hieu = new List<string>(), thu_muc_steam = new List<string>();
    public Goi tai = new Goi();
    public List<ThayDoi> thay_doi = new List<ThayDoi>();   // ban dich moi co gi, ban moi nhat dung truoc
    public List<Buoc> cai = new List<Buoc>();
    public string launcher_can = "";   // ban launcher toi thieu moi cai duoc game nay (de trong = ban nao cung duoc)
    static readonly string[] KieuBiet = { "chep", "noi", "vao_zip", "chay" };
    public bool CanLauncherMoi
    {
        get
        {
            Version c; if (!string.IsNullOrEmpty(launcher_can) && Version.TryParse(launcher_can, out c) && c > new Version(Program.PHIEN_BAN)) return true;
            return cai.Any(b => !KieuBiet.Contains(b.kieu));
        }
    }
    public bool LaTrinhCaiRieng { get { return cai.Any(b => b.kieu == "chay"); } }
}
public class ThayDoi { public string ban = "", ngay = ""; public List<string> muc = new List<string>(); }
public class Goi { public string file = "", url = "", sha256 = ""; public long size; }
public class Kiem { public string tep = ""; public List<string> sha256 = new List<string>(); }
public class Buoc { public string kieu = "", tu = "", den = "", goc = "", them = "", zip = "", trong_zip = "", exe = ""; }
public class BanGhi
{
    public string id = "", ten = "", ban = "", thu_muc = "", ngay = "";
    public string build = "";                              // build Steam cua game luc cai (khong phai Steam thi trong)
    public List<string> exe = new List<string>();          // "ten|co|moc" cua file chay luc cai, de biet game da cap nhat
    public List<string> dau_hieu = new List<string>(), thu_muc_tao = new List<string>();
    public List<Tep> tep = new List<Tep>();
}
public class Tep { public string dich = "", sao_luu = ""; public bool moi, trung; public long size, mtime; }

// ---------------------------------------------------------------- noi luu tru
public static class Kho
{
    public static readonly string Goc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XomTroVietHoa");
    public static string Anh { get { return Dir("anh"); } }
    public static string Tai(string id) { return Dir(Path.Combine("tai", id)); }
    public static string SaoLuu(string id) { return Dir(Path.Combine("sao_luu", id)); }
    public static string DaCai { get { return Dir("da_cai"); } }
    public static string CapNhat { get { return Dir("cap_nhat"); } }
    public static bool CatalogCanhExe;   // dang dung catalog.json canh exe (che do thu)
    static string Dir(string r) { string d = Path.Combine(Goc, r); Directory.CreateDirectory(d); return d; }

    public static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

    static string TepLuu { get { return Path.Combine(Dir(""), "catalog.json"); } }

    // Danh sach co san tren may (catalog canh exe khi thu, hoac ban luu lan truoc). Khong co thi null. Khong dung mang.
    public static Catalog DocSan(Action<string> log)
    {
        string canh = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "catalog.json");
        if (File.Exists(canh)) { CatalogCanhExe = true; log("Dùng catalog.json cạnh launcher."); return Hieu(File.ReadAllText(canh, Encoding.UTF8)); }
        try { if (File.Exists(TepLuu)) return Hieu(File.ReadAllText(TepLuu, Encoding.UTF8)); } catch { }
        return null;
    }
    // Tai danh sach moi, thu lan luot tung dia chi. Loi het thi null.
    public static Catalog TaiMoi(Action<string> log)
    {
        for (int i = 0; i < Program.CATALOG_URLS.Length; i++)
        {
            try
            {
                string text;
                using (var wc = new WebHan(12000) { Encoding = Encoding.UTF8 }) { wc.Headers[HttpRequestHeader.CacheControl] = "no-cache"; text = wc.DownloadString(Program.CATALOG_URLS[i]); }
                var c = Hieu(text);
                if (c.games.Count == 0) throw new Exception("danh sách trống");   // vd mang wifi tra ve trang dang nhap
                // dia chi du phong co the cham hon: khong de no de len ban moi hon dang co
                if (i > 0) { var cu = DocSan(delegate { }); if (cu != null && string.CompareOrdinal(cu.phien_ban_catalog, c.phien_ban_catalog) > 0) return cu; }
                string tam = TepLuu + ".tmp"; File.WriteAllText(tam, text, new UTF8Encoding(false)); File.Copy(tam, TepLuu, true); File.Delete(tam);
                return c;
            }
            catch (Exception e) { log("Không tải được danh sách game (" + e.Message + ")."); }
        }
        return null;
    }
    public static Catalog DocCatalog(Action<string> log)
    {
        var c = DocSan(log); if (CatalogCanhExe) return c;
        c = TaiMoi(log) ?? c;
        if (c == null) throw new Exception("Chưa có danh sách game. Hãy kiểm tra kết nối mạng rồi mở lại launcher.");
        return c;
    }
    static Catalog Hieu(string text)
    {
        var c = Json.Deserialize<Catalog>(text);
        if (c == null) throw new Exception("danh sách hỏng");
        if (c.games == null) c.games = new List<GameInfo>();
        if (c.launcher_exe == null) c.launcher_exe = ""; if (c.launcher_sha256 == null) c.launcher_sha256 = ""; if (c.phien_ban_catalog == null) c.phien_ban_catalog = ""; if (c.thong_bao == null) c.thong_bao = new ThongBao();
        foreach (var g in c.games)
        {
            if (g.dau_hieu == null) g.dau_hieu = new List<string>();
            if (g.thu_muc_steam == null) g.thu_muc_steam = new List<string>();
            if (g.cai == null) g.cai = new List<Buoc>();
            if (g.tai == null) g.tai = new Goi();
            if (g.thay_doi == null) g.thay_doi = new List<ThayDoi>(); g.thay_doi.RemoveAll(x => x == null || x.muc == null || x.muc.Count == 0);
            if (g.kiem == null) g.kiem = new List<Kiem>(); foreach (var k in g.kiem) if (k.sha256 == null) k.sha256 = new List<string>();
            if (g.phien_ban_game == null) g.phien_ban_game = ""; if (g.build_steam == null) g.build_steam = "";
            if (g.anh_chup == null) g.anh_chup = new List<string>(); if (g.anh_chup_lon == null) g.anh_chup_lon = new List<string>();
        }
        return c;
    }

    public static Dictionary<string, string> DocCaiDat()
    {
        string p = Path.Combine(Dir(""), "cai_dat.json");
        try { if (File.Exists(p)) return Json.Deserialize<Dictionary<string, string>>(File.ReadAllText(p, Encoding.UTF8)) ?? new Dictionary<string, string>(); } catch { }
        return new Dictionary<string, string>();
    }
    public static void LuuCaiDat(Dictionary<string, string> d)
    {
        try { File.WriteAllText(Path.Combine(Dir(""), "cai_dat.json"), Json.Serialize(d), new UTF8Encoding(false)); } catch { }
    }

    public static BanGhi DocBanGhi(string id)
    {
        string p = Path.Combine(DaCai, id + ".json");
        if (!File.Exists(p)) return null;
        try
        {
            var r = Json.Deserialize<BanGhi>(File.ReadAllText(p, Encoding.UTF8));
            if (r.tep == null) r.tep = new List<Tep>(); if (r.dau_hieu == null) r.dau_hieu = new List<string>(); if (r.thu_muc_tao == null) r.thu_muc_tao = new List<string>(); if (r.exe == null) r.exe = new List<string>(); if (r.build == null) r.build = "";
            return r;
        }
        catch { return null; }
    }
    public static void LuuBanGhi(BanGhi r) { File.WriteAllText(Path.Combine(DaCai, r.id + ".json"), Json.Serialize(r), new UTF8Encoding(false)); }
    public static void XoaBanGhi(string id) { string p = Path.Combine(DaCai, id + ".json"); if (File.Exists(p)) File.Delete(p); }
    public static List<BanGhi> MoiBanGhi()
    {
        var l = new List<BanGhi>();
        foreach (var f in Directory.GetFiles(DaCai, "*.json")) { var r = DocBanGhi(Path.GetFileNameWithoutExtension(f)); if (r != null) l.Add(r); }
        return l;
    }

    public static long DungLuong(string dir)
    {
        try { return Directory.Exists(dir) ? new DirectoryInfo(dir).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) : 0; } catch { return 0; }
    }
    public static string MB(long b) { return b >= 1 << 30 ? (b / 1073741824.0).ToString("0.0") + " GB" : b >= 1 << 20 ? (b / 1048576.0).ToString("0.0") + " MB" : (b / 1024.0).ToString("0") + " KB"; }
}

// ---------------------------------------------------------------- tim game tren may
public static class TimGame
{
    public static bool HopLe(List<string> dauHieu, string dir)
    {
        if (string.IsNullOrEmpty(dir)) return false;
        try
        {
            if (!Directory.Exists(dir)) return false;
            foreach (var d in dauHieu)
            {
                if (d.Contains("*")) { if (Directory.GetFiles(dir, d).Length == 0) return false; continue; }  // vd "*.exe": phai co file chay
                string p = Path.Combine(dir, d.Replace('/', '\\'));
                if (!File.Exists(p) && !Directory.Exists(p)) return false;
            }
            return true;
        }
        catch { return false; }
    }

    public static List<string> ThuVienSteam()
    {
        var kq = new List<string>();
        try
        {
            string steam = null;
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")) if (k != null) steam = k.GetValue("SteamPath") as string;
            if (steam == null)
                using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam")) if (k != null) steam = k.GetValue("InstallPath") as string;
            if (steam == null) return kq;
            steam = steam.Replace('/', '\\'); kq.Add(steam);
            string vdf = Path.Combine(steam, @"steamapps\libraryfolders.vdf");
            if (File.Exists(vdf))
                foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                    kq.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
        }
        catch { }
        return kq.Select(DepDuong).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    // "c:\program files (x86)\steam" (Steam luu chu thuong) -> dung hoa thuong nhu tren dia
    static string DepDuong(string p)
    {
        try
        {
            var d = new DirectoryInfo(p); if (!d.Exists) return p;
            var parts = new List<string>();
            for (var x = d; x.Parent != null; x = x.Parent) { var c = x.Parent.GetDirectories(x.Name); parts.Insert(0, c.Length > 0 ? c[0].Name : x.Name); }
            return Path.Combine(d.Root.FullName.ToUpperInvariant(), Path.Combine(parts.ToArray()));
        }
        catch { return p; }
    }

    static readonly HashSet<string> BoQua = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
        "Windows", "$Recycle.Bin", "System Volume Information", "ProgramData", "AppData", "node_modules", ".git", "Recovery",
        "PerfLogs", "WindowsApps", "Microsoft", "Common Files", "Windows Defender", "WindowsPowerShell", "Package Cache", "Config.Msi", "$WinREAgent", "XomTroVietHoa" };

    // Tim thu muc cai cua cac game: Steam truoc, sau do quet cac o dia (sau 4 cap thu muc).
    public static Dictionary<string, string> Tim(IEnumerable<GameInfo> games, Action<string> log)
    {
        var kq = new Dictionary<string, string>();
        var con = games.Where(g => !g.LaTrinhCaiRieng || g.dau_hieu.Count > 0).ToList();
        foreach (var lib in ThuVienSteam())
        {
            foreach (var g in con)
            {
                if (kq.ContainsKey(g.id)) continue;
                var ung = new List<string>();
                if (g.appid > 0)
                {
                    try
                    {
                        string acf = Path.Combine(lib, @"steamapps\appmanifest_" + g.appid + ".acf");
                        if (File.Exists(acf))
                        {
                            var m = Regex.Match(File.ReadAllText(acf), "\"installdir\"\\s+\"([^\"]+)\"");
                            if (m.Success) ung.Add(Path.Combine(lib, @"steamapps\common", m.Groups[1].Value));
                        }
                    }
                    catch { }
                }
                foreach (var t in g.thu_muc_steam) ung.Add(Path.Combine(lib, @"steamapps\common", t));
                foreach (var d in ung) if (HopLe(g.dau_hieu, d)) { kq[g.id] = d; break; }
            }
        }
        con = con.Where(g => !kq.ContainsKey(g.id) && g.dau_hieu.Count > 0).ToList();
        if (con.Count == 0) return kq;
        if (log != null) log("Đang dò game trên các ổ đĩa...");
        var het = DateTime.Now.AddSeconds(40);
        foreach (var o in DriveInfo.GetDrives())
        {
            try { if (o.DriveType != DriveType.Fixed || !o.IsReady) continue; } catch { continue; }
            var hang = new Queue<KeyValuePair<string, int>>();
            hang.Enqueue(new KeyValuePair<string, int>(o.RootDirectory.FullName, 0));
            while (hang.Count > 0 && con.Count > 0 && DateTime.Now < het)
            {
                var x = hang.Dequeue();
                string[] con_ten;
                try { con_ten = Directory.GetFileSystemEntries(x.Key); } catch { continue; }
                var ten = new HashSet<string>(con_ten.Select(Path.GetFileName), StringComparer.OrdinalIgnoreCase);
                for (int i = con.Count - 1; i >= 0; i--)
                {
                    var g = con[i];
                    string dau = g.dau_hieu[0].Replace('\\', '/').Split('/')[0];
                    if (ten.Contains(dau) && HopLe(g.dau_hieu, x.Key)) { kq[g.id] = x.Key; con.RemoveAt(i); }
                }
                if (x.Value >= 4) continue;
                foreach (var c in con_ten)
                {
                    string n = Path.GetFileName(c);
                    if (BoQua.Contains(n) || n.StartsWith("$") || n.StartsWith(".")) continue;
                    try { var a = File.GetAttributes(c); if ((a & FileAttributes.Directory) == 0 || (a & FileAttributes.ReparsePoint) != 0) continue; } catch { continue; }
                    hang.Enqueue(new KeyValuePair<string, int>(c, x.Value + 1));
                }
            }
        }
        return kq;
    }
}

// ---------------------------------------------------------------- tai, cai, go, don
public static class CaiDat
{
    public static string ShaFile(string p) { using (var h = SHA256.Create()) using (var f = File.OpenRead(p)) return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant(); }

    // "ban 2.07.00, build 27279318" (thieu cai nao thi bo cai do)
    public static string MoTaBanGame(GameInfo g)
    {
        string s = g.phien_ban_game.Length > 0 ? "bản " + g.phien_ban_game : "";
        if (g.build_steam.Length > 0) s += (s.Length > 0 ? ", " : "") + "build " + g.build_steam;
        return s;
    }

    // build Steam cua game dang cai (doc appmanifest trong thu vien Steam chua thu muc game), khong phai Steam thi null
    public static string BuildSteam(GameInfo g, string dir)
    {
        try
        {
            if (g.appid <= 0 || string.IsNullOrEmpty(dir)) return null;
            var d = new DirectoryInfo(dir);
            if (d.Parent == null || d.Parent.Parent == null || !d.Parent.Name.Equals("common", StringComparison.OrdinalIgnoreCase) || !d.Parent.Parent.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase)) return null;
            string acf = Path.Combine(d.Parent.Parent.FullName, "appmanifest_" + g.appid + ".acf");
            if (!File.Exists(acf)) return null;
            var m = Regex.Match(File.ReadAllText(acf), "\"buildid\"\\s+\"(\\d+)\"");
            return m.Success ? m.Groups[1].Value : null;
        }
        catch { return null; }
    }

    // Kiem game tren may co dung phien ban ban Viet hoa da lam khong. Tra ve null neu khop (hoac khong co gi de kiem), nguoc lai la loi canh bao.
    public static string KiemPhienBan(GameInfo g, string dir)
    {
        string mo = MoTaBanGame(g), cho = mo.Length > 0 ? " Bản Việt hóa này làm cho game " + mo + "." : "";
        string bd = BuildSteam(g, dir);
        if (bd != null && g.build_steam.Length > 0)
            return bd == g.build_steam ? null : "Game trên máy bạn đang ở build " + bd + "." + cho + " Có thể game vừa cập nhật nên bản Việt hóa chưa theo kịp.";
        foreach (var k in g.kiem)
        {
            string f = Duong(k.tep, dir);
            if (!File.Exists(f)) return "Thư mục game thiếu file " + k.tep.Substring(k.tep.IndexOf(':') + 1) + ", có thể đây là bản game khác." + cho;
            if (!k.sha256.Contains(ShaFile(f))) return "File " + Path.GetFileName(f) + " của game khác với bản mà Xóm Trọ đã dịch." + cho + " Có thể game đã cập nhật lên bản mới.";
        }
        return null;
    }

    // Nguoi dung bam Huy: ngat ngay ket noi dang cho, giu file .part de lan sau tai tiep
    public static volatile bool Huy; static volatile WebRequest dangNoi;
    public static void HuyTai() { Huy = true; var r = dangNoi; if (r != null) try { r.Abort(); } catch { } }
    public static void XemHuy() { if (Huy) throw new OperationCanceledException("Đã hủy."); }

    // Loi may tinh -> cau nguoi choi hieu va biet phai lam gi
    public static string GiaiThich(Exception e)
    {
        int ma = Marshal.GetHRForException(e);
        if (e is UnauthorizedAccessException || ma == unchecked((int)0x80070020) || ma == unchecked((int)0x80070021))
            return "Không ghi được file của game. Có thể game còn đang mở, hoặc phần mềm diệt virus đang giữ file. Hãy thoát hẳn game rồi thử lại.";
        if (ma == unchecked((int)0x80070070) || ma == unchecked((int)0x80070027)) return "Ổ đĩa đã đầy. Hãy dọn bớt chỗ trống rồi thử lại.";
        if (e is InvalidDataException) return "Gói Việt hóa trên máy bị hỏng. Hãy bấm cài lại để tải gói mới.";
        return e.Message;
    }

    // Tai url ve file tam, dut mang thi tai tiep tu cho dang do (dung chung cho goi Viet hoa va launcher moi)
    public static void TaiVe(string url, string tam, long size, Action<string> log, Action<long, long> tienDo)
    {
        long da = File.Exists(tam) ? new FileInfo(tam).Length : 0;
        KiemCho(tam, Math.Max(0, size - da), "tải");
        const int SO_LAN = 8;
        for (int lan = 1; da < size || size == 0; lan++)
        {
            try
            {
                XemHuy(); var req = WebRequest.Create(url); dangNoi = req; XemHuy();
                var http = req as HttpWebRequest;
                if (http != null)
                {
                    http.UserAgent = "XomTroVietHoa-Launcher/" + Program.PHIEN_BAN; http.Timeout = 30000; http.ReadWriteTimeout = 30000;
                    http.AllowAutoRedirect = true; http.KeepAlive = false;
                    if (da > 0) http.AddRange(da);
                }
                using (var resp = req.GetResponse())
                {
                    var hr = resp as HttpWebResponse;
                    // may chu khong cho tai tiep -> tai lai tu dau
                    if (da > 0 && (hr == null || hr.StatusCode != HttpStatusCode.PartialContent)) da = 0;
                    using (var src = resp.GetResponseStream())
                    using (var dst = new FileStream(tam, da > 0 ? FileMode.Append : FileMode.Create, FileAccess.Write))
                    {
                        var buf = new byte[1 << 18]; int n; var moc = DateTime.MinValue;
                        while ((n = src.Read(buf, 0, buf.Length)) > 0)
                        {
                            dst.Write(buf, 0, n); da += n; XemHuy();
                            if (tienDo != null && (DateTime.Now - moc).TotalMilliseconds > 150) { tienDo(da, size); moc = DateTime.Now; }
                        }
                    }
                }
                if (tienDo != null) tienDo(da, size);
                if (size == 0 || da >= size) break;
                throw new IOException("Kết nối bị ngắt giữa chừng.");
            }
            catch (Exception e)
            {
                XemHuy(); if (!(e is WebException) && !(e is IOException)) throw;
                var we = e as WebException; var r404 = we != null ? we.Response as HttpWebResponse : null;
                if (r404 != null && (int)r404.StatusCode == 404) throw new Exception("Không tìm thấy file trên máy chủ. Hãy báo lỗi cho Xóm Trọ.");
                if (lan >= SO_LAN) throw new Exception("Mạng chập chờn, đã thử " + SO_LAN + " lần vẫn chưa tải xong (" + Kho.MB(da) + " / " + Kho.MB(size) + "). Bấm lại để tải tiếp từ chỗ đang dừng.");
                log("Mất kết nối ở " + Kho.MB(da) + ", thử lại (" + lan + "/" + (SO_LAN - 1) + ")...");
                for (int cho = Math.Min(15000, 2000 * lan); cho > 0; cho -= 100) { XemHuy(); Thread.Sleep(100); }
                if (File.Exists(tam)) da = new FileInfo(tam).Length;
            }
        }
    }

    // Tai goi zip ve tai\<id>\ (co roi va dung sha thi dung lai). Tra ve duong dan zip.
    public static string TaiGoi(GameInfo g, Action<string> log, Action<long, long> tienDo)
    {
        string dich = Path.Combine(Kho.Tai(g.id), g.tai.file);
        if (File.Exists(dich) && new FileInfo(dich).Length == g.tai.size && (g.tai.sha256.Length == 0 || ShaFile(dich) == g.tai.sha256))
        { log("Đã có sẵn gói Việt hóa " + g.ban + " trong máy, không cần tải lại."); return dich; }
        string tam = dich + ".part";
        // xoa goi cu (ban khac), giu lai file .part dang tai do de tai tiep
        foreach (var cu in Directory.GetFiles(Kho.Tai(g.id))) if (!cu.Equals(tam, StringComparison.OrdinalIgnoreCase)) { try { File.Delete(cu); } catch { } }
        long da = File.Exists(tam) ? new FileInfo(tam).Length : 0;
        if (da > g.tai.size) { File.Delete(tam); da = 0; }
        log(da > 0 ? "Tải tiếp gói Việt hóa từ " + Kho.MB(da) + " / " + Kho.MB(g.tai.size) + "..." : "Đang tải gói Việt hóa (" + Kho.MB(g.tai.size) + ")...");
        TaiVe(g.tai.url, tam, g.tai.size, log, tienDo); log("Đang kiểm tra gói vừa tải...");
        if (g.tai.sha256.Length > 0 && ShaFile(tam) != g.tai.sha256) { File.Delete(tam); throw new Exception("Gói tải về bị lỗi (không khớp mã kiểm tra). Hãy thử tải lại."); }
        if (File.Exists(dich)) File.Delete(dich);
        File.Move(tam, dich);
        log("Tải xong.");
        return dich;
    }

    // Thu muc goc cho cac duong dan "game:...", "documents:...", "locallow:..."
    public static string Duong(string spec, string game)
    {
        int i = spec.IndexOf(':');
        string loai = spec.Substring(0, i), rel = spec.Substring(i + 1).Replace('/', '\\');
        string goc;
        if (loai == "game") goc = game;
        else if (loai == "documents") goc = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        else if (loai == "locallow") goc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @"AppData\LocalLow");
        else if (loai == "appdata") goc = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        else if (loai == "localappdata") goc = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        else throw new Exception("Catalog sai: không hiểu vị trí " + spec);
        return Path.Combine(goc, rel);
    }

    public static bool GhiDuoc(string d)
    {
        try { string f = Path.Combine(d, "_xomtro_thu_ghi.tmp"); File.WriteAllText(f, "x"); File.Delete(f); return true; }
        catch (UnauthorizedAccessException) { return false; }
        catch { return true; }
    }

    public static bool GameDangChay(string dir)
    {
        try
        {
            string d = Path.GetFullPath(dir).TrimEnd('\\') + "\\";
            foreach (var p in Process.GetProcesses())
            {
                try { var f = p.MainModule.FileName; if (f.StartsWith(d, StringComparison.OrdinalIgnoreCase)) return true; } catch { }
            }
        }
        catch { }
        return false;
    }

    // ---- trang thai: khong_thay | chua | da_cai | co_ban_moi | game_moi | bi_ghi_de | mo_coi
    public static string TrangThai(GameInfo g, string dir)
    {
        var r = Kho.DocBanGhi(g.id);
        if (r != null)
        {
            if (!TimGame.HopLe(r.dau_hieu, r.thu_muc)) return "mo_coi";
            if (r.ban != g.ban) return "co_ban_moi";
            if (GameDaDoi(g, r)) return "game_moi";
            foreach (var t in r.tep) if (!Khop(t)) return "bi_ghi_de";
            return "da_cai";
        }
        return TimGame.HopLe(g.dau_hieu, dir) ? "chua" : "khong_thay";
    }

    public static bool DaCaiRoi(string t) { return t == "da_cai" || t == "co_ban_moi" || t == "bi_ghi_de" || t == "game_moi"; }

    // game da len ban khac so voi luc cai Viet hoa, ma ban dich nay chua lam cho ban do
    static bool GameDaDoi(GameInfo g, BanGhi r)
    {
        string b = BuildSteam(g, r.thu_muc);
        if (b != null)
        {
            if (b == g.build_steam) return false;
            return r.build.Length > 0 ? b != r.build : g.build_steam.Length > 0;   // ban ghi cu chua co build: so voi build cua ban dich
        }
        foreach (var x in r.exe)
        {
            string ten = x.Split('|')[0], f = Path.Combine(r.thu_muc, ten);
            if (File.Exists(f) && DauExe(ten, f) != x) return true;
        }
        return false;
    }
    static string DauExe(string ten, string f) { var fi = new FileInfo(f); return ten + "|" + fi.Length + "|" + fi.LastWriteTimeUtc.Ticks; }
    static void GhiBanGame(GameInfo g, BanGhi r)
    {
        r.build = BuildSteam(g, r.thu_muc) ?? ""; r.exe.Clear();
        foreach (var d in g.dau_hieu)
        {
            if (!d.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || d.Contains("*")) continue;
            string ten = d.Replace('/', '\\'), f = Path.Combine(r.thu_muc, ten); if (File.Exists(f)) r.exe.Add(DauExe(ten, f));
        }
    }

    static bool Khop(Tep t)
    {
        try { var fi = new FileInfo(t.dich); return fi.Exists && fi.Length == t.size && fi.LastWriteTimeUtc.Ticks == t.mtime; } catch { return false; }
    }

    // dang ghi do thi bi ngat (mat dien, loi dia): chua kip danh dau
    static bool DoDang(Tep t) { return t.size == 0 && t.mtime == 0; }
    static void DanhDau(Tep t) { var fi = new FileInfo(t.dich); t.size = fi.Length; t.mtime = fi.LastWriteTimeUtc.Ticks; }

    static string Ten(ZipArchiveEntry e) { return e.FullName.Replace('\\', '/'); }

    static bool GiongNhau(ZipArchiveEntry e, string file)
    {
        var fi = new FileInfo(file);
        if (!fi.Exists || fi.Length != e.Length) return false;
        using (var h1 = SHA256.Create()) using (var h2 = SHA256.Create()) using (var a = e.Open()) using (var b = File.OpenRead(file))
            return h1.ComputeHash(a).SequenceEqual(h2.ComputeHash(b));
    }

    // Chuan bi ghi 1 file: sao luu ban goc (neu co), ghi nho thu muc moi tao.
    static Tep ChuanBi(BanGhi r, string dich, bool daGiong)
    {
        var t = new Tep { dich = dich };
        if (File.Exists(dich))
        {
            if (daGiong) t.trung = true;
            else
            {
                string sl = Path.Combine(Kho.SaoLuu(r.id), r.tep.Count.ToString("D4") + "_" + Path.GetFileName(dich));
                File.Copy(dich, sl, true); t.sao_luu = sl;
            }
        }
        else
        {
            t.moi = true;
            var moi = new List<string>();
            for (string d = Path.GetDirectoryName(dich); d != null && !Directory.Exists(d); d = Path.GetDirectoryName(d)) moi.Add(d);
            foreach (var d in moi) if (!r.thu_muc_tao.Contains(d, StringComparer.OrdinalIgnoreCase)) r.thu_muc_tao.Add(d);
            Directory.CreateDirectory(Path.GetDirectoryName(dich));
        }
        return t;
    }

    static void ChepRa(ZipArchiveEntry e, string dich)
    {
        string tam = dich + ".xomtro_tmp";
        using (var s = e.Open()) using (var f = File.Create(tam)) s.CopyTo(f);
        if (File.Exists(dich)) { File.SetAttributes(dich, FileAttributes.Normal); File.Delete(dich); }
        File.Move(tam, dich);
    }

    // Cai, loi giua chung thi tra game ve nguyen trang roi moi bao loi
    public static bool Cai(GameInfo g, string dir, string zipPath, Action<string> log)
    {
        if (g.CanLauncherMoi) { log("DỪNG: bản Việt hóa này cần launcher mới hơn. Hãy cập nhật launcher rồi cài lại."); return false; }
        bool ok = false, sach = false;
        try { ok = CaiThat(g, dir, zipPath, log, ref sach); return ok; }
        finally
        {
            if (!ok && sach && Kho.DocBanGhi(g.id) != null) { log("Cài chưa xong, đang trả lại file gốc..."); try { Go(g.id, log); } catch (Exception e) { log("  " + e.Message); } }
        }
    }
    static void KiemCho(string noi, long can, string viec)
    {
        long con; try { con = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(noi))).AvailableFreeSpace; } catch { return; }
        if (con < can + (50L << 20)) throw new Exception("Ổ " + Path.GetPathRoot(Path.GetFullPath(noi)) + " không đủ chỗ để " + viec + " (cần khoảng " + Kho.MB(can) + ", còn " + Kho.MB(con) + ").");
    }
    // sach = true khi da qua buoc go ban cu, tu day tro di moi duoc phep hoan lai
    static bool CaiThat(GameInfo g, string dir, string zipPath, Action<string> log, ref bool sach)
    {
        if (!TimGame.HopLe(g.dau_hieu, dir)) { log("DỪNG: thư mục này không phải thư mục cài " + g.ten + "."); return false; }
        if (g.LaTrinhCaiRieng)
        {
            var b = g.cai.First(x => x.kieu == "chay");
            string exe = Path.Combine(Kho.Tai(g.id), b.exe);
            using (var za = new ZipArchive(File.OpenRead(zipPath), ZipArchiveMode.Read))
            {
                var e = za.Entries.First(x => Ten(x) == b.exe);
                if (!File.Exists(exe) || new FileInfo(exe).Length != e.Length) ChepRa(e, exe);
            }
            log("Mở trình cài riêng của " + g.ten + "...");
            Process.Start(new ProcessStartInfo(exe, Program.BocNhay(dir)) { UseShellExecute = true });
            return true;
        }
        using (var za = new ZipArchive(File.OpenRead(zipPath), ZipArchiveMode.Read)) KiemCho(dir, za.Entries.Sum(e => e.Length), "cài");
        // go khong xong thi dung lai: cai tiep se lam mat ban sao luu file goc
        if (Kho.DocBanGhi(g.id) != null) { log("Gỡ bản đang cài trước..."); if (!Go(g.id, log)) { log("DỪNG: chưa gỡ được bản cũ (có thể game đang mở). Chưa thay đổi thêm gì."); return false; } }
        sach = true;

        var r = new BanGhi { id = g.id, ten = g.ten, ban = g.ban, thu_muc = dir, ngay = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), dau_hieu = g.dau_hieu.ToList() };
        try { Directory.Delete(Kho.SaoLuu(g.id), true); } catch { }
        int n = 0;
        using (var za = new ZipArchive(File.OpenRead(zipPath), ZipArchiveMode.Read))
        {
            var ds = za.Entries.Where(e => !Ten(e).EndsWith("/") && e.Name.Length > 0).ToList();
            foreach (var b in g.cai)
            {
                if (b.kieu == "chep")
                {
                    var cap = new List<KeyValuePair<ZipArchiveEntry, string>>();
                    string goc = Duong(b.den, dir);
                    if (b.tu.EndsWith("/")) { foreach (var e in ds) if (Ten(e).StartsWith(b.tu, StringComparison.OrdinalIgnoreCase)) cap.Add(new KeyValuePair<ZipArchiveEntry, string>(e, Path.Combine(goc, Ten(e).Substring(b.tu.Length).Replace('/', '\\')))); }
                    else { var e = ds.FirstOrDefault(x => Ten(x) == b.tu); if (e != null) cap.Add(new KeyValuePair<ZipArchiveEntry, string>(e, goc)); }
                    foreach (var kv in cap)
                    {
                        var t = ChuanBi(r, kv.Value, GiongNhau(kv.Key, kv.Value));
                        r.tep.Add(t); Kho.LuuBanGhi(r);
                        if (!t.trung) ChepRa(kv.Key, kv.Value);
                        DanhDau(t); Kho.LuuBanGhi(r); n++;
                    }
                }
                else if (b.kieu == "noi")
                {
                    // file = ban goc + phan them (vd font Frostpunk). Neu file dang co san phan them o cuoi thi cat ra de lay lai ban goc.
                    string dich = Duong(b.goc, dir);
                    if (!File.Exists(dich)) { log("DỪNG: thiếu " + dich); return false; }
                    byte[] them; using (var s = ds.First(x => Ten(x) == b.them).Open()) using (var ms = new MemoryStream()) { s.CopyTo(ms); them = ms.ToArray(); }
                    long goc = new FileInfo(dich).Length;
                    if (goc >= them.Length)
                    {
                        var cuoi = new byte[them.Length];
                        using (var f = File.OpenRead(dich)) { f.Seek(goc - them.Length, SeekOrigin.Begin); int d = 0; while (d < cuoi.Length) d += f.Read(cuoi, d, cuoi.Length - d); }
                        if (cuoi.SequenceEqual(them)) { log("  " + Path.GetFileName(dich) + " đã có phần Việt hóa từ trước, lấy lại bản gốc."); goc -= them.Length; }
                    }
                    var t = ChuanBi(r, dich, false);
                    using (var f = new FileStream(t.sao_luu, FileMode.Open)) f.SetLength(goc);
                    r.tep.Add(t); Kho.LuuBanGhi(r);
                    string tam = dich + ".xomtro_tmp";
                    using (var o = File.Create(tam)) { using (var s = File.OpenRead(t.sao_luu)) s.CopyTo(o); o.Write(them, 0, them.Length); }
                    File.Delete(dich); File.Move(tam, dich);
                    DanhDau(t); Kho.LuuBanGhi(r); n++;
                }
                else if (b.kieu == "vao_zip")
                {
                    string dich = Duong(b.zip, dir);
                    if (!File.Exists(dich)) { log("DỪNG: thiếu " + dich); return false; }
                    var t = ChuanBi(r, dich, false);
                    r.tep.Add(t); Kho.LuuBanGhi(r);
                    using (var dz = new ZipArchive(new FileStream(dich, FileMode.Open, FileAccess.ReadWrite), ZipArchiveMode.Update))
                    {
                        foreach (var e in ds)
                        {
                            if (!Ten(e).StartsWith(b.tu, StringComparison.OrdinalIgnoreCase)) continue;
                            string ten = b.trong_zip + Ten(e).Substring(b.tu.Length);
                            foreach (var cu in dz.Entries.Where(x => Ten(x).Equals(ten, StringComparison.OrdinalIgnoreCase)).ToList()) cu.Delete();
                            var moi = dz.CreateEntry(ten, CompressionLevel.Optimal);
                            using (var s = e.Open()) using (var o = moi.Open()) s.CopyTo(o);
                            n++;
                        }
                    }
                    DanhDau(t); Kho.LuuBanGhi(r);
                }
                else throw new Exception("Catalog sai: không hiểu kiểu cài " + b.kieu);
            }
        }
        if (n == 0) { log("DỪNG: gói không có file nào khớp với cách cài. Hãy báo lỗi cho Xóm Trọ."); return false; }
        r.ban = g.ban; GhiBanGame(g, r); Kho.LuuBanGhi(r);
        int sl = r.tep.Count(t => !string.IsNullOrEmpty(t.sao_luu));
        log("Đã cài " + n + " file Việt hóa, sao lưu " + sl + " file gốc của game.");
        if (r.tep.Any(t => t.trung)) log("Lưu ý: " + r.tep.Count(t => t.trung) + " file đã là bản Việt hóa từ trước (cài tay), không có bản gốc để trả lại khi gỡ.");
        return true;
    }

    // Go: tra file goc, xoa file Viet hoa. File nao game da cap nhat (khac luc cai) thi de nguyen.
    public static bool Go(string id, Action<string> log)
    {
        var r = Kho.DocBanGhi(id);
        if (r == null) { log("Chưa cài Việt hóa bằng launcher này, không có gì để gỡ."); return true; }
        int tra = 0, xoa = 0, giu = 0, khongGoc = 0; var ket = new List<Tep>();   // ket: file chua xu ly duoc (dang bi khoa)
        for (int i = r.tep.Count - 1; i >= 0; i--)
        {
            var t = r.tep[i];
            try
            {
                bool co = File.Exists(t.dich), khop = co && Khop(t);
                try { if (File.Exists(t.dich + ".xomtro_tmp")) File.Delete(t.dich + ".xomtro_tmp"); } catch { }
                if (co && !khop && !DoDang(t)) { giu++; continue; }
                if (!string.IsNullOrEmpty(t.sao_luu) && File.Exists(t.sao_luu))
                {
                    if (co && DoDang(t) && CungNoiDung(t.dich, t.sao_luu)) continue;   // chua kip thay, van la ban goc
                    if (co) File.SetAttributes(t.dich, FileAttributes.Normal);
                    Directory.CreateDirectory(Path.GetDirectoryName(t.dich));
                    File.Copy(t.sao_luu, t.dich, true); tra++;
                }
                else if (!string.IsNullOrEmpty(t.sao_luu)) { log("  mất bản sao lưu của " + t.dich); khongGoc++; }
                else if (t.moi) { if (co) { File.SetAttributes(t.dich, FileAttributes.Normal); File.Delete(t.dich); xoa++; } }
                else if (t.trung) khongGoc++;
            }
            catch (Exception e) { log("  không xử lý được " + t.dich + ": " + e.Message); ket.Insert(0, t); }
        }
        // con file bi khoa: giu ban ghi va ban sao luu cua rieng cac file do de lan sau go tiep
        if (ket.Count > 0) { r.tep = ket; Kho.LuuBanGhi(r); log("Còn " + ket.Count + " file chưa gỡ được (có thể game đang mở). Đóng game rồi bấm Gỡ lại."); return false; }
        XoaThuMucRong(r.thu_muc_tao);
        try { Directory.Delete(Kho.SaoLuu(id), true); } catch { }
        Kho.XoaBanGhi(id);
        log("Đã trả " + tra + " file gốc, xóa " + xoa + " file Việt hóa.");
        if (giu > 0) log(giu + " file đã được game cập nhật sau khi cài, giữ nguyên bản mới của game.");
        if (khongGoc > 0) log(khongGoc + " file không có bản gốc (đã cài tay từ trước). Muốn về hẳn bản gốc: Steam > Properties > Installed Files > Verify integrity.");
        return true;
    }

    static bool CungNoiDung(string a, string b) { return new FileInfo(a).Length == new FileInfo(b).Length && ShaFile(a) == ShaFile(b); }

    static void XoaThuMucRong(List<string> ds)
    {
        foreach (var d in ds.OrderByDescending(x => x.Length))
        {
            try { if (Directory.Exists(d) && !Directory.EnumerateFileSystemEntries(d).Any()) Directory.Delete(d); } catch { }
        }
    }

    // ---- don Viet hoa mo coi: game da bi xoa khoi may nhung file Viet hoa / ban sao luu van con
    public static List<BanGhi> DanhSachMoCoi(Catalog cat)
    {
        return Kho.MoiBanGhi().Where(r => !TimGame.HopLe(r.dau_hieu, r.thu_muc)).ToList();
    }

    public static long DungLuongMoCoi(List<BanGhi> ds)
    {
        long b = 0;
        foreach (var r in ds)
        {
            b += Kho.DungLuong(Path.Combine(Kho.Goc, "sao_luu", r.id));
            foreach (var t in r.tep) try { if (File.Exists(t.dich)) b += new FileInfo(t.dich).Length; } catch { }
        }
        return b;
    }

    // goi zip da tai cua game khong con cai
    public static List<string> GoiThua(Catalog cat)
    {
        var dangCai = new HashSet<string>(Kho.MoiBanGhi().Where(r => TimGame.HopLe(r.dau_hieu, r.thu_muc)).Select(r => r.id));
        var kq = new List<string>();
        string tai = Path.Combine(Kho.Goc, "tai");
        if (!Directory.Exists(tai)) return kq;
        foreach (var d in Directory.GetDirectories(tai)) if (!dangCai.Contains(Path.GetFileName(d))) kq.Add(d);
        return kq;
    }

    public static bool Don(List<BanGhi> ds, bool xoaGoiThua, Catalog cat, Action<string> log)
    {
        long giaiPhong = 0;
        foreach (var r in ds)
        {
            int n = 0;
            foreach (var t in r.tep)
            {
                try
                {
                    if (t.trung || !File.Exists(t.dich)) continue;   // file co san tu truoc (cai tay), khong phai launcher tao
                    var fi = new FileInfo(t.dich);
                    if (fi.Length != t.size) continue;   // khong phai file cua minh
                    giaiPhong += fi.Length; File.SetAttributes(t.dich, FileAttributes.Normal); File.Delete(t.dich); n++;
                }
                catch { }
            }
            XoaThuMucRong(r.thu_muc_tao);
            XoaCayRong(r.thu_muc);
            string sl = Path.Combine(Kho.Goc, "sao_luu", r.id);
            giaiPhong += Kho.DungLuong(sl);
            try { if (Directory.Exists(sl)) Directory.Delete(sl, true); } catch { }
            Kho.XoaBanGhi(r.id);
            log("Đã dọn " + r.ten + ": xóa " + n + " file Việt hóa sót lại và bản sao lưu.");
        }
        if (xoaGoiThua)
            foreach (var d in GoiThua(cat)) { giaiPhong += Kho.DungLuong(d); try { Directory.Delete(d, true); } catch { } }
        log("Giải phóng " + Kho.MB(giaiPhong) + ".");
        return true;
    }

    // xoa cac thu muc rong con lai trong thu muc game cu (Steam go game thuong de lai thu muc chua file la)
    static void XoaCayRong(string dir)
    {
        try
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            foreach (var d in Directory.GetDirectories(dir)) XoaCayRong(d);
            if (!Directory.EnumerateFileSystemEntries(dir).Any()) Directory.Delete(dir);
        }
        catch { }
    }
}

// ---------------------------------------------------------------- mo game
public static class ChoiGame
{
    static string Tep { get { Directory.CreateDirectory(Kho.Goc); return Path.Combine(Kho.Goc, "choi.json"); } }   // file chay nguoi dung tu chon: id -> duong dan
    static Dictionary<string, string> Doc()
    {
        try { if (File.Exists(Tep)) return Kho.Json.Deserialize<Dictionary<string, string>>(File.ReadAllText(Tep, Encoding.UTF8)) ?? new Dictionary<string, string>(); } catch { }
        return new Dictionary<string, string>();
    }
    public static void Nho(string id, string exe) { var d = Doc(); d[id] = exe; try { File.WriteAllText(Tep, Kho.Json.Serialize(d), new UTF8Encoding(false)); } catch { } }

    static readonly string[] Bo = { "unins", "crash", "setup", "install", "redist", "vcredist", "dxsetup", "dotnet", "easyanticheat", "helper", "report", "config" };
    static List<string> Exe(string dir, string mau)
    {
        try { return Directory.GetFiles(dir, mau).Where(f => !Bo.Any(b => Path.GetFileName(f).ToLowerInvariant().Contains(b))).ToList(); } catch { return new List<string>(); }
    }
    static string Gon(string s) { return Regex.Replace(s.ToLowerInvariant(), "[^a-z0-9]", ""); }

    // Tra ve link steam:// hoac duong dan exe; null = khong chac, phai hoi nguoi dung
    public static string Tim(GameInfo g, string dir)
    {
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return null;
        string rieng;
        if (Doc().TryGetValue(g.id, out rieng) && File.Exists(rieng)) return rieng;   // co game de file chay ngoai thu muc cai Viet hoa
        if (CaiDat.BuildSteam(g, dir) != null) return "steam://rungameid/" + g.appid;
        foreach (var d in g.dau_hieu) if (d.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && !d.Contains("*")) { string f = Path.Combine(dir, d.Replace('/', '\\')); if (File.Exists(f)) return f; }
        var ds = Exe(dir, "*.exe");
        if (ds.Count == 1) return ds[0];
        string ten = Gon(g.ten), thu = Gon(Path.GetFileName(dir.TrimEnd('\\')));
        var giong = ds.Where(f => { string n = Gon(Path.GetFileNameWithoutExtension(f)); return n.Length > 0 && (n == ten || n == thu); }).ToList();
        if (giong.Count == 1) return giong[0];
        if (ds.Count > 0) return null;
        // game Unreal khong co exe o ngoai: tim <ten>\Binaries\Win64\*-Shipping.exe
        try { ds = Directory.GetDirectories(dir).SelectMany(c => Exe(Path.Combine(c, @"Binaries\Win64"), "*-Shipping.exe")).ToList(); } catch { ds = new List<string>(); }
        return ds.Count == 1 ? ds[0] : null;
    }
    static bool LaQuanTri { get { using (var i = System.Security.Principal.WindowsIdentity.GetCurrent()) return new System.Security.Principal.WindowsPrincipal(i).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator); } }
    public static void Mo(string dich)
    {
        // launcher dang chay quyen quan tri thi nho Explorer mo ho, de game chay voi quyen thuong
        if (LaQuanTri) { Process.Start("explorer.exe", Program.BocNhay(dich)); return; }
        var p = new ProcessStartInfo(dich) { UseShellExecute = true };
        if (!dich.StartsWith("steam:")) p.WorkingDirectory = Path.GetDirectoryName(dich);
        Process.Start(p);
    }
}

// ---------------------------------------------------------------- cap nhat nhieu ban Viet hoa mot luot
public class KetQuaCap { public GameInfo G; public bool Ok; public string LyDo = ""; }
public static class CapNhatHet
{
    // tung game mot; game nao vuong thi bo qua va ghi ly do, khong lam dung ca loat
    public static List<KetQuaCap> Chay(List<KeyValuePair<GameInfo, string>> ds, Action<string> log, Action<int, long, long> tienDo)
    {
        var kq = new List<KetQuaCap>();
        for (int i = 0; i < ds.Count; i++)
        {
            var g = ds[i].Key; string dir = ds[i].Value; var r = new KetQuaCap { G = g }; kq.Add(r); int so = i;
            log(""); log("=== CẬP NHẬT VIỆT HÓA " + g.ten.ToUpper() + " ===");
            try
            {
                if (CaiDat.Huy) { r.LyDo = "đã dừng"; continue; }
                if (tienDo != null) tienDo(so, 0, 1);
                if (CaiDat.GameDangChay(dir)) { r.LyDo = "game đang chạy"; continue; }
                if (!CaiDat.GhiDuoc(dir)) { r.LyDo = "cần quyền quản trị, hãy mở game này để cập nhật riêng"; continue; }
                string canh = CaiDat.KiemPhienBan(g, dir);
                if (g.CanLauncherMoi) { r.LyDo = "cần launcher mới hơn"; continue; }
                if (canh != null) { log("Lệch phiên bản: " + canh); r.LyDo = "phiên bản game khác bản Việt hóa, hãy mở game này để xem"; continue; }
                string z = CaiDat.TaiGoi(g, log, (da, tong) => { if (tienDo != null) tienDo(so, da, tong); });
                CaiDat.XemHuy(); if (tienDo != null) tienDo(so, -1, 0);   // -1: tai xong, dang cai
                log("Đang cài..."); r.Ok = CaiDat.Cai(g, dir, z, log); if (!r.Ok) r.LyDo = "cài không xong, xem nhật ký";
            }
            catch (OperationCanceledException) { log("Đã dừng tải, phần đã tải được giữ lại."); r.LyDo = "đã dừng"; }
            catch (Exception e) { log("LỖI: " + e.Message); r.LyDo = CaiDat.GiaiThich(e); }
        }
        return kq;
    }
}

// ---------------------------------------------------------------- tu cap nhat launcher (chi chay khi nguoi dung bam nut)
public static class CapNhat
{
    static string Dau { get { return Path.Combine(Kho.CapNhat, "da_mo.txt"); } }

    // catalog co du link exe + ma kiem tra thi moi cho cap nhat ngay trong launcher
    public static bool CoThe(Catalog c)
    {
        return c != null && c.launcher_size > 0 && c.launcher_sha256.Length == 64 && (c.launcher_exe.StartsWith("https://") || (Kho.CatalogCanhExe && c.launcher_exe.StartsWith("file:///")));
    }

    public static string Tai(Catalog c, Action<string> log, Action<long, long> tienDo)
    {
        if (!CoThe(c)) throw new Exception("Danh sách chưa có thông tin bản launcher mới.");
        string sha = c.launcher_sha256.ToLowerInvariant();
        string tam = Path.Combine(Kho.CapNhat, sha.Substring(0, 12) + ".part");
        foreach (var f in Directory.GetFiles(Kho.CapNhat)) if (!f.Equals(tam, StringComparison.OrdinalIgnoreCase)) { try { File.Delete(f); } catch { } }
        if (File.Exists(tam) && new FileInfo(tam).Length > c.launcher_size) File.Delete(tam);
        log("Đang tải launcher bản " + c.launcher_ban + "...");
        CaiDat.TaiVe(c.launcher_exe, tam, c.launcher_size, log, tienDo);
        if (CaiDat.ShaFile(tam) != sha) { File.Delete(tam); throw new Exception("File tải về không khớp mã kiểm tra nên không dùng."); }
        // dung so ban: tranh catalog ghi sai lam launcher cap nhat mai khong xong
        Version can, co;
        if (!Version.TryParse(c.launcher_ban, out can) || !Version.TryParse(FileVersionInfo.GetVersionInfo(tam).FileVersion, out co) || co.Major != can.Major || co.Minor != can.Minor || co.Build != can.Build)
        { File.Delete(tam); throw new Exception("File tải về không đúng phiên bản " + c.launcher_ban + "."); }
        return tam;
    }

    // Doi ten exe dang chay thanh .cu, dat exe moi vao, mo len. Ban moi khong mo duoc thi tra lai ban cu.
    public static bool Thay(string exe, string moi, Action<string> log)
    {
        string cu = exe + ".cu", sap = exe + ".moi";
        try
        {
            File.Copy(moi, sap, true);
            if (CaiDat.ShaFile(sap) != CaiDat.ShaFile(moi)) throw new IOException("Chép file bị lỗi.");
            if (File.Exists(cu)) File.Delete(cu);
            if (File.Exists(Dau)) File.Delete(Dau);
            File.Move(exe, cu);
        }
        catch { try { File.Delete(sap); } catch { } throw; }
        Process p = null;
        try
        {
            File.Move(sap, exe);
            log("Đang mở bản mới...");
            p = Process.Start(new ProcessStartInfo(exe, "--sau-cap-nhat") { UseShellExecute = false });
            for (int i = 0; i < 225; i++)   // toi da 45 giay
            {
                if (File.Exists(Dau)) { try { File.Delete(moi); } catch { } return true; }
                if (p.HasExited) break;
                Thread.Sleep(200);
            }
        }
        catch (Exception e) { log("Không mở được bản mới: " + e.Message); }
        log("Bản mới không mở được, trả lại bản cũ.");
        try { if (p != null && !p.HasExited) { p.Kill(); p.WaitForExit(5000); } } catch { }
        for (int i = 0; ; i++)
        {
            try { if (File.Exists(exe)) File.Delete(exe); File.Move(cu, exe); break; }
            catch { if (i >= 20) throw; Thread.Sleep(250); }
        }
        try { if (File.Exists(sap)) File.Delete(sap); } catch { }
        return false;
    }

    public static void BaoDaMo() { try { File.WriteAllText(Dau, Program.PHIEN_BAN); } catch { } }

    // xoa ban cu con lai sau khi cap nhat (ban cu co the chua tat han nen thu nhieu lan)
    public static void DonBanCu()
    {
        string cu = Application.ExecutablePath + ".cu";
        if (!File.Exists(cu)) return;
        ThreadPool.QueueUserWorkItem(delegate { for (int i = 0; i < 40; i++) { try { File.Delete(cu); return; } catch { Thread.Sleep(500); } } });
    }
}
